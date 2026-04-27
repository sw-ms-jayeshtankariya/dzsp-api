using access.portal.Interface;
using component.common.model;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.exception;
using component.helper;
using component.sessiontoken;
using db.portal.Entity;
using engine.portal.Interface;
using model.portal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static component.helper.EnumHelper;
using AuditLog_Action = component.common.model.Struct.EPortal.Database.AuditLogs.FormEngine_Action;
using Email_Template = component.common.model.Struct.EPortal.Database.EmailTemplates;
using FormEngine_Field = component.common.model.Struct.EPortal.Database.FormEngines.Field;

namespace engine.portal
{
    public class FormEngine : ValidationHelper, IFormEngine
    {
        #region Properties
        private readonly IFormEngineData _formEngineData;
        private readonly ISessionTokenHandler _sessionTokenHandler;
        public string EmployeeName = string.Empty;
        private readonly IAuditLogData _auditLogData;
        public string EmployeeId = string.Empty;
        public readonly IEmailNotificationData _notificationData;
        public readonly IEmailTemplateData _emailTemplateData;
        private readonly AppSettings _appSettings;
        private readonly IGroupApproverData _groupApproverData;
        #endregion

        public FormEngine(IFormEngineData formEngineData, IGroupApproverData groupApproverData, ISessionTokenHandler sessionTokenHandler, AppSettings appSettings, IEmailTemplateData emailTemplateData, IEmailNotificationData notificationData, IAuditLogData auditLogData)
        {
            _formEngineData = formEngineData;
            _sessionTokenHandler = sessionTokenHandler;
            _auditLogData = auditLogData;
            _notificationData = notificationData;
            _emailTemplateData = emailTemplateData;
            _appSettings = appSettings;
            _groupApproverData = groupApproverData;
            EmployeeId = _sessionTokenHandler?.SessionToken?.EmployeeId;
            EmployeeName = _sessionTokenHandler?.SessionToken?.FirstName;
        }

        public async Task<GetFormEngineResponseModel> GetAllAsync(GetFormEngineRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);
            var result = await _formEngineData.GetAllAsync(model);
            return result;
        }
        public async Task<ViewFormEngineModel> GetFormDetailById(string formKey)
        {
            var result = await _formEngineData.GetFormDetailById(formKey);
            return result;
        }
        public async Task<ViewFormContentModel> GetFormContentById(string formKey)
        {
            var result = await _formEngineData.GetFormContentById(formKey);
            return result;
        }
        public async Task<ViewFormApproversModel> GetFormApproversById(string formKey)
        {
            var result = await _formEngineData.GetFormApproversById(formKey);
            return result;
        }

        /// <summary>
        /// Add Form Approvers
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>

        public async Task<AddUpdateFormDetailResponseModel> UpsertFormDetails(AddUpdateFormDetailRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(FormEngine_Field.FORM_NUMBER, model.FormNumber);

            if (!string.IsNullOrEmpty(model.FormKey))
            {
                ViewFormEngineModel formExists = await _formEngineData.GetFormDetailById(model.FormKey);
                if (formExists == null || string.IsNullOrEmpty(formExists.FormKey))
                {
                    throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, FormEngine_Field.FORM_KEY);
                }
            }

            FormEngineModel formEngine = await _formEngineData.GetFormDetailByFormNumber(model.FormNumber);
            if (formEngine != null && (string.IsNullOrEmpty(model.FormKey) || model.FormKey != formEngine.FormKey))
                throw new BadRequestCustomException(CommonException.ALREADY_EXIST, FormEngine_Field.FORM_NUMBER);

            if (model.IsVersionChange && !string.IsNullOrEmpty(model.FormKey))
            {
                string newFormKey = await _formEngineData.CreateFormEngineDuplicate(model.FormKey, EmployeeId);
                model.FormKey = newFormKey;
            }

            string Id = await _formEngineData.UpsertFormDetails(model, EmployeeId);

