using access.mytraining.Interface;
using component.common.model;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.communication;
using component.exception;
using component.helper;
using component.helper.Interface;
using component.repository;
using component.sessiontoken;
using engine.mytraining;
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
using AuditLog_Field = component.common.model.Struct.EPortal.Database.AuditLogs.Field;
using Email_Template = component.common.model.Struct.EPortal.Database.EmailTemplates;
using EmployeeRecord_Actions = component.common.model.Struct.EPortal.Database.AuditLogs.EmployeeRecord_Action;
using Employees_Fields = component.common.model.Struct.MyTraining.Database.Employees.Fields;
using File_Fields = component.common.model.Struct.MyTraining.Database.Files.Fields;
using Roster_Status = component.common.model.Struct.MyTraining.Database.Rosters.Status;
using Schedule_Actions = component.common.model.Struct.EPortal.Database.AuditLogs.ScheduleActions;
using Schedule_Error = component.common.model.Struct.MyTraining.ApiRoute.ScheduleApiRoute.Error;
using Schedule_Field = component.common.model.Struct.MyTraining.Database.Schedules.Fields;
using Schedule_Status = component.common.model.Struct.MyTraining.Database.Schedules.Status;

namespace access.mytraining.Data
{
    public class EmployeeEngine : ValidationHelper, IEmployeeEngine
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IEmployeeData _employeeData;
        private readonly ISessionTokenHandler _sessionTokenHandler;
        private readonly IAuditLogData _auditLogData;
        private readonly IFileStorageHelper _fileStorageHelper;
        private readonly IAppSettingData _appSettingData;
        private readonly ICourseData _courseData;
        private readonly IScheduleData _scheduleData;
        private readonly IRosterData _rosterData;
        private readonly IEmailNotificationData _emailNotificationData;
        private readonly IEmailService _emailService;
        private readonly AppSettings _appSettings;
        private readonly IPdfHelper _pdfHelper;
        public string LoggedInEmployeeName = string.Empty;
        public string LoggedInEmployeeId = string.Empty;

