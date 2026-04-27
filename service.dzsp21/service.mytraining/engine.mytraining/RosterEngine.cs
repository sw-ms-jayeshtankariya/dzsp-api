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
using static component.common.model.Struct.EPortal.Database.AuditLogs;
using static component.helper.EnumHelper;
using AppSetting_Keys = component.common.model.Struct.EPortal.Database.AppSetting.AppSettingKeys;
using Course_Employee_Field = component.common.model.Struct.MyTraining.Database.CourseEmployees.Fields;
using Email_Template = component.common.model.Struct.EPortal.Database.EmailTemplates;
using File_Field = component.common.model.Struct.MyTraining.Database.Files.Fields;
using Roster_Error = component.common.model.Struct.MyTraining.ApiRoute.RosterApiRoute.Error;
using Roster_Field = component.common.model.Struct.MyTraining.Database.Rosters.Fields;
using Roster_Status = component.common.model.Struct.MyTraining.Database.Rosters.Status;

namespace engine.mytraining
{
    public class RosterEngine : ValidationHelper, IRosterEngine
    {
        #region Properties
        private readonly IScheduleData _scheduleData;
        private readonly IRosterData _rosterData;
        private readonly IAuditLogData _auditLogData;
        private readonly IEmailNotificationData _emailNotificationData;
        private readonly AppSettings _appSettings;
        private readonly IMapper _mapper;
        private readonly ISessionTokenHandler _sessionTokenHandler;
        private readonly IFileStorageHelper _fileStorageHelper;
        private readonly ICourseData _courseData;
        private readonly IFileData _fileData;
        private readonly IAppSettingData _appSettingData;
        #endregion

        public RosterEngine(IRosterData rosterData, IMapper mapper, ISessionTokenHandler sessionTokenHandler, IScheduleData scheduleData, IAuditLogData auditLogData, IEmailNotificationData emailNotificationData,
            AppSettings appSettings, IFileStorageHelper fileStorageHelper, ICourseData courseData, IFileData fileData, IAppSettingData appSettingData)
        {
            _rosterData = rosterData;
            _mapper = mapper;
            _sessionTokenHandler = sessionTokenHandler;
            _scheduleData = scheduleData;
            _auditLogData = auditLogData;
            _emailNotificationData = emailNotificationData;
            _appSettings = appSettings;
            _fileStorageHelper = fileStorageHelper;
            _courseData = courseData;
            _fileData = fileData;
            _appSettingData = appSettingData;
        }

        public async Task<RosterResponseModel> AddAsync(AddUpdateRosterRequestModel model)
        {
            if (model == null || model.Rosters == null || model.Rosters.Count == 0)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateModel(model);

            var schedule = await _scheduleData.GetByIdAsync(model.ScheduleId);
            if (schedule == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Roster_Field.SCHEDULE_ID);

            if (schedule.AvailableSeats <= 0)
                throw new BadRequestCustomException(CommonException.INVALID_REQUEST, Roster_Error.NO_AVAILABLE_SEATS);
            else if (schedule.AvailableSeats < model.Rosters.Count)
                throw new BadRequestCustomException(CommonException.INVALID_REQUEST, Roster_Error.MAX_LIMIT_EXCEEDED);

            var success = 0;
            EmailTemplateModel emailTemplate = await _emailNotificationData.GetEmailTemplateByName(Email_Template.TRAINING_ROSTER_ADDED);
            var emailNotifications = new List<EmailNotification>();
            var trainingDateTime = schedule.ScheduleDateTime;

            for (int iRoster = 0; iRoster < model.Rosters.Count; iRoster++)
            {
                var rosterRequest = model.Rosters[iRoster];

                if (string.IsNullOrEmpty(rosterRequest.EmployeeId))
                    rosterRequest.EmployeeId = "-";

                if (rosterRequest.EmployeeId == "-")
                {
                    _validateRequiredField(Roster_Field.EMPLOYEE_NAME, rosterRequest.EmployeeName);
                    _validateRequiredField(Roster_Field.EMPLOYEE_EMAIL, rosterRequest.PrimaryEmail);
                }

                var createdBy = _sessionTokenHandler.SessionToken.EmployeeId;

                var count = await _rosterData.AddAsync(model.ScheduleId, rosterRequest.EmployeeId, rosterRequest.EmployeeName, rosterRequest.PrimaryEmail, rosterRequest.PhoneNumber, model.StatusId, createdBy);
                if (count > 0)
                {
                    success++;

                    await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(RosterActions.ADDED, _sessionTokenHandler.SessionToken.FirstName, rosterRequest.EmployeeName, GetFormattedDateTime(schedule.ScheduledDate, schedule.ScheduledTime), schedule.CourseFullName)));

                    var emailNotification = _rosterData.CreateEmailNotification(emailTemplate, rosterRequest.EmployeeName.Replace(",", ""), rosterRequest.PrimaryEmail, rosterRequest.SecondaryEmail, schedule.CourseFullName, trainingDateTime.FormatDate(), trainingDateTime.FormatTime(), schedule.Location, schedule.Trainer);
                    if (emailNotification != null)
                        emailNotifications.Add(emailNotification);
                }
            }
            if (emailNotifications.Count > 0)
                await _emailNotificationData.BulkInsertAsync(emailNotifications);

