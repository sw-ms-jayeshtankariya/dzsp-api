using access.mytraining.Interface;
using AutoMapper;
using component.common.model;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.exception;
using component.helper;
using component.helper.Interface;
using component.sessiontoken;
using engine.mytraining.Interface;
using model.mytraining;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static component.helper.EnumHelper;
using AppSetting_Keys = component.common.model.Struct.EPortal.Database.AppSetting.AppSettingKeys;
using Email_Template = component.common.model.Struct.EPortal.Database.EmailTemplates;
using File_Field = component.common.model.Struct.MyTraining.Database.Files.Fields;
using Roster_Status = component.common.model.Struct.MyTraining.Database.Rosters.Status;
using Schedule_Actions = component.common.model.Struct.EPortal.Database.AuditLogs.ScheduleActions;
using Schedule_Error = component.common.model.Struct.MyTraining.ApiRoute.ScheduleApiRoute.Error;
using Schedule_Field = component.common.model.Struct.MyTraining.Database.Schedules.Fields;
using Schedule_Status = component.common.model.Struct.MyTraining.Database.Schedules.Status;

namespace engine.mytraining
{
    public class ScheduleEngine : ValidationHelper, IScheduleEngine
    {
        #region Properties
        private readonly IScheduleData _scheduleData;
        private readonly IRosterEngine _rosterEngine;
        private readonly IAuditLogData _auditLogData;
        private readonly IEmailNotificationData _emailNotificationData;
        private readonly AppSettings _appSettings;
        private readonly IAppSettingData _appSettingData;
        private readonly IMapper _mapper;
        private readonly ISessionTokenHandler _sessionTokenHandler;
        private readonly IFileStorageHelper _fileStorageHelper;
        #endregion

        public ScheduleEngine(IScheduleData scheduleData, IRosterEngine rosterEngine, IAuditLogData auditLogData, IEmailNotificationData emailNotificationData, IMapper mapper,
            ISessionTokenHandler sessionTokenHandler, AppSettings appSettings, IFileStorageHelper fileStorageHelper, IAppSettingData appSettingData)
        {
            _scheduleData = scheduleData;
            _rosterEngine = rosterEngine;
            _auditLogData = auditLogData;
            _emailNotificationData = emailNotificationData;
            _mapper = mapper;
            _sessionTokenHandler = sessionTokenHandler;
            _appSettings = appSettings;
            _fileStorageHelper = fileStorageHelper;
            _appSettingData = appSettingData;
        }

