using access.portal.Interface;

using AutoMapper;

using component.authentication;
using component.common.model;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.exception;
using component.helper;
using component.helper.Interface;
using component.sessiontoken;

using engine.portal.Interface;

using model.portal;

using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

using static component.common.model.Struct.CommonException;
using static component.common.model.Struct.EPortal.Database.AppSetting;
using static component.helper.EnumHelper;

using AppSetting_Keys = component.common.model.Struct.EPortal.Database.AppSetting.AppSettingKeys;
using AuditLog_Action = component.common.model.Struct.EPortal.Database.AuditLogs.User_Action;
using AuditLog_Field = component.common.model.Struct.EPortal.Database.AuditLogs.Field;
using Email_Template = component.common.model.Struct.EPortal.Database.EmailTemplates;
using Users_Error = component.common.model.Struct.EPortal.ApiRoute.UserApiRoute.Error;
using Users_Field = component.common.model.Struct.EPortal.Database.Users.Field;

namespace engine.portal
{
    public class UserEngine : ValidationHelper, IUserEngine
    {
        #region Properties
        private readonly IUserData _userData;
        private readonly ISessionTokenHandler _sessionTokenHandler;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        private readonly AppSettings _appSettings;
        private readonly IEmailTemplateData _emailTemplateData;
        private readonly IEmailNotificationData _notificationData;
        private readonly IAppSettingData _appSettingData;
        private readonly ICryptographyHelper _cryptographyHelper;
        private readonly IEmployeeRoleData _employeeRoleData;
        private readonly UserApplicationAccess _userApplicationAccess;
        private readonly IAuditLogData _auditLogData;
        public string EmployeeName = string.Empty;
        #endregion