            if (!string.IsNullOrEmpty(Id))
            {
                _ = await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.FORM_ENGINE_UPDATE, EmployeeName, model.FormName, GetEnumDescription((ApplicationEnum)model.AppId)), Convert.ToInt32(ModuleEnum.FormEngine)));
            }

            return new AddUpdateFormDetailResponseModel()
            {
                Success = !string.IsNullOrEmpty(Id),
                FormKey = Id
            };
        }
        public async Task<AddUpdateFormContentResponseModel> UpsertFormContent(AddUpdateFormContentRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(FormEngine_Field.FORM_KEY, model.FormKey);
            //_validateRequiredField(FormEngine_Field.FORM_DATA, model.FormData);

            ViewFormEngineModel formExists = await _formEngineData.GetFormDetailById(model.FormKey);
            if (formExists == null || string.IsNullOrEmpty(formExists.FormKey))
            {
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, FormEngine_Field.FORM_KEY);
            }

            int Id = await _formEngineData.UpsertFormContent(model, EmployeeId);

            //if (Id > 0)
            //{
            //    _ = await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.FORM_ENGINE_UPDATE, EmployeeName, formExists.FormName, formExists.AppName), Convert.ToInt32(ModuleEnum.FormEngine)));
            //}

            return new AddUpdateFormContentResponseModel()
            {
                Success = Id > 0
            };
        }
        public async Task<AddUpdateFormApproversResponseModel> UpsertFormApprovers(AddUpdateFormApproversRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(FormEngine_Field.FORM_KEY, model.FormKey);
            _validateRequiredField(FormEngine_Field.MIS_ID, model.MISId);

            ViewFormEngineModel formDetail = await _formEngineData.GetFormDetailById(model.FormKey);
            if (formDetail == null || string.IsNullOrEmpty(formDetail.FormKey))
            {
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, FormEngine_Field.FORM_KEY);
            }



            int Id = await _formEngineData.UpsertFormApprovers(model, EmployeeId);
            if (Id > 0)
            {
                _ = await SendApproversUserNotification(formDetail, EmployeeName, model);
                // _ = await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.FORM_ENGINE_UPDATE, EmployeeName, formDetail.FormName, formDetail.AppName), Convert.ToInt32(ModuleEnum.FormEngine)));
            }

            return new AddUpdateFormApproversResponseModel()
            {
                Success = Id > 0
            };
        }

        public async Task<bool> SendApproversUserNotification(ViewFormEngineModel formDetail, string EmployeeName, AddUpdateFormApproversRequestModel model)
        {
            List<string> approvers = new();
            if (formDetail.MisId != model.MISId)
            {
                approvers.Add(model.MISId);
            }
            approvers.AddRange(model.Approvers.Where(x => x.Action == (int)ActionEnum.Add).Select(x => x.GroupKey).Distinct().ToList());
            if (approvers.Any())
            {

                (List<GroupApprover> groups, List<GroupUsers> userList) = await _groupApproverData.GetByIdAsync(approvers);
                EmailTemplateModel emailTemplate = await _emailTemplateData.GetEmailTemplateByName(Email_Template.FORM_APPROVAL_ASSIGNMENT);
                List<EmailNotification> emailResponses = new();
                if (userList.Any() && emailTemplate != null)
                {
                    string companyName = _appSettings.Communications.CompanyName;
                    var grouplist = new List<string>();
                    foreach (var approver in model.Approvers)
                    {
                        foreach (var grp in groups)
                        {
                            if (approver.GroupKey == grp.GroupKey)
                            {
                                grouplist.Add(grp.GroupName);
                            }
                        }
                    }
                    string group = GetCommaSeparatedValues(grouplist.ToArray());
                    if (!String.IsNullOrEmpty(group))
                    {
                        _ = await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.FORM_ENGINE_GROUP_APPROVER_ADD, EmployeeName, group, formDetail.FormName), Convert.ToInt32(ModuleEnum.FormEngine)));

                    }


                    foreach (GroupUsers user in userList)
                    {
                        string groupName = groups.Where(x => x.GroupKey == user.GroupKey).Select(x => x.GroupName).FirstOrDefault();



                        EmailNotification emailNotification = new()
                        {
                            Id = 0,
                            CreatedDate = DateTime.Now,
                            EmailTemplateId = emailTemplate.Id,
                            Message = emailTemplate.Message,
                            Subject = emailTemplate.Subject,
                            IsSent = false
                        };

                        emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", user.FirstName + ' ' + user.LastName);
                        emailNotification.Message = emailNotification.Message.Replace("{CompanyName}", companyName);
                        emailNotification.Message = emailNotification.Message.Replace("{GroupName}", groupName);
                        emailNotification.Message = emailNotification.Message.Replace("{FormName}", formDetail.FormName);

                        //emailNotification.Message = emailNotification.Message.Replace("{AppName}", appName);

                        if (!string.IsNullOrEmpty(user.PrimaryEmail))
                        {
                            emailNotification.ToEmailId = user.PrimaryEmail;
                            if (user.SecondaryEmailNotify == "Y" && !string.IsNullOrEmpty(user.SecondaryEmail))
                            {
                                emailNotification.ToEmailId = (emailNotification.ToEmailId + ";" + user.SecondaryEmail).TrimStart(';');
                            }
                        }
                        else
                        {
                            emailNotification.ToEmailId = "-";
                            emailNotification.IsSent = true;
                            emailNotification.Error = "To EmailId is not Specified.";
                            emailNotification.SendDateTime = DateTime.Now;
                            emailResponses.Add(emailNotification);
                        }
                        emailResponses.Add(emailNotification);
                    }
                    //Bulk Insert in Notification Table
                    await _notificationData.BulkInsertAsync(emailResponses);
                }
            }
            return true;
        }

        private AddAuditLogModel GetAuditLog(string Message, int moduleId)
        {
            return new AddAuditLogModel()
            {
                EmplName = EmployeeName,
                AppId = Convert.ToInt32(ApplicationEnum.Eportal),
                ModuleId = moduleId,
                Activity = Message
            };
        }
        private string GetCommaSeparatedValues(string[] data)
        {
            if (data == null)
                return string.Empty;
            return string.Join(",", data);
        }
    }
}