        public async Task<AddUpdateScheduleResponseModel> AddAsync(AddUpdateScheduleRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateModel(model);

            var createdBy = _sessionTokenHandler.SessionToken.EmployeeId;

            var success = false;
            var count = await _scheduleData.AddAsync(model, createdBy);
            if (count > 0)
            {
                success = true;
                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Schedule_Actions.CREATE, _sessionTokenHandler.SessionToken.FirstName, model.CourseName.ToUpper(), GetFormattedDateTime(model.ScheduledDate, model.ScheduledTime))));
            }
            return new AddUpdateScheduleResponseModel()
            {
                Success = success
            };
        }
        public async Task<AddUpdateScheduleResponseModel> UpdateAsync(AddUpdateScheduleRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Schedule_Field.SCHEDULE_ID, model.ScheduleId);

            _validateModel(model);

            var schedule = await _scheduleData.GetByIdAsync(model.ScheduleId);
            if (schedule == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Schedule_Field.SCHEDULE_ID);

            if (schedule.AllocatedSeats > model.Capacity)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, Schedule_Error.InvalidCapacity);

            if (Convert.ToBoolean(model.InlineEdit))
            {
                var rosterCopy = await _scheduleData.GetRosterCopyAsync(model.ScheduleId);
                if (rosterCopy != null)
                {
                    model.RosterCopy = new RosterCopyRequestModel()
                    {
                        FileName = rosterCopy.FileName,
                        UniqueName = Path.GetFileName(rosterCopy.FilePath),
                        FilePath = rosterCopy.FilePath
                    };
                }

                if (model.Status.Equals(Schedule_Status.COMPLETE, StringComparison.CurrentCultureIgnoreCase) && schedule.RosterCount == 0)
                    throw new BadRequestCustomException(Schedule_Error.NO_ROSTER_AVAILABLE, Schedule_Error.NO_ROSTER_AVAILABLE);

                if (schedule.RosterStatusCount.Any(x => x.Key.Equals(Schedule_Status.SCHEDULE, StringComparison.CurrentCultureIgnoreCase) && x.Value > 0) && model.Status.Equals(Schedule_Status.COMPLETE, StringComparison.CurrentCultureIgnoreCase))
                    throw new BadRequestCustomException(Schedule_Error.ROSTER_ATTENDANCE, Schedule_Error.ROSTER_ATTENDANCE);

                if (model.Status.Equals(Schedule_Status.COMPLETE, StringComparison.CurrentCultureIgnoreCase) && schedule.RosterCount > 0 && rosterCopy == null)
                    throw new BadRequestCustomException(Schedule_Error.ROSTER_COPY_REQUIRED, Schedule_Error.ROSTER_COPY_REQUIRED);
            }
            var isStatusChanged = model.StatusId != schedule.StatusId;
            var isScheduleStatusExist = schedule.RosterStatusCount != null && schedule.RosterStatusCount.Exists(schedule => schedule.Key.ToLower() == Roster_Status.SCHEDULE.ToLower() && schedule.Value > 0);
            model.IsCompleteStatus = model.Status.Equals(Schedule_Status.COMPLETE, StringComparison.CurrentCultureIgnoreCase);

            if (isStatusChanged && model.IsCompleteStatus && isScheduleStatusExist)
                throw new BadRequestCustomException(CommonException.INVALID_REQUEST, Schedule_Field.SCHEDULE_STATUS);

            #region Roster Copy
            if (isStatusChanged && model.IsCompleteStatus && model.RosterCopy == null)
                throw new BadRequestCustomException(CommonException.INVALID_REQUEST, Schedule_Field.SCHEDULE_ROSTER_COPY);

            if (model.RosterCopy != null)
            {
                if (!string.IsNullOrEmpty(model.RosterCopy.UniqueName) && !string.IsNullOrEmpty(model.RosterCopy.FileName))
                {
                    var sourcePath = Path.Combine(_appSettingData.GetValue(AppSetting_Keys.TEMP_UPLOAD_FILE_PATH), model.RosterCopy.UniqueName);
                    if (File.Exists(sourcePath))
                    {
                        var fileType = Path.GetExtension(model.RosterCopy.UniqueName).ToLower();
                        var fileSize = new FileInfo(sourcePath).Length;
                        var filePath = $"~/{_appSettingData.GetValue(AppSetting_Keys.ROSTER_FILE_PATH)}/";


                        model.RosterCopy.FilePath = filePath;
                        model.RosterCopy.FileSize = fileSize;
                        model.RosterCopy.FileType = fileType;

                        var filePathObj = await _scheduleData.AddUpdateRosterCopyAsync(schedule.ScheduleId, model.RosterCopy);

                        if (filePathObj == null || Convert.ToString(filePathObj) == string.Empty)
                            throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Schedule_Field.SCHEDULE_ROSTER_COPY);

                        filePath = Convert.ToString(filePathObj);

                        sourcePath = Path.Combine(_appSettingData.GetValue(AppSetting_Keys.TEMP_UPLOAD_FILE_PATH), model.RosterCopy.UniqueName);
                        var destinationPath = filePath.Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));
                        _fileStorageHelper.TransferFile(sourcePath, destinationPath, true);
                    }
                }
            }
            else if (!string.IsNullOrEmpty(schedule.FileId))
            {
                var files = await _scheduleData.GetRosterCopyAsync(schedule.ScheduleId);
                if (files != null)
                {
                    var result = await _scheduleData.DeleteRosterCopyAsync(schedule.FileId);
                    if (result)
                    {
                        var filePath = files.FilePath.Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));

                        if (File.Exists(filePath))
                            File.Delete(filePath);
                    }
                }
            }
            #endregion

            var lastModifiedBy = _sessionTokenHandler.SessionToken.EmployeeId;

            var success = false;
            var count = await _scheduleData.UpdateAsync(model, lastModifiedBy);
            if (count > 0)
            {
                success = true;
                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Schedule_Actions.UPDATE, _sessionTokenHandler.SessionToken.FirstName, schedule.CourseFullName, GetFormattedDateTime(model.ScheduledDate, model.ScheduledTime))));

                if (isStatusChanged)
                {
                    EmailTemplateModel emailTemplate = null;

                    if (model.IsCancelStatus && model.ScheduledDate.Date > DateTime.Now.Date)
                        emailTemplate = await _emailNotificationData.GetEmailTemplateByName(Email_Template.TRAINING_SESSION_CANCELLATION);
                    else if (schedule.CourseAttachment == "N" && model.IsCompleteStatus)
                        emailTemplate = await _emailNotificationData.GetEmailTemplateByName(Email_Template.TRAINING_COMPLETION);

                    if (emailTemplate != null)
                    {
                        var rosterResponse = await _rosterEngine.GetAllAsync(new GetRosterRequestModel() { ParentId = model.ScheduleId });
                        if (rosterResponse != null && rosterResponse.Data != null && rosterResponse.Data.Any())
                        {
                            List<EmailNotification> emailNotifications = new List<EmailNotification>();
                            for (int iRoster = 0; iRoster < rosterResponse.Data.Count; iRoster++)
                            {
                                var rosterData = rosterResponse.Data[iRoster];
                                if (!string.IsNullOrEmpty(rosterData.PrimaryEmail))
                                {
                                    EmailNotification emailNotification = _scheduleData.CreateEmailNotification(emailTemplate, rosterData.EmployeeName.Replace(",", ""), rosterData.PrimaryEmail, rosterData.SecondaryEmail, schedule.CourseFullName, schedule.ScheduleDateTime.FormatDate(), schedule.ScheduleDateTime.FormatTime(), schedule.Location, schedule.Trainer, (rosterData.ExpiryDate.HasValue ? rosterData.ExpiryDate.Value.FormatDate() : "NA"), schedule.ProviderFullName, string.Empty);
                                    emailNotifications.Add(emailNotification);
                                }
                            }
                            if (emailNotifications.Count > 0)
                                await _emailNotificationData.BulkInsertAsync(emailNotifications);
                        }
                    }
                }
            }
            return new AddUpdateScheduleResponseModel()
            {
                Success = success
            };
        }

        public async Task<bool> DeleteAsync(string scheduleId)
        {
            var schedule = await _scheduleData.GetByIdAsync(scheduleId);
            if (schedule == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Schedule_Field.SCHEDULE_ID);

            if (schedule.RosterCount > 0)
                throw new BadRequestCustomException(CommonException.REFERENCE_EXIST, Schedule_Field.ROSTER);

            bool result = await _scheduleData.DeleteAsync(scheduleId);
            if (result)
            {
                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Schedule_Actions.DELETE, _sessionTokenHandler.SessionToken.FirstName, schedule.CourseFullName, GetFormattedDateTime(schedule.ScheduledDate, schedule.ScheduledTime))));
            }
            return result;
        }

        public async Task<ViewScheduleModel> GetAsync(string scheduleId)
        {
            _validateRequiredField(Schedule_Field.SCHEDULE_ID, scheduleId);

            var schedule = await _scheduleData.GetByIdAsync(scheduleId);
            if (schedule == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, Schedule_Field.SCHEDULE_ID);

            var attendedCount = schedule.RosterCount > 0 && schedule.RosterStatusCount.Any(data => data.Key.Equals(Roster_Status.ATTENDED, StringComparison.CurrentCultureIgnoreCase)) ? schedule.RosterStatusCount.Find(data => data.Key.Equals(Roster_Status.ATTENDED, StringComparison.CurrentCultureIgnoreCase)).Value : 0;
            var attendedFileCount = schedule.RosterCount > 0 && schedule.Rosters.Any(data => data.Status.Equals(Roster_Status.ATTENDED, StringComparison.CurrentCultureIgnoreCase) && !string.IsNullOrEmpty(data.FileId)) ? schedule.Rosters.Count(data => data.Status.Equals(Roster_Status.ATTENDED, StringComparison.CurrentCultureIgnoreCase) && !string.IsNullOrEmpty(data.FileId)) : 0;
            schedule.DisableGenerateCertificate = attendedCount == attendedFileCount ? "Y" : "N";

            var result = _mapper.Map<ViewScheduleModel>(schedule);

            var files = await _scheduleData.GetRosterCopyAsync(scheduleId);
            if (files != null)
            {
                result.RosterCopy = new FileInfoModel()
                {
                    FileId = files.FileId,
                    FileName = files.FileName,
                    UniqueName = Path.GetFileName(files.FilePath)
                };
            }
            return result;
        }
        public async Task<GetScheduleFilterResponseModel> GetFilterAsync()
        {
            return await _scheduleData.GetFilterAsync();
        }

        public async Task<GetScheduleResponseModel> GetAllAsync(GetScheduleRequestModel model)
        {
            return await _scheduleData.GetAllScheduleAsync(model);
        }

        public async Task<DownloadFileResponseModel> DownloadFile(FileInfoModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(File_Field.FILE_ID, model.FileId);
            _validateRequiredField(File_Field.FILE_NAME, model.FileName);
            _validateRequiredField(File_Field.FILE_NAME, model.UniqueName);

            var schedule = await _scheduleData.GetByIdAsync(model.FileId);
            if (schedule == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, Schedule_Field.SCHEDULE_ID);

            var files = await _scheduleData.GetRosterCopyAsync(model.FileId);
            if (files == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, File_Field.FILE_ID);

            var filePath = files.FilePath.Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));

            if (Path.GetFileName(filePath).ToLower() != model.UniqueName.ToLower() || !File.Exists(filePath))
                throw new BadRequestCustomException(CommonException.FILE_NOT_FOUND, File_Field.FILE_PATH);

            await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Schedule_Actions.DOWNLOAD_ROSTER_COPY, _sessionTokenHandler.SessionToken.FirstName, GetFormattedDateTime(schedule.ScheduledDate, schedule.ScheduledTime), schedule.CourseFullName)));

            return new DownloadFileResponseModel()
            {
                Success = true,
                FileBytes = _fileStorageHelper.GetBytes(filePath),
                DownloadUrl = string.Empty
            };
        }

        #region Helpers
        public void _validateModel(AddUpdateScheduleRequestModel model)
        {
            _validateRequiredField(Schedule_Field.COURSE_ID, model.CourseId);
            _validateRequiredField(Schedule_Field.COURSE_NAME, model.CourseName);
            _validateRequiredField(Schedule_Field.SCHEDULE_LOCATION, model.Location);
            _validateRequiredField(Schedule_Field.SCHEDULE_TRAINER, model.Trainer);
            _validatePositiveNumber(Schedule_Field.SCHEDULED_CAPACITY, model.Capacity);
            _validateRequiredField(Schedule_Field.SCHEDULED_PROVIDER_ID, model.ProviderId);
            _validateRequiredField(Schedule_Field.SCHEDULE_STATUS_ID, model.StatusId);
        }
        private AddAuditLogModel GetAuditLogRequestModel(string message, string emplName = "")
        {
            return new AddAuditLogModel()
            {
                EmplName = string.IsNullOrEmpty(emplName) ? (_sessionTokenHandler?.SessionToken?.FirstName ?? "-") : emplName,
                AppId = Convert.ToInt32(ApplicationEnum.MyTraining),
                ModuleId = Convert.ToInt32(ModuleEnum.ScheduleManagement),
                Activity = message
            };
        }
        #endregion
    }
}
