using access.portal.Interface;

using AutoMapper;

using component.common.model;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.exception;
using component.helper;
using component.sessiontoken;

using engine.portal.Interface;

using model.portal;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using static component.helper.EnumHelper;

using AuditLog_Action = component.common.model.Struct.EPortal.Database.AuditLogs.Role_Action;
using Email_Template = component.common.model.Struct.EPortal.Database.EmailTemplates;
using Role_Field = component.common.model.Struct.EPortal.Database.Roles.Field;

namespace engine.portal
{
    public class RoleEngine : ValidationHelper, IRoleEngine
    {
        #region Properties
        private readonly IRoleData _roleData;
        private readonly IMapper _mapper;
        private readonly ISessionTokenHandler _sessionTokenHandler;
        private readonly AppSettings _appSettings;
        private readonly IEmployeeRoleData _employeeRoleData;
        private readonly IUserData _userData;
        private readonly IEmailTemplateData _emailTemplateData;
        private readonly IEmailNotificationData _notificationData;
        private readonly IAuditLogData _auditLogData;
        public string EmployeeName = string.Empty;
        #endregion

        public RoleEngine(IRoleData roleData, IMapper mapper, ISessionTokenHandler sessionTokenHandler, AppSettings appSettingData, IEmployeeRoleData employeeRoleData, IUserData userData
            , IEmailTemplateData emailTemplateData, IEmailNotificationData notificationData, IAuditLogData auditLogData)
        {
            _roleData = roleData;
            _mapper = mapper;
            _sessionTokenHandler = sessionTokenHandler;
            _appSettings = appSettingData;
            _employeeRoleData = employeeRoleData;
            _userData = userData;
            _emailTemplateData = emailTemplateData;
            _notificationData = notificationData;
            _auditLogData = auditLogData;
        }
        /// <summary>
        /// Get All Roles
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        public async Task<GetRoleResponseModel> GetAllAsync(GetRoleRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _roleData.GetAllAsync(model);
        }
        /// <summary>
        /// Get Role by Id
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        public async Task<ViewRoleModel> GetAsync(int roleId)
        {
            var role = await _roleData.GetByIdAsync(roleId);
            if (role == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, Role_Field.ROLEID);

            ViewRoleModel roleModel = _mapper.Map<ViewRoleModel>(role);

            roleModel.RoleModules = await _roleData.GetRoleModuleAsync(appId: role.AppId, roleId: roleId);
            return roleModel;
        }
        /// <summary>
        /// Add Role
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        public async Task<AddRoleResponseModel> AddAsync(AddRoleRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Role_Field.ROLENAME, model.RoleName);
            _validatePositiveNumber(Role_Field.APPID, model.AppId);
            _validatePositiveNumber(Role_Field.STATUS, model.Status);

            Role role = await _roleData.GetByNameAsync(model.RoleName, model.AppId);
            if (role != null)
                throw new BadRequestCustomException(CommonException.ALREADY_EXIST, Role_Field.ROLENAME);

            role = _mapper.Map<Role>(model);

            string createdByuser = _sessionTokenHandler?.SessionToken?.EmployeeId;

            role.CreatedBy = createdByuser;
            role.ModifiedBy = createdByuser;

            role.Status = role.Status <= 0 ? (int)AccountStatus.Active : role.Status;

            int roleId = await _roleData.AddAsync(role);