            return new RosterResponseModel()
            {
                Success = success > 0
            };
        }
        public async Task<RosterResponseModel> UpdateStatusAsync(AddUpdateRosterRequestModel model)
        {
            if (model == null || model.Rosters == null || model.Rosters.Count == 0)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);


            _validateModel(model);

            if (!(model.Status.ToLower() == Roster_Status.ATTENDED.ToLower() || model.Status.ToLower() == Roster_Status.MISSED.ToLower()))
                throw new BadRequestCustomException(CommonException.INVALID_REQUEST, Roster_Field.STATUS);

            var schedule = await _scheduleData.GetByIdAsync(model.ScheduleId);
            if (schedule == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Roster_Field.SCHEDULE_ID);

            var success = 0;
            var templateName = string.Empty;
            var auditLogText = string.Empty;

            if (model.Status.ToLower() == Roster_Status.MISSED.ToLower())
            {
                templateName = Email_Template.TRAINING_ROSTER_MISSED;
                auditLogText = RosterActions.MISSED;
            }
            else if (model.Status.ToLower() == Roster_Status.ATTENDED.ToLower())
            {
                templateName = Email_Template.TRAINING_ROSTER_ATTENDED;
                auditLogText = RosterActions.ATTENDED;
            }

            EmailTemplateModel emailTemplate = null;
            if (!string.IsNullOrEmpty(templateName))
                emailTemplate = await _emailNotificationData.GetEmailTemplateByName(templateName);

            var emailNotifications = new List<EmailNotification>();
            var trainingDateTime = schedule.ScheduleDateTime;

            for (int iRoster = 0; iRoster < model.Rosters.Count; iRoster++)
            {
                var rosterRequest = model.Rosters[iRoster];

                _validateRequiredField(Roster_Field.ROSTER_ID, rosterRequest.RosterId);

                if (string.IsNullOrEmpty(rosterRequest.EmployeeId))
                    rosterRequest.EmployeeId = "-";

                if (rosterRequest.EmployeeId == "-")
                {
                    _validateRequiredField(Roster_Field.EMPLOYEE_NAME, rosterRequest.EmployeeName);
                    _validateRequiredField(Roster_Field.EMPLOYEE_EMAIL, rosterRequest.PrimaryEmail);
                }

                var count = await _rosterData.UpdateStatusAsync(rosterRequest.RosterId, model.StatusId);
                if (count > 0)
                {
                    success++;

                    await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(auditLogText, _sessionTokenHandler.SessionToken.FirstName, rosterRequest.EmployeeName, GetFormattedDateTime(schedule.ScheduledDate, schedule.ScheduledTime), schedule.CourseFullName)));

                    if (emailTemplate != null)
                    {
                        var emailNotification = _rosterData.CreateEmailNotification(emailTemplate, rosterRequest.EmployeeName.Replace(",", ""), rosterRequest.PrimaryEmail, rosterRequest.SecondaryEmail, schedule.CourseFullName, trainingDateTime.FormatDate(), trainingDateTime.FormatTime(), schedule.Location, schedule.Trainer);
                        if (emailNotification != null)
                            emailNotifications.Add(emailNotification);
                    }
                }
            }
            if (emailNotifications.Count > 0)
                await _emailNotificationData.BulkInsertAsync(emailNotifications);

            return new RosterResponseModel()
            {
                Success = success > 0
            };
        }

        public async Task<bool> DeleteAsync(DeleteRosterRequestModel model)
        {
            if (model == null || model.Rosters == null || model.Rosters.Count == 0)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            var schedule = await _scheduleData.GetByIdAsync(model.ScheduleId);
            if (schedule == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Roster_Field.SCHEDULE_ID);

            EmailTemplateModel emailTemplate = await _emailNotificationData.GetEmailTemplateByName(Email_Template.TRAINING_ROSTER_REMOVED);

            var emailNotifications = new List<EmailNotification>();
            var trainingDateTime = schedule.ScheduleDateTime;
            var success = await _rosterData.DeleteAsync(string.Join(',', model.Rosters.Select(roster => roster.RosterId)), model.ScheduleId);
            if (success)
            {
                for (int iRoster = 0; iRoster < model.Rosters.Count; iRoster++)
                {
                    var rosterRequest = model.Rosters[iRoster];

                    await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(RosterActions.REMOVED, _sessionTokenHandler.SessionToken.FirstName, rosterRequest.EmployeeName, GetFormattedDateTime(schedule.ScheduledDate, schedule.ScheduledTime), schedule.CourseFullName)));

                    if (emailTemplate != null)
                    {
                        var emailNotification = _rosterData.CreateEmailNotification(emailTemplate, rosterRequest.EmployeeName.Replace(",", ""), rosterRequest.PrimaryEmail, rosterRequest.SecondaryEmail, schedule.CourseFullName, trainingDateTime.FormatDate(), trainingDateTime.FormatTime(), schedule.Location, schedule.Trainer);
                        if (emailNotification != null)
                            emailNotifications.Add(emailNotification);
                    }
                }
                if (emailNotifications.Count > 0)
                    await _emailNotificationData.BulkInsertAsync(emailNotifications);
            }
            return success;
        }

        public async Task<ViewRosterModel> GetAsync(string rosterId)
        {
            _validateRequiredField(Roster_Field.ROSTER_ID, rosterId);

            var roster = await _rosterData.GetByIdAsync(rosterId);
            if (roster == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, Roster_Field.ROSTER_ID);

            return _mapper.Map<ViewRosterModel>(roster);
        }
        public async Task<GetRosterFilterResponseModel> GetFilterAsync(string scheduleId)
        {
            _validateRequiredField(Roster_Field.SCHEDULE_ID, scheduleId);

            var schedule = await _scheduleData.GetByIdAsync(scheduleId);
            if (schedule == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, Roster_Field.SCHEDULE_ID);

            return await _rosterData.GetFilterAsync(scheduleId);
        }

        public async Task<GetRosterResponseModel> GetAllAsync(GetRosterRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Roster_Field.SCHEDULE_ID, model.ParentId);

            return await _rosterData.GetAllAsync(model);
        }
        public async Task<bool> ExportAsync(GetRosterRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Roster_Field.SCHEDULE_ID, model.ParentId);

            var schedule = await _scheduleData.GetByIdAsync(model.ParentId);
            if (schedule == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, Roster_Field.SCHEDULE_ID);

            await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(RosterActions.EXPORT, _sessionTokenHandler.SessionToken.FirstName, GetFormattedDateTime(schedule.ScheduledDate, schedule.ScheduledTime), schedule.CourseFullName)));

            return true;
        }
        public async Task<GetRosterEmployeeResponseModel> GetAllEmployeeAsync(GetRosterEmployeeRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);
            _validateRequiredField(Roster_Field.SCHEDULE_ID, model.ScheduleId);
            return await _rosterData.GetAllEmployeeAsync(model);
        }
        public async Task<int> GetCountAsync(string scheduleId)
        {
            _validateRequiredField(Roster_Field.SCHEDULE_ID, scheduleId);

            return await _rosterData.GetCount(scheduleId);
        }

        public async Task<bool> DeleteCertificateAsync(RosterCertificateRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateModel(model);

            var schedule = await _scheduleData.GetByIdAsync(model.ScheduleId);
            if (schedule == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Roster_Field.SCHEDULE_ID);

            var roster = await _rosterData.GetByIdAsync(model.RosterId);
            if (roster == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Roster_Field.ROSTER_ID);

            _validateModel(new FileInfoModel() { FileId = roster.FileId, FileName = roster.FileName, UniqueName = roster.UniqueName });

            var success = false;
            var result = await _fileData.DeleteAsync(roster.FileId, "FILE");
            if (result)
            {
                success = true;

                var filePath = roster.FilePath.Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(RosterActions.DELETE_CERTIFICATE, _sessionTokenHandler.SessionToken.FirstName, model.EmployeeName, GetFormattedDateTime(schedule.ScheduledDate, schedule.ScheduledTime), schedule.CourseFullName)));
                }
            }

            return success;
        }
        public async Task<DownloadFileResponseModel> DownloadFile(RosterCertificateRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateModel(model);

            var schedule = await _scheduleData.GetByIdAsync(model.ScheduleId);
            if (schedule == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Roster_Field.SCHEDULE_ID);

            var courseEmployee = await _courseData.GetByCourseEmployeeIdAsync(model.CourseId, model.EmployeeId, schedule.ScheduledDate, model.CourseEmployeeId);
            if (courseEmployee == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Course_Employee_Field.COURSE_EMPLOYEE_ID);

            var roster = await _rosterData.GetByIdAsync(model.RosterId);
            if (roster == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Roster_Field.ROSTER_ID);

            var fileInfoModel = new FileInfoModel() { FileId = roster.FileId, FileName = roster.FileName, UniqueName = roster.UniqueName };

            _validateModel(fileInfoModel);

            var filePath = roster.FilePath.Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));

            if (!File.Exists(filePath))
                throw new BadRequestCustomException(CommonException.FILE_NOT_FOUND, File_Field.FILE_PATH);

            await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(RosterActions.DOWNLOAD_CERTIFICATE, _sessionTokenHandler.SessionToken.FirstName, model.EmployeeName, GetFormattedDateTime(schedule.ScheduledDate, schedule.ScheduledTime), schedule.CourseFullName)));

            return new DownloadFileResponseModel()
            {
                Success = true,
                FileBytes = _fileStorageHelper.GetBytes(filePath),
                DownloadUrl = string.Empty,
                FileInfo = fileInfoModel
            };
        }

        #region Helpers

        public void _validateModel(AddUpdateRosterRequestModel model)
        {
            _validateRequiredField(Roster_Field.SCHEDULE_ID, model.ScheduleId);
            _validateRequiredField(Roster_Field.STATUS_ID, model.StatusId);
            _validateRequiredField(Roster_Field.STATUS, model.Status);
        }
        public void _validateModel(RosterCertificateRequestModel model)
        {
            _validateRequiredField(Course_Employee_Field.COURSE_EMPLOYEE_ID, model.CourseEmployeeId);
            _validateRequiredField(Course_Employee_Field.COURSE_ID, model.CourseId);
            _validateRequiredField(Course_Employee_Field.EMPLOYEE_ID, model.EmployeeId);
            _validateRequiredField(Roster_Field.SCHEDULE_ID, model.ScheduleId);
            _validateRequiredField(Roster_Field.ROSTER_ID, model.RosterId);
            _validateRequiredField(Roster_Field.EMPLOYEE_NAME, model.EmployeeName);
        }
        public void _validateModel(FileInfoModel model)
        {
            _validateRequiredField(File_Field.FILE_ID, model.FileId);
            _validateRequiredField(File_Field.FILE_NAME, model.FileName);
            _validateRequiredField(File_Field.FILE_UNIQUE_NAME, model.UniqueName);
        }
        private AddAuditLogModel GetAuditLogRequestModel(string message, string emplName = "")
        {
            return new AddAuditLogModel()
            {
                EmplName = string.IsNullOrEmpty(emplName) ? (_sessionTokenHandler?.SessionToken?.FirstName ?? "-") : emplName,
                AppId = Convert.ToInt32(ApplicationEnum.MyTraining),
                ModuleId = Convert.ToInt32(ModuleEnum.RosterManagement),
                Activity = message
            };
        }
        #endregion
    }
}