        public UserEngine(IUserData userData, ISessionTokenHandler sessionTokenHandler, ITokenService tokenService, IMapper mapper, AppSettings appSettings, IEmailTemplateData emailTemplateData,
             IEmailNotificationData notificationData, IAppSettingData appSettingData, ICryptographyHelper cryptographyHelper, IEmployeeRoleData employeeRoleData, UserApplicationAccess userApplicationAccess, IAuditLogData auditLogData)
        {
            _userData = userData;
            _sessionTokenHandler = sessionTokenHandler;
            _tokenService = tokenService;
            _mapper = mapper;
            _appSettings = appSettings;
            _emailTemplateData = emailTemplateData;
            _notificationData = notificationData;
            _appSettingData = appSettingData;
            _cryptographyHelper = cryptographyHelper;
            _employeeRoleData = employeeRoleData;
            _userApplicationAccess = userApplicationAccess;
            _auditLogData = auditLogData;
            EmployeeName = _sessionTokenHandler?.SessionToken?.FirstName ?? "-";
        }
        public async Task<ViewUserModel> GetAsync(string employeeId)
        {
            _validateRequiredField(Users_Field.EMPLOYEE_ID, employeeId);

            var user = await _userData.GetByIdAsync(employeeId);
            if (user == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);

            GetEmployeeRoleResponseModel data = await _employeeRoleData.GetEmployeeRoleByEmployeeIdRoleId(employeeId: employeeId);
            user.Roles = (data != null && data.EmployeeRoles.Any()) ? _mapper.Map<List<EmployeeRole>>(data.EmployeeRoles) : null;

            return _mapper.Map<ViewUserModel>(user);
        }
        public async Task<UserRegistrationResponseModel> VerifyRegistration(UserRegistrationRequestModel model)
        {
            try
            {
                if (model == null)
                    throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

                _validateRequiredField(Users_Field.EMPLOYEE_ID, model.EmployeeId);
                _validateEmail(Users_Field.EMAIL, model.Email);
                _validateRequiredField(Users_Field.LAST_NAME, model.LastName);
                _validateYear(Users_Field.YEAR_OF_BIRTH, model.YearOfBirth);
                _validatePhoneNumber(Users_Field.PHONE_NUMBER, model.PhoneNumber);
                _validateRequiredField(Users_Field.PHONE_NUMBER_TYPE, model.PhoneNumberType);

                int maxRegistrationFailedAttempt = int.Parse(_appSettingData.GetValue(AppSettingKeys.MAX_REGISTRATION_FAILED_ATTEMPT));
                int registrationUnlockTime = int.Parse(_appSettingData.GetValue(AppSettingKeys.REGISTRATION_UNLOCKTIME));

                var PreRegistrationuser = await _userData.GetPreRegistrationByIdAsync(model.EmployeeId);
                if (PreRegistrationuser != null)
                {
                    if (PreRegistrationuser.FailedRegistrationAttemptDate.HasValue && PreRegistrationuser.FailedRegistrationAttempt > 0
                        && DateTime.Now.Subtract(PreRegistrationuser.FailedRegistrationAttemptDate.Value).TotalMinutes >= registrationUnlockTime)
                    {
                        await _userData.DeletePreRegestrationAsync(model.EmployeeId);
                    }
                    else if (PreRegistrationuser.FailedRegistrationAttempt >= maxRegistrationFailedAttempt)
                    {

                        throw new BadRequestCustomException(Users_Error.MAX_ATTEMPT, Users_Field.EMPLOYEE_ID);
                    }
                }

                var result = await _userData.VerifyRegistration(model);

                if (result == null)
                    throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, CommonException.NO_RECORD_FOUND);
                if (!result.Success)
                {
                    await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.FAILED_REGISTER, model.EmployeeId, model.Email)));
                }
                return result;
            }
            catch (Exception ex)
            {
                if (ex.GetType() == typeof(BadRequestCustomException))
                {
                    switch (((BadRequestCustomException)ex).ErrorCode)
                    {
                        case Users_Error.MAX_ATTEMPT:
                            await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.MAX_FAILED_REGISTER, model.EmployeeId), AuditLog_Field.SYSTEM));
                            break;
                        default:
                            break;
                    }
                }
                throw;
            }
        }
        public async Task<AddUserResponseModel> AddAsync(AddUserRequsetModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Users_Field.EMPLOYEE_ID, model.EmployeeId);
            _validateRequiredField(Users_Field.LAST_NAME, model.LastName);
            _validateEmail(Users_Field.EMAIL, model.Email);
            _validatePassword(Users_Field.PASSWORD, model.Password);
            _validateYear(Users_Field.YEAR_OF_BIRTH, model.YearOfBirth);
            _validatePhoneNumber(Users_Field.PHONE_NUMBER, model.PhoneNumber);
            _validateRequiredField(Users_Field.PHONE_NUMBER_TYPE, model.PhoneNumberType);

            var userReistrationRequest = new UserRegistrationRequestModel()
            {
                EmployeeId = model.EmployeeId,
                Email = model.Email,
                Annex = model.Annex,
                YearOfBirth = model.YearOfBirth,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                PhoneNumberType = model.PhoneNumberType
            };

            var userReistrationResponse = await _userData.VerifyRegistration(userReistrationRequest);
            if (userReistrationResponse != null)
            {
                if (userReistrationResponse.Success)
                {
                    if (userReistrationResponse.User != null)
                    {
                        var user = _mapper.Map<User>(userReistrationResponse.User);
                        user.Password = model.Password;
                        user.PrimaryEmail = model.Email;
                        user.PhoneNumber = model.PhoneNumber;
                        user.PhoneNumberType = model.PhoneNumberType;
                        user.Thumbprint = model.Thumbprint;
                        user.ExpirationDate = model.ExpirationDate;
                        user.IssuerName = model.IssuerName;
                        int count;
                        if (user.Status == ((int)AccountStatus.InActive).ToString())
                        {
                            user.LastName = model.LastName;
                            await _userData.UpdateEmployeePassword(user);
                            count = await _userData.UpdateRegestrationAsync(user);
                            EmployeeName = user.FirstName;
                            await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.RE_REGISTER, user.FirstName, user.EmployeeId, user.PrimaryEmail, GetEnumDescription(ApplicationEnum.Eportal))));
                        }
                        else
                        {
                            count = await _userData.AddAsync(user);
                            EmployeeName = user.FirstName;
                            await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.REGISTER, user.FirstName, GetEnumDescription(ApplicationEnum.Eportal))));
                        }

                        return new AddUserResponseModel()
                        {
                            Success = count > 0
                        };
                    }
                }
                // throw new BadRequestCustomException(CommonException.ALREADY_EXIST, Users_Field.EMPLOYEE_ID);
            }
            throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, CommonException.NO_RECORD_FOUND);
        }
        public async Task<UpdateUserResponseModel> UpdateProfileAsync(UpdateUserProfileRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);
            string employeeId = _sessionTokenHandler?.SessionToken?.EmployeeId;
            if (string.IsNullOrEmpty(_appSettings.Authentication) && !string.IsNullOrEmpty(employeeId))
            {
                _validateRequiredField(Users_Field.EMPLOYEE_ID, employeeId);
                _validatePhoneNumber(Users_Field.PHONE_NUMBER, model.PhoneNumber);
                _validateEmail(Users_Field.EMAIL, model.PrimaryEmail);
                _validateEmail(Users_Field.EMAIL, model.SecondaryEmail, false);

                var user = await _userData.GetByIdAsync(employeeId);
                if (user == null)
                    throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);

                user = _mapper.Map<User>(model);

                var count = await _userData.UpdateProfileAsync(user);

                return new UpdateUserResponseModel()
                {
                    Success = count > 0
                };
            }
            throw new UnauthorizedCustomException(CommonException.UNAUTHORIZED, CommonException.UNAUTHORIZED);
        }
        public async Task<UpdateUserResponseModel> UpdateAsync(UpdateUserRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Users_Field.EMPLOYEE_ID, model.EmployeeId);
            _validatePhoneNumber(Users_Field.PHONE_NUMBER, model.PhoneNumber);
            _validateEmail(Users_Field.EMAIL, model.PrimaryEmail);
            _validateEmail(Users_Field.EMAIL, model.SecondaryEmail, false);
            _validateAccountStatus(Users_Field.STATUS, model.Status);
            _validateRequiredField(Users_Field.PHONE_NUMBER_TYPE, model.PhoneNumberType);

            var user = await _userData.GetByIdAsync(model.EmployeeId);
            if (user == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);

            var userData = user;
            user = _mapper.Map<User>(model);

            if (model.Roles != null && model.Roles.Any())
            {
                _validateRoleDates(model.Roles);
            }
            List<EmployeeRoleRequestModel> roles = new();
            GetEmployeeRoleResponseModel data = null;
            if (model.Status == (int)AccountStatus.Terminated)
            {
                data = await _employeeRoleData.GetEmployeeRoleByEmployeeIdRoleId(employeeId: user.EmployeeId);
                if (data != null && data.EmployeeRoles != null && data.EmployeeRoles.Any())
                {
                    foreach (var r in data.EmployeeRoles)
                    {
                        EmployeeRoleRequestModel role = new()
                        {
                            ACTION = (int)ActionEnum.Delete,
                            ASSIGN_DT = Convert.ToDateTime(r.ASSIGN_DT),
                            DEP_KEYS = r.DEP_KEYS,
                            EXPIRE_DT = DateTime.Now,
                            ROLE_ID = r.ROLE_ID
                        };
                        roles.Add(role);
                    }
                }
            }
            else { roles = model.Roles; }

            var count = await _userData.UpdateAsync(user: user, userId: _sessionTokenHandler?.SessionToken?.EmployeeId, roles);
            if (count > 0)
            {
                EmployeeName = _sessionTokenHandler?.SessionToken?.FirstName;
                await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.UPDATE_PROFILE, userData.FirstName)));
                if (model.Status == (int)AccountStatus.Active || model.Status == (int)AccountStatus.Locked)
                {
                    await SendRoleUpdateEmailToUsers(EmployeeName, model, userData);
                }
                if (model.Status == (int)AccountStatus.Terminated && data != null && data.EmployeeRoles != null && data.EmployeeRoles.Any())
                {
                    await SendEmailToAdminsOnUserTermination(userData, data.EmployeeRoles);
                }
            }

            return new UpdateUserResponseModel()
            {
                Success = count > 0
            };
        }
        public async Task<bool> DeleteAsync(string employeeId)
        {
            var user = await _userData.GetByIdAsync(employeeId);
            if (user == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);
            await _userData.UpdateAsync(user: user, userId: _sessionTokenHandler?.SessionToken?.EmployeeId);
            return true;
        }
        public async Task<GetUserFilterResponseModel> GetFilterAsync()
        {
            return await _userData.GetFilterAsync();
        }
        public async Task<GetUserResponseModel> GetAllAsync(GetUserRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);
            return await _userData.GetAllAsync(model);
        }
        public async Task<AuthenticationResult> LoginAsync(X509Certificate2 certificate)
        {
            User user = null;
            var isPKILogin = false;
            if (string.IsNullOrEmpty(_appSettings.Authentication) && !string.IsNullOrEmpty(_sessionTokenHandler?.SessionToken?.EmployeeId))
            {
                user = await _userData.GetByIdAsync(_sessionTokenHandler.SessionToken.EmployeeId);
                if (user == null)
                    throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, CommonException.NO_RECORD_FOUND);
            }
            else if (_appSettings.Authentication == "PKI")
            {
                isPKILogin = true;
                if (certificate != null)
                {
                    if (certificate.NotBefore.Date <= DateTime.Now.Date && certificate.NotAfter.Date >= DateTime.Now.Date)
                    {
                        user = await _userData.GetByThumbprint(certificate.Thumbprint);
                        if (user == null || user.Status == ((int)AccountStatus.Terminated).ToString())
                            throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, CommonException.NO_RECORD_FOUND);
                        else if (user.ExpirationDate != null && user.ExpirationDate.Value.Date < DateTime.Now.Date)
                            throw new BadRequestCustomException(CommonException.EXPIRED_CERTIFICATE, CommonException.EXPIRED_CERTIFICATE);
                        else if (user.Status == ((int)AccountStatus.Active).ToString() || user.Status == ((int)AccountStatus.Locked).ToString())
                            await _userData.UpdateLoginActivity(user);
                        else if (user.Status == ((int)AccountStatus.InActive).ToString())
                            throw new BadRequestCustomException(Users_Error.ACCOUNT_INACTIVE, Users_Field.EMPLOYEE_ID);
                        EmployeeName = user.FirstName;
                        await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.LOGIN, user.FirstName, GetEnumDescription(ApplicationEnum.Eportal))));
                    }
                    else
                        throw new BadRequestCustomException(CommonException.EXPIRED_CERTIFICATE, CommonException.EXPIRED_CERTIFICATE);
                }
                else
                    throw new BadRequestCustomException(CommonException.FILE_NOT_FOUND, CommonException.FILE_NOT_FOUND);
            }

            if (user == null)
                throw new UnauthorizedCustomException(CommonException.UNAUTHORIZED, CommonException.UNAUTHORIZED);

            var userModel = _mapper.Map<UserModel>(user);
            userModel.IsPKILogin = isPKILogin;

            var applications = await _userData.GetUserRoleApplicationModels(user.EmployeeId);
            if (!isPKILogin)
                _userApplicationAccess.Add(userModel.EmployeeId, applications);
            return await Task.FromResult(_tokenService.GenerateToken(userModel, applications));
        }
        public async Task<PKICertificateInfo> GetPKICertificateInfoAsync(X509Certificate2 certificate)
        {
            if (certificate != null)
            {
                if (certificate.NotBefore.Date <= DateTime.Now.Date && certificate.NotAfter.Date >= DateTime.Now.Date)
                {
                    var pkiCertificateInfo = new PKICertificateInfo() { IssuerName = certificate.IssuerName.Name, Thumbprint = certificate.Thumbprint, ExpirationDate = certificate.NotAfter.Date };
                    return await Task.FromResult(pkiCertificateInfo);
                }
                else
                    throw new BadRequestCustomException(CommonException.EXPIRED_CERTIFICATE, CommonException.EXPIRED_CERTIFICATE);
            }
            throw new BadRequestCustomException(CommonException.FILE_NOT_FOUND, CommonException.FILE_NOT_FOUND);
        }

        public async Task<AuthenticationResult> LoginAsync(LoginModel model)
        {
            try
            {
                if (string.IsNullOrEmpty(_appSettings.Authentication))
                {
                    if (model == null)
                        throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

                    _validateRequiredField(Users_Field.EMPLOYEE_ID, model.EmployeeId);
                    _validateRequiredField(Users_Field.PASSWORD, model.Password);

                    var user = await _userData.GetByLogin(model);
                    if (user == null)
                    {
                        await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.USER_NOT_FOUND, model.EmployeeId)));
                        throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, CommonException.NO_RECORD_FOUND);
                    }

                    int passwordExpireDays = int.Parse(_appSettingData.GetValue(AppSettingKeys.PASSWORD_EXPIRE_DAYS));
                    int PasswordExpireReminderDays = int.Parse(_appSettingData.GetValue(AppSettingKeys.PASSWORD_EXPIRE_REMINDER_DAYS));

                    var userModel = _mapper.Map<UserModel>(user);
                    if (user.LastPasswordChangeDate != null)
                    {
                        Int32 lastpasschangedays = DateTime.Now.Subtract(user.LastPasswordChangeDate.Value).Days;
                        if (lastpasschangedays >= passwordExpireDays)
                        {
                            //userModel.IsPasswordExpired = true;
                            throw new BadRequestCustomException(Password.PASSWORD_EXPIRED, Password.PASSWORD_EXPIRED);
                        }
                        else if ((passwordExpireDays - lastpasschangedays) <= PasswordExpireReminderDays)
                        {
                            userModel.PasswordReminderDays = passwordExpireDays - lastpasschangedays;
                            userModel.NotifyChangePassword = true;
                        }
                    }

                    var applications = await _userData.GetUserRoleApplicationModels(user.EmployeeId);
                    _userApplicationAccess.Add(userModel.EmployeeId, applications);

                    EmployeeName = userModel.FirstName;
                    await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.LOGIN, userModel.FirstName, GetEnumDescription(ApplicationEnum.Eportal))));

                    userModel.IsPKILogin = false;

                    return await Task.FromResult(_tokenService.GenerateToken(userModel, applications));
                }
                throw new UnauthorizedCustomException(CommonException.UNAUTHORIZED, CommonException.UNAUTHORIZED);
            }
            catch (Exception ex)
            {
                if (ex.GetType() == typeof(BadRequestCustomException))
                {
                    switch (((BadRequestCustomException)ex).ErrorCode)
                    {
                        case Users_Error.INVALID_CREDENTIAL:
                            await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.FAILED_LOGIN, model.EmployeeId)));
                            break;
                        case Users_Error.MAX_LOGIN_ATTEMPT:
                            await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.MAX_LOGIN_ATTEMPT, model.EmployeeId), AuditLog_Field.SYSTEM));
                            break;
                        default:
                            break;
                    }
                }
                throw;
            }
        }
        public async Task<AuthenticationResult> RefreshTokenAsync(RefreshTokenModel refreshTokenModel)
        {
            _validateRefreshTokenModel(refreshTokenModel);
            string decryptString = _cryptographyHelper.Decrypt(Encoding.UTF8.GetString(Convert.FromBase64String(refreshTokenModel.RefreshToken)), _appSettings.CryptoKey);
            var employeeId = JsonConvert.DeserializeObject<UserModel>(decryptString).EmployeeId;
            var user = await _userData.GetByIdAsync(employeeId);
            if (user == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);

            int passwordExpireDays = int.Parse(_appSettingData.GetValue(AppSettingKeys.PASSWORD_EXPIRE_DAYS));
            int lastPassChangeDays = DateTime.Now.Subtract(user.LastPasswordChangeDate.Value).Days;

            if (lastPassChangeDays >= passwordExpireDays)
            {
                throw new BadRequestCustomException(Password.PASSWORD_EXPIRED, Password.PASSWORD_EXPIRED);
            }
            return await Task.FromResult(_tokenService.GenerateToken(refreshTokenModel.RefreshToken, refreshTokenModel.AccessToken));
        }
        public async Task<ViewUserModel> GetUserProfileAsync()
        {
            User user = null;
            string employeeId = _sessionTokenHandler?.SessionToken?.EmployeeId;
            if (string.IsNullOrEmpty(_appSettings.Authentication) && !string.IsNullOrEmpty(employeeId))
            {
                _validateRequiredField(Users_Field.EMPLOYEE_ID, employeeId);

                user = await _userData.GetByIdAsync(employeeId);
                if (user == null)
                    throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);

                return _mapper.Map<ViewUserModel>(user);

            }
            throw new UnauthorizedCustomException(CommonException.UNAUTHORIZED, CommonException.UNAUTHORIZED);
        }
        public async Task<UpdateUserProfileResponseModel> UpdateUserProfileAsync(UpdateUserProfileRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            User user = null;
            string employeeId = _sessionTokenHandler?.SessionToken?.EmployeeId;
            if (string.IsNullOrEmpty(_appSettings.Authentication) && !string.IsNullOrEmpty(employeeId))
            {
                _validateRequiredField(Users_Field.EMPLOYEE_ID, employeeId);
                _validatePhoneNumber(Users_Field.PHONE_NUMBER, model.PhoneNumber);
                _validateEmail(Users_Field.EMAIL, model.PrimaryEmail);
                _validateEmail(Users_Field.EMAIL, model.SecondaryEmail, false);
                _validateRequiredField(Users_Field.PHONE_NUMBER_TYPE, model.PhoneNumberType);

                user = await _userData.GetByIdAsync(employeeId);

                if (user == null)
                    throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);

                user.PhoneNumber = model.PhoneNumber;
                user.PhoneNumberType = model.PhoneNumberType;
                user.PrimaryEmail = model.PrimaryEmail;
                user.SecondaryEmail = model.SecondaryEmail;
                user.SecondaryEmailNotify = model.SecondaryEmailNotify ? "Y" : "N";

                var count = await _userData.UpdateProfileAsync(user);
                await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.UPDATE_PROFILE, EmployeeName)));
                return new UpdateUserProfileResponseModel()
                {
                    Success = count > 0
                };
            }
            throw new UnauthorizedCustomException(CommonException.UNAUTHORIZED, CommonException.UNAUTHORIZED);
        }
        public async Task<ChangePasswordResponseModel> ChangePasswordAsync(ChangePasswordRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            if (string.IsNullOrEmpty(_appSettings.Authentication) && !string.IsNullOrEmpty(_sessionTokenHandler?.SessionToken?.EmployeeId))
            {
                _validateRequiredField(Users_Field.EMPLOYEE_ID, _sessionTokenHandler.SessionToken.EmployeeId);
                _validatePassword(Users_Field.CURRENT_PASSWORD, model.CurrentPassword, true);
                _validatePassword(Users_Field.NEW_PASSWORD, model.NewPassword, true);
                _validatePassword(Users_Field.CONFIMR_PASSWORD, model.ConfirmPassword, true);
                _validatePasswordMatch(model.NewPassword, model.ConfirmPassword, true);

                var user = await _userData.GetByIdAsync(_sessionTokenHandler.SessionToken.EmployeeId);
                if (user == null)
                    throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);
                else if (user.Password != _cryptographyHelper.Encrypt(model.CurrentPassword, null))
                    throw new NotFoundCustomException(CommonException.Password.PASSWORD_MISMATCH, Users_Field.EMPLOYEE_ID);
                else
                {
                    user.Password = model.NewPassword;
                    await _userData.UpdateEmployeePassword(user);
                    await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.PASSWORD_CHANGE, EmployeeName)));
                    return new ChangePasswordResponseModel()
                    {
                        Success = true
                    };
                }
            }
            throw new UnauthorizedCustomException(CommonException.UNAUTHORIZED, CommonException.UNAUTHORIZED);
        }
        public async Task<ForgotPasswordResponseModel> VerifyUser(string employeeId)
        {
            if (string.IsNullOrEmpty(employeeId))
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);
            var user = await _userData.GetByIdAsync(employeeId);
            if (user == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);
            else if (Convert.ToInt32(user.Status) != (int)AccountStatus.Active)
                throw new NotFoundCustomException(Users_Error.ACCOUNT_INACTIVE, Users_Field.EMPLOYEE_ID);
            else
            {
                return new ForgotPasswordResponseModel()
                {
                    Success = true,
                    EmployeeId = employeeId,
                    PrimaryEmail = user.PrimaryEmail,
                };
            }
        }
        public async Task<ForgotPasswordResponseModel> ResetPasswordAsync(ForgotPasswordRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);
            _validatePassword(Users_Field.PASSWORD, model.Password);
            var user = await _userData.GetByIdAsync(model.EmployeeId);
            if (user == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);
            else if (Convert.ToInt32(user.Status) != (int)AccountStatus.Active)
                throw new NotFoundCustomException(Users_Error.ACCOUNT_INACTIVE, Users_Field.EMPLOYEE_ID);
            else if (!string.IsNullOrEmpty(model.CurrentPassword) && user.Password != _cryptographyHelper.Encrypt(model.CurrentPassword, null))
                throw new NotFoundCustomException(CommonException.Password.PASSWORD_MISMATCH, Users_Field.EMPLOYEE_ID);
            user.Password = model.Password;
            await _userData.UpdateEmployeePassword(user);
            if (String.IsNullOrEmpty(EmployeeName) || EmployeeName.Contains("-"))
            {
                EmployeeName = user.FirstName;
            }
            await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.PASSWORD_RESET, EmployeeName)));
            return new ForgotPasswordResponseModel()
            {
                Success = true
            };
        }
        public async Task<int> EnableLockedUserAccount(int unlockTime, int status, int resetDay)
        {
            return await _userData.EnableLockedUserAccount(unlockTime, status, resetDay);
        }
        public async Task<bool> DisableUserAccountNotification(int activedays, int inactivedays, int status)
        {
            List<ViewUserModel> userList = await _userData.DisableUserAccountNotification(activedays, inactivedays, status);
            EmailTemplateModel emailTemplate = await _emailTemplateData.GetEmailTemplateByName(Email_Template._173_DAYS_NO_LOGON);
            List<EmailNotification> emailResponses = new();
            if (userList.Any())
            {
                string eportalWebSiteAddress = _appSettingData.GetValue(AppSettingKeys.EPORTAL_WEBSITE_ADDRESS);

                emailTemplate.Message = emailTemplate.Message.Replace("{" + AppSettingKeys.EPORTAL_WEBSITE_ADDRESS + "}", eportalWebSiteAddress);

                foreach (ViewUserModel user in userList)
                {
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
                        if (user.SecondaryEmailNotify && !string.IsNullOrEmpty(user.SecondaryEmail))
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
            return true;
        }
        public async Task<bool> TrainingScheduleStatusUpdateNotification(DateTime startDate, DateTime endDate)
        {
            List<TrainingScheduleNotification> trainingScheduleList = await _userData.GetTrainingScheduleUpdateNotification(startDate, endDate);
            List<EmailNotification> emailResponses = new();
            if (trainingScheduleList.Any())
            {
                EmailTemplateModel emailTemplate = await _emailTemplateData.GetEmailTemplateByName(Email_Template.TRAINING_SCHEDULE_STATUS_UPDATE_NOTIFICATION);

                foreach (var trainingSchedule in trainingScheduleList)
                {
                    var message = emailTemplate.Message.Replace("{CourseName}", trainingSchedule.CourseName);

                    EmailNotification emailNotification = new()
                    {
                        Id = 0,
                        CreatedDate = DateTime.Now,
                        EmailTemplateId = emailTemplate.Id,
                        Message = message,
                        Subject = emailTemplate.Subject,
                        IsSent = false
                    };

                    if (!string.IsNullOrEmpty(trainingSchedule.PrimaryEmail))
                    {
                        emailNotification.ToEmailId = trainingSchedule.PrimaryEmail;

                        if (trainingSchedule.SecondaryEmailNotify == "Y" && !string.IsNullOrEmpty(trainingSchedule.SecondaryEmail))
                        {
                            emailNotification.ToEmailId = (emailNotification.ToEmailId + ";" + trainingSchedule.SecondaryEmail).TrimStart(';');
                        }
                    }
                    else
                    {
                        emailNotification.ToEmailId = "-";
                        emailNotification.IsSent = true;
                        emailNotification.Error = "To EmailId is not Specified.";
                        emailNotification.SendDateTime = DateTime.Now;
                    }

                    emailResponses.Add(emailNotification);
                }

                await _notificationData.BulkInsertAsync(emailResponses);
            }
            return true;
        }
        public async Task<bool> LogoutAsync(LogoutModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Users_Field.EMPLOYEE_ID, model.EmployeeId);
            _validateRequiredField(Users_Field.EMPLOYEE_NAME, model.EmployeeName);

            await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.LOGOUT, model.EmployeeName)));
            _userApplicationAccess.Remove(model.EmployeeId);
            return await Task.FromResult(true);
        }
        public async Task<UserSettingModel> GetUserSettingByKey(GetUserSettingRequest request)
        {
            return await _userData.GetUserSettingByKey(request);
        }
        private AddAuditLogModel GetAuditLog(string Message, string emplName = "")
        {
            return new AddAuditLogModel()
            {

                EmplName = string.IsNullOrEmpty(emplName) ? EmployeeName : emplName,
                AppId = Convert.ToInt32(ApplicationEnum.Eportal),
                ModuleId = Convert.ToInt32(ModuleEnum.UserManagement),
                Activity = Message
            };
        }

        public async Task<bool> TerminateUserAccount()
        {
            List<string> terminatedUsers = await _userData.GetTerminatedUsers();

            if (terminatedUsers.Any())
            {
                List<AdminUsersModel> userList = await _userData.GetAllAdminUsersByApplicationId(null);
                EmailTemplateModel emailTemplate = await _emailTemplateData.GetEmailTemplateByName(Email_Template.ROLEREVOKE_ON_USERTERMINATION);
                List<EmailNotification> emailResponses = new();
                string revokedRoleDetails = string.Empty;
                foreach (string terminatedUser in terminatedUsers)
                {
                    List<string> notifiedUser = new();
                    User employeeDetail = await _userData.GetByIdAsync(terminatedUser);
                    GetEmployeeRoleResponseModel employeeRoles = await _employeeRoleData.GetEmployeeRoleByEmployeeIdRoleId(employeeId: terminatedUser);

                    if (employeeRoles != null && employeeRoles.EmployeeRoles != null && employeeRoles.EmployeeRoles.Any())
                    {
                        revokedRoleDetails = string.Empty;
                        foreach (var role in employeeRoles.EmployeeRoles.OrderBy(x => x.APP_ID))
                        {
                            revokedRoleDetails += role.APP_NAME + " - " + role.ROLE_NAME + " " + Environment.NewLine;
                        }
                    }
                    foreach (AdminUsersModel user in userList)
                    {
                        if (notifiedUser.Contains(user.EmployeeId))
                        {
                            continue;
                        }
                        notifiedUser.Add(user.EmployeeId);
                        if (employeeRoles == null || employeeRoles.EmployeeRoles == null || !employeeRoles.EmployeeRoles.Any(x => x.APP_ID == user.AppId))
                        {
                            continue;
                        }
                        EmailNotification emailNotification = CreateTerminationEmail(emailTemplate, user, revokedRoleDetails, employeeDetail.FirstName + ' ' + employeeDetail.LastName);
                        emailResponses.Add(emailNotification);
                    }
                }
                //Bulk Insert in Notification Table
                if (emailResponses != null && emailResponses.Any())
                    await _notificationData.BulkInsertAsync(emailResponses);
            }
            return true;
        }
        public async Task<bool> RemovePkiCertificate()
        {
            string employeeId = _sessionTokenHandler?.SessionToken?.EmployeeId;
            if (string.IsNullOrEmpty(_appSettings.Authentication) && !string.IsNullOrEmpty(employeeId))
            {
                var user = await _userData.GetByIdAsync(employeeId);
                if (user == null)
                    throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);
                user.Thumbprint = null; ;
                user.ExpirationDate = null;
                user.IssuerName = null;
                await _userData.UpdatePKIAsync(user, employeeId);

                await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.REMOVE_PKI_REGISTER, user.FirstName, GetEnumDescription(ApplicationEnum.Eportal))));
                return true;
            }
            throw new UnauthorizedCustomException(CommonException.UNAUTHORIZED, CommonException.UNAUTHORIZED);
        }
        public async Task<bool> UpdatePkiCertificate(UpdatePKIRequestModel model)
        {
            bool isNewcertificate = false;
            string employeeId = _sessionTokenHandler?.SessionToken?.EmployeeId;
            if (string.IsNullOrEmpty(_appSettings.Authentication) && !string.IsNullOrEmpty(employeeId))
            {
                var user = await _userData.GetByIdAsync(employeeId);
                if (user == null)
                    throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);
                if (string.IsNullOrEmpty(user.Thumbprint))
                    isNewcertificate = true;
                else
                    isNewcertificate = false;

                user.Thumbprint = model.Thumbprint;
                user.ExpirationDate = model.ExpirationDate;
                user.IssuerName = model.IssuerName;
                if (user.Thumbprint != null)
                {
                    await _userData.CheckThumbprintAlreadyExits(user.Thumbprint, employeeId);
                }
                await _userData.UpdatePKIAsync(user, employeeId);
                if (isNewcertificate)
                {
                    await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.PKI_REGISTER, user.FirstName, GetEnumDescription(ApplicationEnum.Eportal))));
                }
                else
                {
                    await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.UPDATE_PKI_REGISTER, user.FirstName, GetEnumDescription(ApplicationEnum.Eportal))));
                }
                return true;
            }
            throw new UnauthorizedCustomException(CommonException.UNAUTHORIZED, CommonException.UNAUTHORIZED);
        }

        public async Task<bool> VerifyThumbprint(UserRegistrationRequestModel request)
        {
            if (string.IsNullOrEmpty(request.Thumbprint))
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            await _userData.CheckThumbprintAlreadyExits(request.Thumbprint, request.EmployeeId);
            return true;
        }

        #region Helper method 
        private EmailNotification CreateTerminationEmail(EmailTemplateModel emailTemplate, AdminUsersModel user, string revokedRoleDetails, string employeeName)
        {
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
            }

            emailNotification.Message = emailNotification.Message.Replace("{AdminName}", user.FirstName + ' ' + user.LastName);
            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName);
            emailNotification.Message = emailNotification.Message.Replace("{RevokedRoleDetail}", revokedRoleDetails.TrimEnd());
            emailNotification.Message = emailNotification.Message.Replace("{CompanyName}", _appSettings.Communications.CompanyName);
            emailNotification.Message = emailNotification.Message.Replace("{TerminationDate}", DateTime.Now.Date.Format());

            return emailNotification;
        }
        private async Task<bool> SendEmailToAdminsOnUserTermination(User user, List<GetEmployeeRole> roles)
        {
            List<EmailNotification> emailResponses = new();
            string revokedRoleDetails = "";
            List<int> applications = new();
            if (roles != null && roles.Any())
            {
                applications = roles.Select(x => x.APP_ID).Distinct().ToList();
                foreach (var role in roles.OrderBy(x => x.APP_ID))
                {
                    revokedRoleDetails += role.APP_NAME + " - " + role.ROLE_NAME + " " + Environment.NewLine;
                }
            }

            EmailTemplateModel emailTemplates = await _emailTemplateData.GetEmailTemplateByName(Email_Template.ROLEREVOKE_ON_USERTERMINATION);
            List<AdminUsersModel> userList = await _userData.GetAllAdminUsersByApplicationId(applications);
            if (userList != null && userList.Any())
            {
                List<string> notifiedUser = new();
                foreach (AdminUsersModel u in userList)
                {
                    if (notifiedUser.Contains(u.EmployeeId))
                    {
                        continue;
                    }
                    notifiedUser.Add(u.EmployeeId);
                    if (roles == null || !roles.Any(x => x.APP_ID == u.AppId))
                    {
                        continue;
                    }
                    EmailTemplateModel emailTemplate = new()
                    {
                        ApplicationType = emailTemplates.ApplicationType,
                        Id = emailTemplates.Id,
                        Message = emailTemplates.Message,
                        ReplaceTags = emailTemplates.ReplaceTags,
                        Subject = emailTemplates.Subject,
                        TemplateName = emailTemplates.TemplateName,
                    };

                    EmailNotification emailNotification = CreateTerminationEmail(emailTemplate, u, revokedRoleDetails, user.FirstName + ' ' + user.LastName);

                    emailResponses.Add(emailNotification);
                }
            }
            //Bulk Insert in Notification Table
            if (emailResponses.Any())
                await _notificationData.BulkInsertAsync(emailResponses);
            return true;
        }
        private async Task<bool> SendRoleUpdateEmailToUsers(string modifiedByuser, UpdateUserRequestModel model, User user)
        {
            List<EmailNotification> emailResponses = new();
            if (model != null && model.Roles != null && model.Roles.Any())
            {
                EmailNotification emailNotification = new()
                {
                    Id = 0,
                    CreatedDate = DateTime.Now,
                    IsSent = false
                };

                if (!string.IsNullOrEmpty(user.PrimaryEmail))
                {
                    emailNotification.ToEmailId = user.PrimaryEmail;
                    if (!string.IsNullOrEmpty(user.SecondaryEmail) && user.SecondaryEmailNotify == "Y")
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
                }

                EmailNotification revokeEmailNotification = new()
                {
                    Id = emailNotification.Id,
                    CreatedDate = emailNotification.CreatedDate,
                    IsSent = emailNotification.IsSent,
                    ToEmailId = emailNotification.ToEmailId,
                    Error = emailNotification.Error,
                    SendDateTime = emailNotification.SendDateTime
                };

                GetEmployeeRoleResponseModel data = await _employeeRoleData.GetEmployeeRoleByEmployeeIdRoleId(employeeId: user.EmployeeId);
                user.Roles = (data != null && data.EmployeeRoles.Any()) ? _mapper.Map<List<EmployeeRole>>(data.EmployeeRoles) : null;

                List<EmployeeRoleRequestModel> AddedRoles = model.Roles.Where(x => x.ACTION == (int)ActionEnum.Add).ToList();
                List<EmployeeRoleRequestModel> RevokedRoles = model.Roles.Where(x => x.ACTION == (int)ActionEnum.Delete || (x.EXPIRE_DT.HasValue && Convert.ToDateTime(x.EXPIRE_DT).Date == DateTime.Now.Date)).ToList();

                string appName = user.Roles.FirstOrDefault().APP_NAME;

                string companyName = _appSettings.Communications.CompanyName;
                string serviceDeskEmailId = _appSettingData.GetValue(AppSetting_Keys.SERVICE_DESK_EMAILID);

                if (AddedRoles.Any())
                {
                    string assigedRoleDetails = "";
                    EmailTemplateModel emailTemplate = await _emailTemplateData.GetEmailTemplateByName(Email_Template.ROLE_ASSIGN_NOTIFICATION);
                    foreach (var role in AddedRoles)
                    {
                        var userRole = user.Roles.Where(x => x.ROLE_ID == role.ROLE_ID).FirstOrDefault();
                        assigedRoleDetails += userRole.ROLE_NAME + " - " + role.ASSIGN_DT.Format() + Environment.NewLine;
                        _ = await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.USER_ROLE_ASSIGN, modifiedByuser, userRole.ROLE_NAME, userRole.APP_NAME, user.FirstName + ' ' + user.LastName)));
                    }
                    emailTemplate.Message = emailTemplate.Message.Replace("{EmployeeName}", user.FirstName + ' ' + user.LastName);
                    emailTemplate.Message = emailTemplate.Message.Replace("{CompanyName}", companyName);
                    emailTemplate.Message = emailTemplate.Message.Replace("{AssignedRoleDetail}", assigedRoleDetails.TrimEnd());
                    emailTemplate.Message = emailTemplate.Message.Replace("{AppName}", appName);
                    emailTemplate.Message = emailTemplate.Message.Replace("{ServiceDeskEmailId}", serviceDeskEmailId);

                    emailNotification.Message = emailTemplate.Message;
                    emailNotification.Subject = emailTemplate.Subject.Replace("{AppName}", appName);
                    emailNotification.EmailTemplateId = emailTemplate.Id;
                    emailResponses.Add(emailNotification);
                }
                if (RevokedRoles.Any())
                {
                    string revokedRoleDetails = "";
                    EmailTemplateModel emailTemplate = await _emailTemplateData.GetEmailTemplateByName(Email_Template.ROLE_REVOKE_NOTIFICATION);

                    foreach (var role in RevokedRoles)
                    {
                        var userRole = user.Roles.Where(x => x.ROLE_ID == role.ROLE_ID).FirstOrDefault();
                        revokedRoleDetails += userRole.ROLE_NAME + " " + DateTime.Now.Date.Format() + Environment.NewLine;
                        _ = await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.USER_ROLE_REVOKE, modifiedByuser, userRole.ROLE_NAME, userRole.APP_NAME, user.FirstName + ' ' + user.LastName)));
                    }
                    emailTemplate.Message = emailTemplate.Message.Replace("{EmployeeName}", user.FirstName + ' ' + user.LastName);
                    emailTemplate.Message = emailTemplate.Message.Replace("{CompanyName}", companyName);
                    emailTemplate.Message = emailTemplate.Message.Replace("{RevokedRoleDetail}", revokedRoleDetails.TrimEnd());

                    revokeEmailNotification.Message = emailTemplate.Message;
                    revokeEmailNotification.Subject = emailTemplate.Subject;
                    revokeEmailNotification.EmailTemplateId = emailTemplate.Id;
                    emailResponses.Add(revokeEmailNotification);
                }


                //Bulk Insert in Notification Table
                if (emailResponses.Any())
                    await _notificationData.BulkInsertAsync(emailResponses);
            }
            return true;
        }

        private void _validateRefreshTokenModel(RefreshTokenModel refreshTokenModel)
        {
            if (refreshTokenModel == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField("AccessToken", refreshTokenModel.AccessToken);
            _validateRequiredField("RefreshToken", refreshTokenModel.RefreshToken);
        }
        private void _validateRoleDates(List<EmployeeRoleRequestModel> roles)
        {
            foreach (EmployeeRoleRequestModel role in roles)
            {
                if (role.ASSIGN_DT.Date == DateTime.MinValue.Date)
                    throw new BadRequestCustomException(Users_Error.INVALID_ASSIGN_DATE, Users_Field.ASSIGN_DATE);

                if ((role.ACTION == (int)ActionEnum.Add && role.ASSIGN_DT.Date < DateTime.Now.Date) || (role.ACTION != (int)ActionEnum.Delete && role.EXPIRE_DT.HasValue && role.ASSIGN_DT.Date > Convert.ToDateTime(role.EXPIRE_DT).Date))
                    throw new BadRequestCustomException(Users_Error.INVALID_ASSIGN_DATE, Users_Field.ASSIGN_DATE);

                if (role.EXPIRE_DT.HasValue && Convert.ToDateTime(role.EXPIRE_DT).Date < DateTime.Now.Date)
                    throw new BadRequestCustomException(Users_Error.INVALID_EXPIRY_DATE, Users_Field.EXPIRY_DATE);
            }
        }
        #endregion

    }
}