        public EmployeeEngine(IOracleRepository oracleRepository, IEmployeeData employeeData, ICourseData courseData, IScheduleData scheduleData, IRosterData rosterData,
            IEmailNotificationData emailNotificationData, IEmailService emailService, IAppSettingData appSettingData, ISessionTokenHandler sessionTokenHandler,
            AppSettings appSettings, IAuditLogData auditLogData, IFileStorageHelper fileStorageHelper, IPdfHelper pdfHelper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.MY_TRAINING_CONNECTION);
            _employeeData = employeeData;
            _sessionTokenHandler = sessionTokenHandler;
            _auditLogData = auditLogData;
            _fileStorageHelper = fileStorageHelper;
            _appSettingData = appSettingData;
            _emailNotificationData = emailNotificationData;
            _courseData = courseData;
            _scheduleData = scheduleData;
            _rosterData = rosterData;
            _emailService = emailService;
            _appSettings = appSettings;
            LoggedInEmployeeId = _sessionTokenHandler?.SessionToken?.EmployeeId;
            LoggedInEmployeeName = _sessionTokenHandler?.SessionToken?.FirstName;
            _pdfHelper = pdfHelper;
        }

        public async Task<GetEmployeeFilterResponseModel> GetFilterAsync(GetEmployeeFilterModel model)
        {
            return await _employeeData.GetFilterAsync(model);
        }

        public async Task<GetEmployeeResponseModel> GetAllAsync(GetEmployeeRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _employeeData.GetAllAsync(model);
        }

        public async Task<ViewEmployeeModel> GetByIdAsync(string employeeId)
        {
            _validateRequiredField(Employees_Fields.EMPLOYEE_ID, employeeId);

            var employee = await _employeeData.GetEmployeeDetailById(employeeId);
            if (employee == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, Employees_Fields.EMPLOYEE_ID);

            return employee;
        }

        #region Current Record
        public async Task<GetEmployeeCourseFilterResponseModel> GetCurrentRecordFilterAsync(string employeeId)
        {
            return await _employeeData.GetCurrentRecordFilterAsync(employeeId);
        }
        public async Task<GetEmployeeCourseResponseModel> GetAllCurrentRecordsAsync(GetEmployeeCourseRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _employeeData.GetAllCurrentRecordsAsync(model);
        }
        #endregion

        #region Archived Record
        public async Task<GetEmployeeCourseFilterResponseModel> GetArchivedRecordFilterAsync(string employeeId)
        {
            return await _employeeData.GetArchivedRecordFilterAsync(employeeId);
        }
        public async Task<GetEmployeeCourseResponseModel> GetAllArchivedAsync(GetEmployeeCourseRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _employeeData.GetAllArchivedRecordsAsync(model);
        }
        #endregion

        #region Training Schedule
        public async Task<GetEmployeeScheduleResponseModel> GetAllScheduleAsync(GetEmployeeScheduleRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _employeeData.GetAllScheduleRecordsAsync(model);
        }
        #endregion

        #region Certificate  
        public async Task<bool> DeleteAsync(string courseEmployeeId, int type)
        {
            _validateRequiredField(Employees_Fields.COURSE_EMPLOYEE_ID, courseEmployeeId);

            if (type < 0)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            var employeeCourse = await _employeeData.GetByIdAsync(courseEmployeeId, type) ?? throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Employees_Fields.COURSE_EMPLOYEE_ID);

            if (employeeCourse.CreatedDate != null && (DateTime.Now.Date - Convert.ToDateTime(employeeCourse.CreatedDate).Date).TotalDays > 7)
            {
                throw new BadRequestCustomException(CommonException.CANT_DELETE_EMPLOYEE_CURRENT_COURSE, CommonException.CANT_DELETE_EMPLOYEE_CURRENT_COURSE);
            }
            bool result = await _employeeData.DeleteAsync(courseEmployeeId, LoggedInEmployeeId);
            if (result)
            {
                string auditLog = ((int)EmployeeRecordEnum.Current == type) ? EmployeeRecord_Actions.CURRENT_DELETE : EmployeeRecord_Actions.ARCHIVED_DELETE;

                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(auditLog, LoggedInEmployeeName, employeeCourse.EmployeeName, (employeeCourse.Code + " - " + employeeCourse.Name), employeeCourse.CompletionDate.Value.FormatDate())));
            }
            return result;
        }
        public async Task<DownloadFileResponseModel> DownloadFile(FileInfoModel model, string filePath, string courseEmployeeId, int type)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            if (type < 0)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(File_Fields.FILE_ID, model.FileId);
            _validateRequiredField(File_Fields.FILE_NAME, model.FileName);
            _validateRequiredField(File_Fields.FILE_UNIQUE_NAME, model.UniqueName);

            var employeeCourse = await _employeeData.GetByIdAsync(courseEmployeeId, type) ?? throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Employees_Fields.COURSE_EMPLOYEE_ID);

            var filefullPath = filePath.Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));

            if (Path.GetFileName(filefullPath).ToLower() != model.UniqueName.ToLower() || !File.Exists(filefullPath))
                throw new BadRequestCustomException(CommonException.FILE_NOT_FOUND, File_Fields.FILE_PATH);

            string courseCodeName = employeeCourse.Code + " - " + employeeCourse.Name + (employeeCourse.CompletionDate != null ? " - " + employeeCourse.CompletionDate?.Format() : string.Empty);
            string auditLog = ((int)EmployeeRecordEnum.Current == type) ? EmployeeRecord_Actions.DOWNLOAD_CURRENT_RECORD_FILE : EmployeeRecord_Actions.DOWNLOAD_ARCHIVED_RECORD_FILE;
            await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(auditLog, LoggedInEmployeeName, employeeCourse.EmployeeName, courseCodeName)));

            return new DownloadFileResponseModel()
            {
                Success = true,
                FileBytes = _fileStorageHelper.GetBytes(filefullPath),
                DownloadUrl = string.Empty
            };
        }
        public async Task<AddUpdateCourseEmployeeResponseModel> AddUpdateCourseEmployeeAsync(AddUpdateCourseEmployeeRequestModel model, EmailTemplateModel emailTemplate, bool isSystemGenerate)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateModel(model);

            var hasScheduleId = !string.IsNullOrEmpty(model.ScheduleId);
            DateTime scheduleDate = model.ScheduleDate.HasValue ? model.ScheduleDate.Value : DateTime.Now;
            TimeOnly? scheduleTime = null;
            if (hasScheduleId)
            {
                var schedule = await _scheduleData.GetByIdAsync(model.ScheduleId);
                if (schedule == null)
                    throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Schedule_Field.SCHEDULE_ID);

                if (model.ScheduleDate == null)
                    scheduleDate = schedule.ScheduleDateTime;
                scheduleTime = schedule.ScheduledTime;

                model.CourseAttachment = schedule.CourseAttachment;
                model.CourseFullName = schedule.CourseFullName;
                model.ProviderFullName = schedule.ProviderFullName;
                model.Trainer = schedule.Trainer;
            }
            var sourcePath = string.Empty;
            if (model.CourseAttachment == "Y" && !isSystemGenerate)
            {
                sourcePath = CreateCertificateFile(string.Empty, model.EmployeeName, model.CourseFullName, scheduleDate.Date, model.Location, model.Trainer);
                if (File.Exists(sourcePath))
                {
                    model.Certificate = new AddCertificateRequestModel()
                    {
                        FileId = (model.Certificate != null && !string.IsNullOrEmpty(model.Certificate.FileId) ? model.Certificate.FileId : string.Empty),
                        FileName = $"trainingfile{Path.GetExtension(sourcePath)}",
                        UniqueName = Path.GetFileName(sourcePath),
                        FilePath = string.Empty,
                        FileType = string.Empty,
                        FileSize = 0,
                    };
                }
            }

            if (model.Certificate != null)
            {
                if (string.IsNullOrEmpty(sourcePath))
                    sourcePath = Path.Combine(_appSettingData.GetValue(AppSetting_Keys.TEMP_UPLOAD_FILE_PATH), model.Certificate.UniqueName);
                if (File.Exists(sourcePath))
                {
                    model.Certificate.FilePath = $"~/{_appSettingData.GetValue(AppSetting_Keys.COURSE_CERTIFICATE_FILE_PATH)}/";
                    if (model.Classification.ToLower() != "course")
                        model.Certificate.FilePath = $"~/{_appSettingData.GetValue(AppSetting_Keys.LICENSE_CERTIFICATE_FILE_PATH)}/";
                    model.Certificate.FileSize = new FileInfo(sourcePath).Length;
                    model.Certificate.FileType = Path.GetExtension(model.Certificate.UniqueName).ToLower();
                }
                else
                {
                    model.Certificate = null;
                }
            }

            AddUpdateCourseEmployeeResponseModel response = null;
            if (!isSystemGenerate)
            {
                var courseEmployee = await _courseData.GetByCourseEmployeeIdAsync(model.CourseId, model.EmployeeId, scheduleDate.Date, string.Empty);
                if (courseEmployee != null && (string.IsNullOrEmpty(model.CourseEmployeeId) || courseEmployee.EmployeeCourseId != model.CourseEmployeeId))
                    throw new BadRequestCustomException(CommonException.ALREADY_EXIST, CommonException.ALREADY_EXIST);
            }
            if (string.IsNullOrEmpty(model.CourseEmployeeId))
                response = await _courseData.AddCourseEmployeeAsync(model);
            else
                response = await _courseData.UpdateCourseEmployeeAsync(model);

            var success = (response != null);
            if (model.Certificate != null && response.FilePath != null && !string.IsNullOrEmpty(Convert.ToString(response.FilePath)))
            {
                success = false;
                if (File.Exists(sourcePath))
                {
                    var destinationPath = response.FilePath.ToString().Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));
                    _fileStorageHelper.TransferFile(sourcePath, destinationPath, true);

                    success = true;

                    if (string.IsNullOrEmpty(model.SendNotifyEmail))
                        model.SendNotifyEmail = "N";

                    if (model.CourseAttachment != "N" && model.SendNotifyEmail == "Y" && !string.IsNullOrEmpty(model.EmployeeEmail))
                    {
                        try
                        {
                            success = false;
                            var hasAttachment = false;
                            var templateName = string.Empty;
                            if (model.CourseAttachment == "Y")
                            {
                                hasAttachment = true;
                                templateName = Email_Template.TRAINING_ROSTER_GENERATE_CERTIFICATE;
                            }
                            else if (model.CourseAttachment == "U")
                                templateName = Email_Template.TRAINING_ROSTER_UPLOAD_CERTIFICATE;
                            else if (model.CourseAttachment == "A")
                                templateName = Email_Template.TRAINING_ROSTER_UPLOAD_ACKNOWLEDGEMENT;

                            if (!string.IsNullOrEmpty(templateName) && emailTemplate == null)
                                emailTemplate = await _emailNotificationData.GetEmailTemplateByName(templateName);

                            if (emailTemplate != null)
                            {
                                var trainingDateTime = model.ScheduleDate;

                                var emailNotification = CreateEmailNotification(emailTemplate, model.EmployeeName.Replace(",", ""), model.EmployeeEmail, string.Empty, model.CourseFullName, trainingDateTime.Value.FormatDate(), trainingDateTime.Value.FormatTime(), model.Location, model.Trainer);

                                emailNotification.Message = emailNotification.Message.Replace("{CompletionDate}", model.ScheduleDate.Value.FormatDate()).Replace("{ExpirationDate}", model.ExpiryDate.HasValue ? model.ExpiryDate.Value.FormatDate() : "NA").Replace("{Provider}", model.ProviderFullName);

                                var emailNotificationRequest = new EmailNotificationRequestModel()
                                {
                                    Subject = emailNotification.Subject,
                                    Message = emailNotification.Message,
                                    ToEmails = emailNotification.ToEmailId.Split(";").Select(email => new UserEmail(model.EmployeeName, email)).ToList(),
                                    CcEmails = null
                                };
                                if (hasAttachment)
                                {
                                    emailNotificationRequest.EmailAttachments = new List<EmailAttachment>() { new EmailAttachment(model.Certificate.FileName, "application/octet-stream", File.ReadAllBytes(destinationPath), File.ReadAllBytes(destinationPath).Length) };

                                    var emailNotificationResponse = await _emailService.SendEmailNotifications(emailNotificationRequest);

                                    if (emailNotificationResponse != null)
                                    {
                                        emailNotification.SendDateTime = DateTime.Now;
                                        emailNotification.IsSent = emailNotificationResponse.Status;
                                        emailNotification.Error = emailNotificationResponse.Error;
                                    }
                                }
                                else
                                    emailNotification.IsSent = true;

                                await _emailNotificationData.BulkInsertAsync(new List<EmailNotification>() { emailNotification });

                                if (!string.IsNullOrEmpty(model.RosterId))
                                    await _rosterData.UpdateEmailNotifyAsync(model.RosterId, emailNotification.IsSent ? "Y" : "N");

                                success = emailNotification.IsSent;
                            }
                        }
                        catch { }
                    }
                }
            }
            if (isSystemGenerate)
            {
                if (success)
                    await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(RosterActions.SYSTEM_GENERATE_CERTIFICATE_SUCCESS, model.EmployeeName, GetFormattedDateTime(scheduleDate, scheduleTime), model.CourseFullName), AuditLog_Field.SYSTEM));
                else
                    await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(RosterActions.SYSTEM_GENERATE_CERTIFICATE_ERROR, model.EmployeeName, GetFormattedDateTime(scheduleDate, scheduleTime), model.CourseFullName), AuditLog_Field.SYSTEM));
            }
            else
            {
                if (success)
                {
                    if (hasScheduleId)
                        await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(RosterActions.UPLOAD_CERTIFICATE_SUCCESS, _sessionTokenHandler.SessionToken.FirstName, model.EmployeeName, GetFormattedDateTime(scheduleDate, scheduleTime), model.CourseFullName)));
                    else
                        await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(!string.IsNullOrEmpty(model.CourseEmployeeId) ? EmployeeRecord_Action.UPDATED : EmployeeRecord_Action.ADDED, _sessionTokenHandler.SessionToken.FirstName, model.EmployeeName, model.CourseFullName, GetFormattedDateTime(scheduleDate, scheduleTime))));
                }
                else
                    await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(RosterActions.UPLOAD_CERTIFICATE_ERROR, model.EmployeeName, GetFormattedDateTime(scheduleDate, scheduleTime), model.CourseFullName)));
            }
            return response;
        }
        public async Task<GenerateCertificateResponseModel> GenerateCertificate(GenerateCertificateRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Schedule_Field.COURSE_ID, model.CourseId);
            _validateRequiredField(Schedule_Field.COURSE_NAME, model.CourseName);
            _validateRequiredField(Schedule_Field.SCHEDULE_ID, model.ScheduleId);

            var schedule = await _scheduleData.GetByIdAsync(model.ScheduleId);
            if (schedule == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, Schedule_Field.SCHEDULE_ID);

            if (schedule.Status.ToLower() != Schedule_Status.COMPLETE.ToLower())
                throw new BadRequestCustomException(Schedule_Error.InvalidScheduleStatus, Schedule_Error.InvalidScheduleStatus);

            if (schedule.RosterCount == 0)
                throw new BadRequestCustomException(Schedule_Error.RostersNotFound, Schedule_Error.RostersNotFound);

            if (schedule.RosterStatusCount.Any(data => data.Key.ToLower() == Roster_Status.SCHEDULE.ToLower()))
                throw new BadRequestCustomException(Schedule_Error.InvalidRosterStatus, Schedule_Error.InvalidRosterStatus);


            schedule.Rosters = schedule.Rosters.Where(roster => roster.Status.ToLower() == Roster_Status.ATTENDED.ToLower() && !string.IsNullOrEmpty(roster.CourseEmployeeId)).ToList();
            if (schedule.Rosters != null && schedule.Rosters.Count > 0)
            {
                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Schedule_Actions.GENERATE_CERTIFICATE_START, _sessionTokenHandler.SessionToken.FirstName, GetFormattedDateTime(schedule.ScheduledDate, schedule.ScheduledTime), schedule.CourseFullName)));

                string certificateHtml = string.Empty;
                if (File.Exists(Path.Combine(_appSettings.ContentRootPath, "asset", "TrainingCertificateTemplate.html")))
                    certificateHtml = File.ReadAllText(Path.Combine(_appSettings.ContentRootPath, "asset", "TrainingCertificateTemplate.html"));
                if (!string.IsNullOrEmpty(certificateHtml))
                {
                    certificateHtml = certificateHtml.Replace("##LOGO_IMG_PATH##", Path.Combine(_appSettings.ContentRootPath, "asset", "black-logo.png")).Replace("##COMPLETATION_IMG_PATH##", Path.Combine(_appSettings.ContentRootPath, "asset", "completation.png")).Replace("##COURSE_NAME##", schedule.CourseFullName.ToUpper()).Replace("##SCHEDULE_DATE##", schedule.ScheduledDate.Format()).Replace("##LOCATION##", schedule.Location.ToUpper()).Replace("##TRAINER##", schedule.Trainer.ToUpper());

                    EmailTemplateModel emailTemplate = await _emailNotificationData.GetEmailTemplateByName(Email_Template.TRAINING_ROSTER_GENERATE_CERTIFICATE);

                    for (int iRoster = 0; iRoster < schedule.Rosters.Count; iRoster++)
                    {
                        try
                        {
                            var data = schedule.Rosters[iRoster];

                            if (string.IsNullOrEmpty(data.FileId) || string.IsNullOrEmpty(data.FilePath) || !File.Exists(data.FilePath.Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH)))
                                || data.NotifyEmail.ToUpper() != "Y")
                            {
                                var fileType = ".pdf";
                                var uniqueName = $"{Guid.NewGuid()}{fileType}";
                                var tempFilePath = Path.Combine(_appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH), _appSettingData.GetValue(AppSetting_Keys.TEMP_UPLOAD_FILE_PATH), uniqueName);

                                var names = data.EmployeeName.Split(',');
                                var firstName = names.Length > 1 ? names[1] : string.Empty;
                                var lastName = names[0];

                                _pdfHelper.Convert(certificateHtml.Replace("##EMPLOYEE_NAME##", $"{firstName.Trim()} {lastName.Trim()}".ToUpper()), tempFilePath);

                                if (File.Exists(tempFilePath))
                                {
                                    var courseEmployeeRequest = new AddUpdateCourseEmployeeRequestModel()
                                    {
                                        RosterId = data.RosterId,
                                        CourseEmployeeId = data.CourseEmployeeId,
                                        CourseId = data.CourseId,
                                        EmployeeId = data.EmployeeId,
                                        ScheduleId = data.ScheduleId,
                                        ScheduleDate = schedule.ScheduledDate.Date,
                                        Location = data.Location,
                                        Classification = data.Classification,
                                        ExpiryDate = data.ExpiryDate,
                                        EmployeeName = data.EmployeeName,
                                        EmployeeEmail = data.PrimaryEmail + (!string.IsNullOrEmpty(data.SecondaryEmail) ? $";{data.SecondaryEmail}" : string.Empty),
                                        SendNotifyEmail = "Y",
                                        Certificate = new AddCertificateRequestModel()
                                        {
                                            FileId = data.FileId,
                                            FileName = $"trainingfile{fileType}",
                                            UniqueName = uniqueName,
                                            FilePath = string.Empty,
                                            FileType = fileType,
                                            FileSize = 0,
                                        }
                                    };
                                    var courseEmployeeResponse = await AddUpdateCourseEmployeeAsync(courseEmployeeRequest, emailTemplate, true);
                                }
                            }
                        }
                        catch { continue; }
                    }

                    if (!string.IsNullOrEmpty(_sessionTokenHandler.SessionToken.PrimaryEmail))
                    {
                        var rosterListUrl = _appSettingData.GetValue(AppSetting_Keys.ROSTER_LIST_URL);

                        List<EmailNotification> emailNotifications = new List<EmailNotification>();
                        emailTemplate = await _emailNotificationData.GetEmailTemplateByName(Email_Template.GENERATE_CERTIFICATE_PROCESS_END);

                        EmailNotification emailNotification = _scheduleData.CreateEmailNotification(emailTemplate, $"{_sessionTokenHandler.SessionToken.EmployeeName}", _sessionTokenHandler.SessionToken.PrimaryEmail, _sessionTokenHandler.SessionToken.SecondaryEmail, schedule.CourseFullName, schedule.ScheduleDateTime.FormatDate(), schedule.ScheduleDateTime.FormatTime(), schedule.Location, schedule.Trainer, string.Empty, schedule.ProviderFullName, rosterListUrl.Replace("{ScheduleId}", schedule.ScheduleId));
                        emailNotification.Subject = emailNotification.Subject.Replace("{CourseName}", schedule.CourseFullName);
                        emailNotifications.Add(emailNotification);

                        if (emailNotifications.Count > 0)
                            await _emailNotificationData.BulkInsertAsync(emailNotifications);
                    }
                }

                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Schedule_Actions.GENERATE_CERTIFICATE_END, AuditLog_Field.SYSTEM, GetFormattedDateTime(schedule.ScheduledDate, schedule.ScheduledTime), schedule.CourseFullName), AuditLog_Field.SYSTEM));
            }

            return new GenerateCertificateResponseModel()
            {
                Success = true
            };
        }        
        public string CreateCertificateFile(string certificateHtml, string employeeName, string courseFullName, DateTime scheduledDate, string location, string trainer)
        {
            var fileType = ".pdf";
            var uniqueName = $"{Guid.NewGuid()}{fileType}";
            var tempFilePath = Path.Combine(_appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH), _appSettingData.GetValue(AppSetting_Keys.TEMP_UPLOAD_FILE_PATH), uniqueName);

            try
            {
                if (string.IsNullOrEmpty(certificateHtml) && File.Exists(Path.Combine(_appSettings.ContentRootPath, "asset", "TrainingCertificateTemplate.html")))
                {
                    certificateHtml = File.ReadAllText(Path.Combine(_appSettings.ContentRootPath, "asset", "TrainingCertificateTemplate.html"));
                    certificateHtml = certificateHtml.Replace("##LOGO_IMG_PATH##", Path.Combine(_appSettings.ContentRootPath, "asset", "black-logo.png")).Replace("##COMPLETATION_IMG_PATH##", Path.Combine(_appSettings.ContentRootPath, "asset", "completation.png")).Replace("##COURSE_NAME##", courseFullName.ToUpper()).Replace("##SCHEDULE_DATE##", scheduledDate.Format()).Replace("##LOCATION##", location.ToUpper()).Replace("##TRAINER##", trainer.ToUpper());
                }
                if (!string.IsNullOrEmpty(certificateHtml))
                {
                    var names = employeeName.Split(',');
                    var firstName = names.Length > 1 ? names[1] : string.Empty;
                    var lastName = names[0];

                    _pdfHelper.Convert(certificateHtml.Replace("##EMPLOYEE_NAME##", $"{firstName.Trim()} {lastName.Trim()}".ToUpper()), tempFilePath);
                }
            }
            catch { }
            return tempFilePath;
        }

        #endregion

        #region Helpers
        private AddAuditLogModel GetAuditLogRequestModel(string message, string emplName = "")
        {
            return new AddAuditLogModel()
            {
                EmplName = string.IsNullOrEmpty(emplName) ? (_sessionTokenHandler?.SessionToken?.FirstName ?? "-") : emplName,
                AppId = Convert.ToInt32(ApplicationEnum.MyTraining),
                ModuleId = Convert.ToInt32(ModuleEnum.EmployeeRecord),
                Activity = message
            };
        }
        public void _validateModel(AddUpdateCourseEmployeeRequestModel model)
        {
            //_validateRequiredField(Employees_Fields.COURSE_EMPLOYEE_ID, model.CourseEmployeeId);
            _validateRequiredField(Employees_Fields.COURSE_ID, model.CourseId);
            _validateRequiredField(Employees_Fields.EMPLOYEE_ID, model.EmployeeId);
            //_validateRequiredField(Employees_Fields.CLASSIFICATION, model.Classification);
            _validateRequiredField(Employees_Fields.EMPLOYEE_NAME, model.EmployeeName);
        }
        private EmailNotification CreateEmailNotification(EmailTemplateModel emailTemplate, string employeeName, string primaryEmail, string secondaryEmail, string courseName, string scheduleDate, string scheduleTime, string location, string trainer)
        {
            if (emailTemplate != null && !string.IsNullOrEmpty(primaryEmail))
            {
                if (emailTemplate != null)
                {
                    var companyName = _appSettings.Communications.CompanyName;
                    var serviceDeskEmail = _appSettingData.GetValue(AppSetting_Keys.SERVICE_DESK_EMAILID);

                    EmailNotification emailNotification = EmailNotification.Create(emailTemplate);
                    switch (emailTemplate.TemplateName)
                    {
                        case Email_Template.TRAINING_ROSTER_ADDED:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ScheduleTime}", scheduleTime).Replace("{Location}", location).Replace("{Trainer}", trainer).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_ROSTER_ATTENDED:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ScheduleTime}", scheduleTime).Replace("{Location}", location).Replace("{Trainer}", trainer).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_ROSTER_MISSED:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ScheduleTime}", scheduleTime).Replace("{Location}", location).Replace("{Trainer}", trainer).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_ROSTER_REMOVED:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ScheduleTime}", scheduleTime).Replace("{Location}", location).Replace("{Trainer}", trainer).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_ROSTER_GENERATE_CERTIFICATE:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ServiceDeskEmail}", serviceDeskEmail).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_ROSTER_UPLOAD_CERTIFICATE:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ServiceDeskEmail}", serviceDeskEmail).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_ROSTER_UPLOAD_ACKNOWLEDGEMENT:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ServiceDeskEmail}", serviceDeskEmail).Replace("{CompanyName}", companyName);
                            break;
                    }

                    emailNotification.ToEmailId = (primaryEmail + (!string.IsNullOrEmpty(secondaryEmail) ? $";{secondaryEmail}" : string.Empty)).TrimEnd(';');
                    return emailNotification;
                }
            }
            return null;
        }
        #endregion
    }
}