            if (roleId > 0 && model.RoleModules != null && model.RoleModules.Any())
            {
                string userId = _sessionTokenHandler?.SessionToken?.EmployeeId;
                await _roleData.UpsertRoleModuleAsync(model.RoleModules, roleId, userId);
            }
            if (roleId > 0)
            {
                EmployeeName = _sessionTokenHandler?.SessionToken?.FirstName;
                _ = await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.ROLE_CREATION, EmployeeName, role.RoleName, GetEnumDescription((ApplicationEnum)role.AppId))));
            }

            return new AddRoleResponseModel()
            {
                Success = roleId > 0
            };
        }
        /// <summary>
        /// Update Role
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        /// <exception cref="NotFoundCustomException"></exception>
        public async Task<UpdateRoleResponseModel> UpdateAsync(UpdateRoleRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Role_Field.ROLENAME, model.RoleName);
            _validatePositiveNumber(Role_Field.STATUS, model.Status);
            _validatePositiveNumber(Role_Field.APPID, model.AppId);

            Role role = await _roleData.GetByNameAsync(model.RoleName, model.AppId);
            if (role != null && model.RoleId != role.RoleId)
                throw new BadRequestCustomException(CommonException.ALREADY_EXIST, Role_Field.ROLENAME);

            role ??= await _roleData.GetByIdAsync(model.RoleId);

            if (role == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Role_Field.ROLEID);

            bool isInActivated = role.Status == (int)AccountStatus.Active && model.Status == (int)AccountStatus.InActive;

            if (role.IsDefault == 1 && role.IsAdmin == 1)
                throw new BadRequestCustomException(CommonException.CANT_UPDATE_DEFAULT_ROLE, Role_Field.ROLENAME);

            role = _mapper.Map<Role>(model);

            string modifiedByuser = _sessionTokenHandler?.SessionToken?.EmployeeId;
            role.ModifiedBy = modifiedByuser;
            role.IsDeleted = "N";

            var count = await _roleData.UpdateAsync(role);
            EmployeeName = _sessionTokenHandler?.SessionToken?.FirstName;
            if (isInActivated)
            {
                await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.ROLE_INACTIVE, EmployeeName, role.RoleName, GetEnumDescription((ApplicationEnum)role.AppId))));
            }
            if (count > 0 && model.RoleModules != null && model.RoleModules.Any())
            {
                await _roleData.UpsertRoleModuleAsync(model.RoleModules, model.RoleId, modifiedByuser);
            }
            if (count > 0)
            {
                _ = SendRoleUpdateEmailToUsers(model.RoleId, model.RoleName, modifiedByuser, isInActivated);
            }
            await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.ROLE_UPDATE, EmployeeName, role.RoleName, GetEnumDescription((ApplicationEnum)role.AppId))));

            return new UpdateRoleResponseModel()
            {
                Success = count > 0
            };
        }
        /// <summary>
        /// Delete Role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        /// <exception cref="NotFoundCustomException"></exception>
        public async Task<UpdateRoleResponseModel> DeleteAsync(int roleId)
        {
            var role = await _roleData.GetByIdAsync(roleId) ?? throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Role_Field.ROLEID);
            if (role.IsDefault == 1)
                throw new BadRequestCustomException(CommonException.CANT_DELETE_DEFAULT_ROLE, Role_Field.ROLENAME);

            GetEmployeeRoleResponseModel data = await _employeeRoleData.GetEmployeeRoleByEmployeeIdRoleId(roleId: roleId);

            if (data != null && data.EmployeeRoles.Count > 0)
            {
                throw new BadRequestCustomException(CommonException.UNASSIGN_USER_TO_ROLE, Role_Field.ROLEID);
            }

            role.IsDeleted = "Y";
            var count = await _roleData.UpdateAsync(role);
            if (roleId > 0)
            {
                EmployeeName = _sessionTokenHandler?.SessionToken?.FirstName;
                _ = await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.ROLE_DELETE, EmployeeName, role.RoleName, GetEnumDescription((ApplicationEnum)role.AppId))));
            }
            return new UpdateRoleResponseModel()
            {
                Success = count > 0
            };
        }

        public async Task<List<ViewRoleModuleModel>> GetRoleModulesAsync(int appId)
        {
            List<ViewRoleModuleModel> list = await _roleData.GetRoleModuleAsync(appId: appId);
            return list;
        }
        public async Task<GetAssignedUserResponseModel> GetAssignedUserCount(int roleId)
        {
            GetEmployeeRoleResponseModel data = await _employeeRoleData.GetEmployeeRoleByEmployeeIdRoleId(roleId: roleId);
            int count = 0;
            if (data != null)
            {
                count = data.EmployeeRoles.Count;
            }
            return new GetAssignedUserResponseModel()
            {
                Success = true,
                Assigned = count //> 0
            };
        }
        /// <summary>
        /// Get All Apllication
        /// </summary>
        /// <returns></returns>
        public async Task<GetApplicationResponseModel> GetAllApplication()
        {
            return await _roleData.GetAllApplication();
        }

        #region Helpers
        private AddAuditLogModel GetAuditLog(string Message)
        {
            return new AddAuditLogModel()
            {
                EmplName = EmployeeName,
                AppId = Convert.ToInt32(ApplicationEnum.Eportal),
                ModuleId = Convert.ToInt32(ModuleEnum.RoleManagement),
                Activity = Message
            };
        }
        private async Task<bool> SendRoleUpdateEmailToUsers(int roleId, string roleName, string modifiedByuser, bool isInActivated = false)
        {
            List<ViewUserModel> userList = await _userData.GetEmployeesByRoleId(roleId);
            EmailTemplateModel emailTemplates = await _emailTemplateData.GetEmailTemplateByName(Email_Template.ROLE_UPDATE_NOTIFICATION);

            if (isInActivated)
            {
                emailTemplates = await _emailTemplateData.GetEmailTemplateByName(Email_Template.ROLE_REVOKE_NOTIFICATION);
            }

            List<EmailNotification> emailResponses = new();
            if (userList.Any())
            {
                GetEmployeeRoleResponseModel employeeRoleData = await _employeeRoleData.GetEmployeeRoleByEmployeeIdRoleId(roleId: roleId);
                List<EmployeeRole> employeeRoles = new();
                foreach (ViewUserModel user in userList)
                {
                    EmailTemplateModel emailTemplate = new()
                    {
                        ApplicationType = emailTemplates.ApplicationType,
                        Id = emailTemplates.Id,
                        Message = emailTemplates.Message,
                        ReplaceTags = emailTemplates.ReplaceTags,
                        Subject = emailTemplates.Subject,
                        TemplateName = emailTemplates.TemplateName,
                    };
                    //For Unassignment of Role if Role DeActivated
                    if (isInActivated && employeeRoleData != null && employeeRoleData.EmployeeRoles.Any() && employeeRoleData.EmployeeRoles.Where(x => x.EMPL_ID == user.EmployeeId && x.ROLE_ID == roleId).Any())
                    {
                        var empRoleData = employeeRoleData.EmployeeRoles.Where(x => x.EMPL_ID == user.EmployeeId && x.ROLE_ID == roleId).FirstOrDefault();
                        EmployeeRole empRole = new()
                        {
                            EMPL_ID = user.EmployeeId,
                            ROLE_ID = roleId,
                            ASSIGN_DT = (empRoleData.ASSIGN_DT == null || (empRoleData.ASSIGN_DT != null && Convert.ToDateTime(empRoleData.ASSIGN_DT).Date > DateTime.Now)) ? DateTime.Now : empRoleData.ASSIGN_DT,
                            EXPIRE_DT = DateTime.Now,
                            MODIFIED = DateTime.Now,
                            MODIFIEDBY = modifiedByuser,
                            DEP_KEYS = empRoleData.DEP_KEYS
                        };
                        employeeRoles.Add(empRole);
                        emailTemplate.Message = emailTemplate.Message.Replace("{RevokedRoleDetail}", roleName + " " + DateTime.Now.Date.Format());
                    }
                    emailTemplate.Message = emailTemplate.Message.Replace("{EmployeeName}", user.FirstName + ' ' + user.LastName);
                    emailTemplate.Message = emailTemplate.Message.Replace("{RoleName}", roleName);
                    emailTemplate.Message = emailTemplate.Message.Replace("{SenderName}", string.Empty);
                    emailTemplate.Message = emailTemplate.Message.Replace("{CompanyName}", _appSettings.Communications.CompanyName);

                    EmailNotification emailNotification = new()
                    {
                        Id = 0,
                        CreatedDate = DateTime.Now,
                        EmailTemplateId = emailTemplate.Id,
                        Message = emailTemplate.Message,
                        Subject = emailTemplate.Subject,
                        IsSent = false
                    };

                    if (!string.IsNullOrEmpty(user.PrimaryEmail))
                    {
                        emailNotification.ToEmailId = user.PrimaryEmail;
                        if (!string.IsNullOrEmpty(user.SecondaryEmail) && user.SecondaryEmailNotify)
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

                if (isInActivated && employeeRoles.Any())
                    await _employeeRoleData.UpsertRoleModuleAsync(employeeRoles);
            }
            return true;
        }
        #endregion
    }
}
