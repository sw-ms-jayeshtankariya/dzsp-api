using access.portal.Interface;

using AutoMapper;

using component.common.model;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.exception;
using component.helper;
using component.helper.Interface;
using component.repository;

using db.portal.Entity;

using model.portal;

using Oracle.ManagedDataAccess.Client;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

using static component.common.model.Struct.EPortal.Database.AppSetting;
using static component.helper.EnumHelper;
using static component.repository.OracleRepository;

using Users_Column = component.common.model.Struct.EPortal.Database.Users.Columns;
using Users_Error = component.common.model.Struct.EPortal.ApiRoute.UserApiRoute.Error;
using Users_Field = component.common.model.Struct.EPortal.Database.Users.Field;
using Users_Parameter = component.common.model.Struct.EPortal.Database.Users.Parameters;
using Users_SP = component.common.model.Struct.EPortal.Database.Users.StoredProcedures;

namespace access.portal.Data
{
    public class UserData : DatabaseHelper, IUserData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        private readonly ICryptographyHelper _cryptographyHelper;
        private readonly IAnnexData _annexData;
        private readonly IDepartmentData _departmentData;
        private readonly IPLCData _plcData;
        private readonly AppSettings _appSettings;
        private readonly IAppSettingData _appSettingData;
        private readonly IEmployeeRoleData _emproleData;

        public UserData(IOracleRepository oracleRepository, IMapper mapper, ICryptographyHelper cryptographyHelper, IAnnexData annexData, IDepartmentData departmentData, IPLCData plcData, AppSettings appSettings, IAppSettingData appSettingData, IEmployeeRoleData emproleData)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
            _mapper = mapper;
            _cryptographyHelper = cryptographyHelper;
            _annexData = annexData;
            _departmentData = departmentData;
            _plcData = plcData;
            _appSettings = appSettings;
            _appSettingData = appSettingData;
            _emproleData = emproleData;
        }

        public async Task<int> AddAsync(User user)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Users_Parameter.EMPLOYEE_ID, Value = user.EmployeeId },
                new OracleParameter(){ ParameterName = Users_Parameter.FIRST_NAME, Value = user.FirstName },
                new OracleParameter(){ ParameterName = Users_Parameter.LAST_NAME, Value = user.LastName },
                new OracleParameter(){ ParameterName = Users_Parameter.PASSWORD, Value = _cryptographyHelper.Encrypt(user.Password, null) },
                new OracleParameter(){ ParameterName = Users_Parameter.EMAIL, Value = user.PrimaryEmail },
                new OracleParameter(){ ParameterName = Users_Parameter.SECONDARY_EMAIL, Value = string.Empty },
                new OracleParameter(){ ParameterName = Users_Parameter.PHONE_NUMBER, Value = user.PhoneNumber },
                new OracleParameter(){ ParameterName = Users_Parameter.ANNEX_KEY, Value = user.AnnexKey },
                new OracleParameter(){ ParameterName = Users_Parameter.DEP_KEY, Value = user.DepartmentKey },
                new OracleParameter(){ ParameterName = Users_Parameter.JOB_POSITION, Value = user.JobPosition },
                new OracleParameter(){ ParameterName = Users_Parameter.SUPERVISOR_ID, Value = user.SupervisorId },
                new OracleParameter(){ ParameterName = Users_Parameter.SUPERVISOR_NAME, Value = user.SupervisorName },
                new OracleParameter(){ ParameterName = Users_Parameter.SUPERVISOR_EMAIL, Value = user.SupervisorEmail },
                new OracleParameter(){ ParameterName = Users_Parameter.HIRE_DATE, Value = user.HireDate },
                new OracleParameter(){ ParameterName = Users_Parameter.REGISTRATION_DATE, Value = DateTime.Now },
                new OracleParameter(){ ParameterName = Users_Parameter.TERMINATION_DATE, Value = DBNull.Value },
                new OracleParameter(){ ParameterName = Users_Parameter.DATE_OF_BIRTH, Value = user.DateOfBirth.HasValue ? user.DateOfBirth.Value : DBNull.Value },
                new OracleParameter(){ ParameterName = Users_Parameter.SECONDARY_EMAIL_NOTIFY, Value = "N" },
                new OracleParameter(){ ParameterName = Users_Parameter.FAILED_REGISTRATION_ATTEMPT, Value = 0 },
                new OracleParameter(){ ParameterName = Users_Parameter.FAILED_LOGIN_ATTEMPT, Value = 0 },
                new OracleParameter(){ ParameterName = Users_Parameter.LAST_LOGON, Value = DBNull.Value },
                new OracleParameter(){ ParameterName = Users_Parameter.FAILED_LOGIN_DT, Value = DBNull.Value },
                new OracleParameter(){ ParameterName = Users_Parameter.STATUS, Value = (int)AccountStatus.Active },
                new OracleParameter(){ ParameterName = Users_Parameter.LAST_PASSWORD_CHANGE_DATE, Value = DateTime.Now},
                new OracleParameter(){ ParameterName = Users_Parameter.PHONE_NUMBER_TYPE, Value = user.PhoneNumberType },
                new OracleParameter(){ ParameterName = Users_Parameter.THUMB_PRINT, Value = user.Thumbprint },
                new OracleParameter(){ ParameterName = Users_Parameter.EXPIRATION_DATE, Value = user.ExpirationDate },
                new OracleParameter(){ ParameterName = Users_Parameter.ISSUER_NAME, Value = user.IssuerName },
            };

            _ = await _oracleRepository.Insert(Users_SP.SP_CREATE_USER, CommandType.StoredProcedure, parameters.ToArray());

            var autoAssignEmployeeRoles = await _emproleData.GetAutoAssignEmployeeRole();
            if (autoAssignEmployeeRoles != null && autoAssignEmployeeRoles.EmployeeRoles.Count > 0)
            {
                var emprolelist = autoAssignEmployeeRoles.EmployeeRoles.ToList();
                if (emprolelist != null)
                {
                    List<EmployeeRole> employeeRoles = new List<EmployeeRole>();
                    foreach (var result in emprolelist)
                    {
                        employeeRoles.Add(
                             new EmployeeRole()
                             {
                                 EMPL_ID = user.EmployeeId,
                                 ROLE_ID = result.ROLE_ID,
                                 ASSIGN_DT = DateTime.Now,
                                 EXPIRE_DT = result.EXPIRE_DT,
                                 MODIFIEDBY = user.EmployeeId
                             }
                        );
                    }
                    await _emproleData.UpsertRoleModuleAsync(employeeRoles);
                }
            }
            return 1;
        }
        public async Task<int> UpdateAsync(User user, string userId, List<EmployeeRoleRequestModel> roles = null)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Users_Parameter.EMPLOYEE_ID, Value = user.EmployeeId },
                new OracleParameter(){ ParameterName = Users_Parameter.PHONE_NUMBER, Value = user.PhoneNumber },
                new OracleParameter(){ ParameterName = Users_Parameter.EMAIL, Value = user.PrimaryEmail },
                new OracleParameter(){ ParameterName = Users_Parameter.SECONDARY_EMAIL, Value = user.SecondaryEmail},
                new OracleParameter(){ ParameterName = Users_Parameter.STATUS, Value = user.Status },
                new OracleParameter(){ ParameterName = Users_Parameter.PHONE_NUMBER_TYPE, Value = user.PhoneNumberType },
            };
            await _oracleRepository.Update(Users_SP.SP_UPDATE_USER, CommandType.StoredProcedure, parameters.ToArray());

            if (roles != null && roles.Any())
            {
                List<EmployeeRole> employeeRoles = new();
                foreach (var role in roles)
                {
                    EmployeeRole empRole = new()
                    {
                        EMPL_ID = user.EmployeeId,
                        ROLE_ID = role.ROLE_ID,
                        ASSIGN_DT = (role.ACTION == (int)ActionEnum.Delete && role.EXPIRE_DT.HasValue && role.ASSIGN_DT.Date > Convert.ToDateTime(role.EXPIRE_DT).Date) ? DateTime.Now : role.ASSIGN_DT,
                        //role.ASSIGN_DT,
                        EXPIRE_DT = ((role.ACTION == (int)ActionEnum.Delete && role.EXPIRE_DT.HasValue && Convert.ToDateTime(role.EXPIRE_DT).Date != DateTime.Now.Date) || role.ACTION == (int)ActionEnum.Delete && !role.EXPIRE_DT.HasValue) ? DateTime.Now : role.EXPIRE_DT,
                        MODIFIED = DateTime.Now,
                        MODIFIEDBY = userId,
                        DEP_KEYS = role.DEP_KEYS
                    };
                    employeeRoles.Add(empRole);
                }
                await _emproleData.UpsertRoleModuleAsync(employeeRoles);
            }

            return 1;
        }
        public async Task<int> UpdateProfileAsync(User user)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Users_Parameter.EMPLOYEE_ID, Value = user.EmployeeId },
                new OracleParameter(){ ParameterName = Users_Parameter.PHONE_NUMBER, Value = user.PhoneNumber },
                new OracleParameter(){ ParameterName = Users_Parameter.EMAIL, Value = user.PrimaryEmail },
                new OracleParameter(){ ParameterName = Users_Parameter.SECONDARY_EMAIL, Value = user.SecondaryEmail},
                new OracleParameter(){ ParameterName = Users_Parameter.STATUS, Value = user.Status },
                new OracleParameter(){ ParameterName = Users_Parameter.SECONDARY_EMAIL_NOTIFY, Value = user.SecondaryEmailNotify },
                new OracleParameter(){ ParameterName = Users_Parameter.PHONE_NUMBER_TYPE, Value = user.PhoneNumberType },
            };
            await _oracleRepository.Update(Users_SP.SP_UPDATE_PROFILE, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }
        public async Task<int> UpdateRegestrationAsync(User user)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Users_Parameter.EMPLOYEE_ID, Value = user.EmployeeId },
                new OracleParameter(){ ParameterName = Users_Parameter.PASSWORD, Value =_cryptographyHelper.Encrypt(user.Password, null) },
                new OracleParameter(){ ParameterName = Users_Parameter.EMAIL, Value = user.PrimaryEmail },
                new OracleParameter(){ ParameterName = Users_Parameter.LAST_NAME, Value = user.LastName},
                new OracleParameter(){ ParameterName = Users_Parameter.STATUS, Value = (int)AccountStatus.Active },
                new OracleParameter(){ ParameterName = Users_Parameter.PHONE_NUMBER, Value = user.PhoneNumber },
                new OracleParameter(){ ParameterName = Users_Parameter.PHONE_NUMBER_TYPE, Value = user.PhoneNumberType },
                new OracleParameter(){ ParameterName = Users_Parameter.THUMB_PRINT, Value = user.Thumbprint },
                new OracleParameter(){ ParameterName = Users_Parameter.EXPIRATION_DATE, Value = user.ExpirationDate },
                new OracleParameter(){ ParameterName = Users_Parameter.ISSUER_NAME, Value = user.IssuerName },
            };
            await _oracleRepository.Update(Users_SP.SP_UPDATE_REGESTRATION_USER, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }
        public async Task<GetUserFilterResponseModel> GetFilterAsync()
        {
            var response = new GetUserFilterResponseModel();
            var parameters = new OracleParameter[1] { new OracleParameter(Users_Parameter.EMP_FILTER_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) };
            var dtusers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_GET_EMPLOYEE_FILTER, CommandType.StoredProcedure, parameters));
            if (dtusers != null && dtusers.Rows.Count > 0)
            {
                var lstUsers = GetFilterListFromDataTable(dtusers);

                if (lstUsers != null && lstUsers.Any())
                {
                    response.FirstNames = lstUsers.Where(x => x.Type == "FirstName").DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                    response.LastNames = lstUsers.Where(x => x.Type == "LastName").DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                    response.PrimaryEmails = lstUsers.Where(x => x.Type == "PrimaryEmail").DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                    response.JobPositions = lstUsers.Where(x => x.Type == "JobPosition").DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                    response.SupervisorNames = lstUsers.Where(x => !string.IsNullOrEmpty(x.Value.Trim()) && x.Type == "SupervisorName").DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                    response.Annexes = lstUsers.Where(x => x.Type == "Annex").DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                    response.Departments = lstUsers.Where(x => x.Type == "Department").DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();

                    response.Status = new List<FilterValueModel>
                    {
                        new FilterValueModel() { Id = ((int)AccountStatus.Active).ToString(), Value = AccountStatus.Active.ToString()},
                        new FilterValueModel() { Id = ((int)AccountStatus.InActive).ToString(), Value = AccountStatus.InActive.ToString()},
                        new FilterValueModel() { Id = ((int)AccountStatus.Terminated).ToString(), Value = AccountStatus.Terminated.ToString()},
                        new FilterValueModel() { Id = ((int)AccountStatus.Locked).ToString(), Value = AccountStatus.Locked.ToString()}
                    };
                }
            }
            return response;
        }
        public async Task<GetUserResponseModel> GetAllAsync(GetUserRequestModel model)
        {
            List<User> lstUsers = new List<User>();
            var count = 0;
            var refparameters = new OracleParameter[1];
            refparameters[0] = (new OracleParameter(Users_Parameter.EMP_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Users_Parameter.EMP_REF_CURSOR, OracleDbType = OracleDbType.RefCursor,Direction= ParameterDirection.Output },
                new OracleParameter(){ ParameterName = Users_Parameter.SEARCH_KEY, Value = model.SearchKey },
                new OracleParameter(){ ParameterName = Users_Parameter.SORT_COLUMN, Value = model.SortColumn },
                new OracleParameter(){ ParameterName = Users_Parameter.SORT_DIRECTION, Value = model.SortDirection },
                new OracleParameter(){ ParameterName = Users_Parameter.PAGE_INDEX, Value = model.PageIndex},
                new OracleParameter(){ ParameterName = Users_Parameter.PAGE_SIZE, Value = model.PageSize},
                new OracleParameter(){ ParameterName = Users_Parameter.TOTAL_RECORD, OracleDbType = OracleDbType.Int32, Direction= ParameterDirection.Output },
            };
            if (model.Filters == null)
                model.Filters = new GetUserFilterRequestModel();

            parameters.Add(new OracleParameter() { ParameterName = Users_Parameter.FIRST_NAME, Value = GetCommaSeparatedValues(model.Filters.FirstNames) });
            parameters.Add(new OracleParameter() { ParameterName = Users_Parameter.LAST_NAME, Value = GetCommaSeparatedValues(model.Filters.LastNames) });
            parameters.Add(new OracleParameter() { ParameterName = Users_Parameter.EMAIL, Value = GetCommaSeparatedValues(model.Filters.PrimaryEmails) });
            parameters.Add(new OracleParameter() { ParameterName = Users_Parameter.ANNEX_KEY, Value = GetCommaSeparatedValues(model.Filters.Annexes) });
            parameters.Add(new OracleParameter() { ParameterName = Users_Parameter.DEP_KEY, Value = GetCommaSeparatedValues(model.Filters.Departments) });
            parameters.Add(new OracleParameter() { ParameterName = Users_Parameter.JOB_POSITION, Value = GetCommaSeparatedValues(model.Filters.JobPositions) });
            parameters.Add(new OracleParameter() { ParameterName = Users_Parameter.SUPERVISOR_NAME, Value = GetCommaSeparatedValues(model.Filters.SupervisorNames) });
            parameters.Add(new OracleParameter() { ParameterName = Users_Parameter.STATUS, Value = GetCommaSeparatedValues(model.Filters.Status) });
            parameters.Add(new OracleParameter() { ParameterName = Users_Parameter.START_DATE, Value = model.Filters?.StartDate != null ? model.Filters?.StartDate.Value.Date : null });
            parameters.Add(new OracleParameter() { ParameterName = Users_Parameter.END_DATE, Value = model.Filters?.EndDate != null ? model.Filters?.EndDate.Value.Date : null });
            DataTable dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_GET_ALL_USER, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtUsers != null && dtUsers.Rows.Count > 0)
            {
                count = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters[6].Value).Value);
                lstUsers = GetListFromDataTable(dtUsers);
            }
            return new GetUserResponseModel()
            {
                Data = _mapper.Map<List<ViewUserModel>>(lstUsers),
                TotalRecords = count
            };
        }
        public async Task<User> GetByLogin(LoginModel model)
        {
            var refparameters = new OracleParameter[2];
            refparameters[0] = (new OracleParameter() { ParameterName = Users_Parameter.EMPLOYEE_ID, Value = model.EmployeeId });
            refparameters[1] = (new OracleParameter(Users_Parameter.EMP_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            DataTable dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_GET_USER_BY_ID, CommandType.StoredProcedure, refparameters));

            string errorCode = string.Empty;
            if (dtUsers != null && dtUsers.Rows.Count == 1)
            {
                User user = GetUserFromDataRow(dtUsers.Rows[0]);
                if (user != null)
                {
                    if (user.Status == ((int)AccountStatus.Active).ToString())
                    {
                        int maxLoginAttempt = int.Parse(_appSettingData.GetValue(AppSettingKeys.MAX_LOGIN_ATTEMPT));

                        if (user.Password == _cryptographyHelper.Encrypt(model.Password, null))
                        {
                            user.FailedLoginAttempt = 0;
                            user.FailedLoginDate = null;
                            user.LastLogon = DateTime.Now;
                        }
                        else
                        {
                            user.FailedLoginAttempt++;
                            user.FailedLoginDate = DateTime.Now;

                            if (user.FailedLoginAttempt >= maxLoginAttempt)
                            {
                                user.Status = ((int)AccountStatus.Locked).ToString();
                            }
                        }
                        var result = await UpdateLoginActivity(user);
                        if (result != null)
                        {
                            if (result.FailedLoginAttempt >= maxLoginAttempt)
                                throw new BadRequestCustomException(errorCode = Users_Error.MAX_LOGIN_ATTEMPT, maxLoginAttempt.ToString());

                            else if (result.FailedLoginAttempt > 0)
                                throw new BadRequestCustomException(errorCode = Users_Error.INVALID_CREDENTIAL, Users_Field.EMPLOYEE_ID);

                        }
                        return result;
                    }
                    else if (user.Status == ((int)AccountStatus.Locked).ToString())
                    {
                        throw new BadRequestCustomException(errorCode = Users_Error.ACCOUNT_LOCKED, Users_Field.EMPLOYEE_ID); ;
                    }
                    else if (user.Status == ((int)AccountStatus.InActive).ToString())
                    {
                        throw new BadRequestCustomException(errorCode = Users_Error.ACCOUNT_INACTIVE, Users_Field.EMPLOYEE_ID); ;
                    }
                    else if (user.Status == ((int)AccountStatus.Terminated).ToString())
                    {
                        return null;
                    }
                }
            }
            return null;
        }
        public async Task<User> UpdateLoginActivity(User user)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(Users_Parameter.EMP_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter(){ ParameterName = Users_Parameter.EMPLOYEE_ID, Value = user.EmployeeId },
                new OracleParameter(){ ParameterName = Users_Parameter.FAILED_LOGIN_ATTEMPT, Value = user.FailedLoginAttempt },
                new OracleParameter(){ ParameterName = Users_Parameter.LAST_LOGON, Value = user.LastLogon },
                new OracleParameter(){ ParameterName = Users_Parameter.FAILED_LOGIN_DT, Value = user.FailedLoginDate},
                new OracleParameter(){ ParameterName = Users_Parameter.STATUS, Value = user.Status },
             };

            DataTable dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_UPDATE_LOGIN_ACTIVITY, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtUsers != null && dtUsers.Rows.Count == 1)
            {
                User usr = GetUserFromDataRow(dtUsers.Rows[0]);
                if (usr != null)
                    return usr;
            }
            return null;
        }

        public async Task<int> CheckThumbprintAlreadyExits(string thumbprint, string employeeid)
        {
            var result = 0;
            if (!string.IsNullOrEmpty(thumbprint))
            {
                var user = await GetByThumbprint(thumbprint);
                if (!(user == null || (string.IsNullOrEmpty(employeeid) || user.EmployeeId == employeeid)))
                    throw new BadRequestCustomException(Users_Error.CAN_NOT_USE_DUPLICATE_PKI_CERTIFICATE, Users_Error.CAN_NOT_USE_DUPLICATE_PKI_CERTIFICATE);
            }
            return result;
        }
        public async Task<User> GetByThumbprint(string thumbprint)
        {
            User user = null;
            var parameters = new List<OracleParameter>() {
                new OracleParameter() { ParameterName = Users_Parameter.THUMB_PRINT, Value = thumbprint },
                new OracleParameter(Users_Parameter.EMP_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };
            DataTable dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_GET_USER_BY_THUMB_PRINT, CommandType.StoredProcedure, parameters.ToArray()));

            if (dtUsers != null && dtUsers.Rows.Count == 1)
            {
                user = GetUserFromDataRow(dtUsers.Rows[0]);
            }
            return user;
        }
        public async Task<User> GetByIdAsync(string employeeId)
        {
            var refparameters = new OracleParameter[2];
            refparameters[0] = (new OracleParameter() { ParameterName = Users_Parameter.EMPLOYEE_ID, Value = employeeId });
            refparameters[1] = (new OracleParameter(Users_Parameter.EMP_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            DataTable dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_GET_USER_BY_ID, CommandType.StoredProcedure, refparameters));
            if (dtUsers != null && dtUsers.Rows.Count == 1)
            {
                User user = GetUserFromDataRow(dtUsers.Rows[0]);
                if (user != null)
                    return user;
            }
            return null;
        }
        public async Task<UserRegistrationResponseModel> VerifyRegistration(UserRegistrationRequestModel model)
        {
            var response = new UserRegistrationResponseModel();

            var refparameters = new OracleParameter[2];

            refparameters[0] = (new OracleParameter(Users_Parameter.EROLL_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            refparameters[1] = (new OracleParameter() { ParameterName = Users_Parameter.EMPLOYEE_ID, Value = model.EmployeeId });
            DataTable dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_GET_USER_FOR_ENROLLMENT, CommandType.StoredProcedure, refparameters));
            if (dtUsers != null && dtUsers.Rows.Count > 0)
            {
                var user = await GetByIdAsync(model.EmployeeId);
                if (user != null && user.Status != ((int)AccountStatus.InActive).ToString())
                {
                    throw new BadRequestCustomException(CommonException.ALREADY_EXIST, model.EmployeeId);
                }
                var drUser = dtUsers.Rows[0];
                var lastName = Convert.ToString(drUser[Users_Column.USR_LAST_NAME]).Trim();
                DateTime? birthDate = drUser[Users_Column.USR_BIRTH_DATE] != DBNull.Value ? Convert.ToDateTime(drUser[Users_Column.USR_BIRTH_DATE]) : null;
                var annexKey = Convert.ToString(drUser[Users_Column.ANNEX_KEY]).Trim();
                bool paramatersMatch = false;
                if (annexKey.ToLower() == model.Annex.ToLower() && lastName.ToLower() == model.LastName.ToLower() && birthDate.HasValue && birthDate.Value.Year == Convert.ToInt32(model.YearOfBirth))
                {
                    paramatersMatch = true;
                }
                if (user != null)
                {
                    if (paramatersMatch)
                    {
                        ViewUserModel viewUserModel = _mapper.Map<ViewUserModel>(user);
                        AccountStatus accountStatus = GetAccountStatus(viewUserModel.Status);
                        response.Success = accountStatus == AccountStatus.InActive;
                        response.User = viewUserModel;
                        response.Status = (int)accountStatus;
                    }
                }
                else if (paramatersMatch && dtUsers.Rows.Count > 0)
                {
                    ViewUserModel viewUserModel = _mapper.Map<ViewUserModel>(GetUserRegisterFromDataRow(dtUsers.Rows[0]));
                    response.User = viewUserModel;
                    response.Success = true;
                }
                else
                {
                    var preRegistrationUser = await UpsertPreRegestrationAsync(model.EmployeeId, DateTime.Now);
                    if (preRegistrationUser != null)
                    {
                        int maxRegistrationFailedAttempt = int.Parse(_appSettingData.GetValue(AppSettingKeys.MAX_REGISTRATION_FAILED_ATTEMPT));

                        if (preRegistrationUser.FailedRegistrationAttempt >= maxRegistrationFailedAttempt)
                            throw new BadRequestCustomException(Users_Error.MAX_ATTEMPT, preRegistrationUser.FailedRegistrationAttempt.ToString());
                    }
                }
            }
            return response;
        }
        public async Task<int> EnableLockedUserAccount(int unlocktime, int status, int resetDay)
        {
            try
            {
                var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Users_Parameter.UNLOCK_TIME, Value = unlocktime },
                new OracleParameter(){ ParameterName = Users_Parameter.STATUS, Value = status },
                new OracleParameter(){ ParameterName = Users_Parameter.RESETDAY, Value = resetDay },
            };
                return await _oracleRepository.Update(Users_SP.SP_UNLOCK_ACCOUNT, CommandType.StoredProcedure, parameters.ToArray());
            }
            catch (Exception e)
            {
                return -1;
            }
        }
        public async Task<List<ViewUserModel>> DisableUserAccountNotification(int activedays, int inactivedays, int status)
        {
            try
            {
                var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = Users_Parameter.ACTIVE_DAYS, Value = activedays },
                new OracleParameter() { ParameterName = Users_Parameter.INACTIVE_DAYS, Value = inactivedays },
                new OracleParameter() { ParameterName = Users_Parameter.STATUS, Value = status },
                new OracleParameter() { ParameterName = Users_Parameter.REMAINING_REF_CURSOR, OracleDbType = OracleDbType.RefCursor , Direction = ParameterDirection.Output }
            };

                var dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_GET_REMAINING_DAYS_TO_DISABLE_ACCOUNT, CommandType.StoredProcedure, parameters.ToArray()));
                List<User> lstUsers = new();

                if (dtUsers != null && dtUsers.Rows.Count > 0)
                {
                    lstUsers = GetListFromDataTable(dtUsers);
                }

                return _mapper.Map<List<ViewUserModel>>(lstUsers);
            }
            catch (Exception e)
            {
                throw;
            }
        }
        public async Task<List<TrainingScheduleNotification>> GetTrainingScheduleUpdateNotification(DateTime startDate, DateTime endDate)
        {
            var parameters = new List<OracleParameter> {
                    new OracleParameter() { ParameterName = Users_Parameter.START_DATE, Value = startDate },
                    new OracleParameter() { ParameterName = Users_Parameter.END_DATE, Value = endDate},
                    new OracleParameter() { ParameterName = Users_Parameter.CRS_SCHEDULE_REF_CURSOR, OracleDbType = OracleDbType.RefCursor , Direction = ParameterDirection.Output }
                };

            var dtTrainingScheduleNotification = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_GET_TRAINING_SCHEDULE_NOTIFICATION, CommandType.StoredProcedure, parameters.ToArray()));
            var lstTrainingScheduleNotification = new List<TrainingScheduleNotification>();

            if (dtTrainingScheduleNotification != null && dtTrainingScheduleNotification.Rows.Count > 0)
            {
                lstTrainingScheduleNotification = (from DataRow drTrainingScheduleNotification in dtTrainingScheduleNotification.Rows.Cast<DataRow>()
                                                   select new TrainingScheduleNotification()
                                                   {
                                                       EmployeeId = Convert.ToString(drTrainingScheduleNotification["EmployeeId"]).Trim(),
                                                       ContactName = Convert.ToString(drTrainingScheduleNotification["ContactName"]).Trim(),
                                                       PrimaryEmail = Convert.ToString(drTrainingScheduleNotification["PrimaryEmail"]).Trim(),
                                                       SecondaryEmail = Convert.ToString(drTrainingScheduleNotification["SecondaryEmail"]).Trim(),
                                                       CourseName = Convert.ToString(drTrainingScheduleNotification["CourseName"]).Trim(),
                                                       SecondaryEmailNotify = Convert.ToString(drTrainingScheduleNotification["SecondaryEmailNotify"]).Trim(),
                                                   }).ToList();
            }

            return lstTrainingScheduleNotification;
        }
        public async Task<PreRegistration> GetPreRegistrationByIdAsync(string employeeId)
        {
            var refparameters = new OracleParameter[2];
            refparameters[0] = (new OracleParameter() { ParameterName = Users_Parameter.EMPLOYEE_ID, Value = employeeId });
            refparameters[1] = (new OracleParameter(Users_Parameter.PREREG_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            DataTable dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_GET_PREREGESTRATION_BY_ID, CommandType.StoredProcedure, refparameters));
            if (dtUsers != null && dtUsers.Rows.Count == 1)
            {
                PreRegistration user = GePreRegiterUserFromDataRow(dtUsers.Rows[0]);
                if (user != null)
                    return user;
            }
            return null;
        }
        public async Task<PreRegistration> UpsertPreRegestrationAsync(string employeeId, DateTime failedattemptdt)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Users_Parameter.EMPLOYEE_ID, Value = employeeId },
                new OracleParameter(){ ParameterName = Users_Parameter.FAILED_REGISTRATION_ATTEMPT_DATE, Value =failedattemptdt },
                new OracleParameter(Users_Parameter.PREREG_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output )
             };
            DataTable dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_UPSERT_PREREGESTRATION_USER, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtUsers != null && dtUsers.Rows.Count == 1)
            {
                PreRegistration preRegistration = GePreRegiterUserFromDataRow(dtUsers.Rows[0]);
                if (preRegistration != null)
                    return preRegistration;
            }
            return null;
        }
        public async Task<int> DeletePreRegestrationAsync(string employeeId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Users_Parameter.EMPLOYEE_ID, Value =employeeId },
            };
            await _oracleRepository.Update(Users_SP.SP_DELETE_PREREGESTRATION_BY_ID, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }
        public async Task<List<ApplicationModel>> GetUserRoleApplicationModels(string employeeId)
        {
            List<ApplicationModel> applicationModels = new();
            List<RoleModuleMapping> rolePermissions = new();

            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Users_Parameter.EMPLOYEE_ID, Value = employeeId },
                new OracleParameter(Users_Parameter.ROLE_PERMISSION_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
            };
            DataTable dtRoles = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_GET_EMPLOYEE_PERMISSIONS, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtRoles != null && dtRoles.Rows.Count > 0)
            {
                rolePermissions = GetListRoleModuleFromDataTable(dtRoles);

                if (rolePermissions.Any())
                {
                    applicationModels = rolePermissions.GroupBy(g => g.AppId).OrderBy(g => g.Key).Select(g => new ApplicationModel()
                    {
                        AppId = g.Key,
                        AppName = g.FirstOrDefault().AppName,
                        Modules = g.Where(m => m.IsAdd == 1 || m.IsEdit == 1 || m.IsView == 1 || m.IsDelete == 1).GroupBy(m => m.ModuleId).Select(m => new RoleModuleMappingModel()
                        {
                            ModuleId = m.Key,
                            ModuleName = m.FirstOrDefault().ModuleName,
                            IsAdd = m.Any(i => i.IsAdd == 1) ? 1 : 0,
                            IsEdit = m.Any(i => i.IsEdit == 1) ? 1 : 0,
                            IsView = m.Any(i => i.IsView == 1) ? 1 : 0,
                            IsDelete = m.Any(i => i.IsDelete == 1) ? 1 : 0,
                            IsDepartmentBase = m.Any(i => i.IsDepartmentBase == 1) ? 1 : 0
                        }).ToList(),
                        Departments = g.All(d => string.IsNullOrEmpty(d.Departments)) ? null : string.Join(",", g.Where(d => !string.IsNullOrEmpty(d.Departments)).Select(u => u.Departments).Distinct().ToList()).Split(",").Distinct().ToList(),
                        IsAdmin = (g.Key == (int)ApplicationEnum.Eportal && g.Any(r => r.RoleId == (int)EPortalRolesEnum.Admin)) || (g.Key == (int)ApplicationEnum.MyTraining && g.Any(r => r.RoleId == (int)MyTrainingRolesEnum.Admin))
                    }).ToList();

                    if (!applicationModels.Exists(app => app.AppId == (int)ApplicationEnum.Eportal))
                    {
                        applicationModels.Add(new ApplicationModel()
                        {
                            AppId = (int)ApplicationEnum.Eportal,
                            Departments = null,
                            Modules = new List<RoleModuleMappingModel>(),
                            IsAdmin = false,
                            AppName = string.Empty
                        });
                    }
                    if (!applicationModels.Exists(app => app.AppId == (int)ApplicationEnum.MyTraining) && rolePermissions.Any(data => data.AppId == (int)ApplicationEnum.MyTraining))
                    {
                        applicationModels.Add(new ApplicationModel()
                        {
                            AppId = (int)ApplicationEnum.MyTraining,
                            Departments = null,
                            Modules = new List<RoleModuleMappingModel>(),
                            IsAdmin = false,
                            AppName = string.Empty
                        });
                    }
                }
            }
            return applicationModels;
        }
        public async Task<List<ViewUserModel>> GetEmployeesByRoleId(int roleId)
        {
            try
            {
                var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = Users_Parameter.ROLE_ID, Value = roleId },
                new OracleParameter() { ParameterName = Users_Parameter.EMP_REF_CURSOR, OracleDbType = OracleDbType.RefCursor , Direction = ParameterDirection.Output }
            };

                var dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_GET_EMPLOYEES_BY_ROLE_ID, CommandType.StoredProcedure, parameters.ToArray()));
                List<User> lstUsers = new();

                if (dtUsers != null && dtUsers.Rows.Count > 0)
                {
                    lstUsers = GetListFromDataTable(dtUsers);
                }

                return _mapper.Map<List<ViewUserModel>>(lstUsers);
            }
            catch (Exception e)
            {
                throw;
            }
        }
        public async Task<int> UpdateEmployeePassword(User user)
        {
            int maxPasswordHistoryMaintain = int.Parse(_appSettingData.GetValue(AppSettingKeys.MAX_PASSWORD_HISTORY));

            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Users_Parameter.EMPLOYEE_ID, Value = user.EmployeeId },
                new OracleParameter(){ ParameterName = Users_Parameter.PASSWORD, Value = _cryptographyHelper.Encrypt(user.Password, null) },
                new OracleParameter(){ ParameterName = Users_Parameter.MAX_PASSWORD_HISTORY, Value = maxPasswordHistoryMaintain },
                new OracleParameter(){ ParameterName = Users_Parameter.OUT_RESULT, OracleDbType = OracleDbType.Int32, Direction = ParameterDirection.Output },
            };

            await _oracleRepository.Update(Users_SP.SP_UPDATE_PASSWORD_USER, CommandType.StoredProcedure, parameters.ToArray());

            int outResult = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters.Find(param => param.ParameterName == Users_Parameter.OUT_RESULT).Value).Value);
            if (outResult > 0)
                throw new BadRequestCustomException(Users_Error.CAN_NOT_USE_LAST_24_PASSWORD, Users_Error.CAN_NOT_USE_LAST_24_PASSWORD);

            return outResult;
        }

        public async Task<UserSettingModel> GetUserSettingByKey(GetUserSettingRequest request)
        {
            try
            {
                var parameters = new List<OracleParameter> {
                    new OracleParameter() { ParameterName = Users_Parameter.TABLE_KEY, Value = request.KeyName },
                    new OracleParameter() { ParameterName = Users_Parameter.USR_SETTING_REF_CURSOR, OracleDbType = OracleDbType.RefCursor , Direction = ParameterDirection.Output }
                };

                var dtUsersSettings = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.GET_USER_SETTING_BY_TABLE_KEY, CommandType.StoredProcedure, parameters.ToArray()));
                List<UserSettingModel> userSettings = new List<UserSettingModel>();

                if (dtUsersSettings != null && dtUsersSettings.Rows.Count > 0)
                {
                    userSettings = GetUserSettingListFromDataTable(dtUsersSettings);
                    return userSettings.FirstOrDefault();
                }

                return new UserSettingModel();
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<List<AdminUsersModel>> GetAllAdminUsersByApplicationId(List<int> applicationIds)
        {
            try
            {
                IntArrayType appIds = new()
                {
                    Values = applicationIds == null ? Array.Empty<int>() : applicationIds.ToArray()
                };

                var parameters = new List<OracleParameter>
                {
                new OracleParameter(Users_Parameter.ADMIN_USERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
                 new OracleParameter(){
                    ParameterName = Users_Parameter.APP_IDs,
                    UdtTypeName = "SYS.ODCINUMBERLIST",
                    OracleDbType = OracleDbType.Array,
                    Value =  appIds
                    },
                };
                List<AdminUsersModel> lstUsers = new();
                var dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.GET_ADMIN_USERS_BY_APPIDS, CommandType.StoredProcedure, parameters.ToArray()));
                if (dtUsers != null && dtUsers.Rows.Count > 0)
                {
                    foreach (DataRow drUser in dtUsers.Rows)
                    {
                        AdminUsersModel user = new()
                        {
                            EmployeeId = Convert.ToString(drUser[Users_Column.EMPLOYEE_ID]).Trim(),
                            FirstName = Convert.ToString(drUser[Users_Column.FIRST_NAME]).Trim(),
                            LastName = Convert.ToString(drUser[Users_Column.LAST_NAME]).Trim(),
                            PrimaryEmail = Convert.ToString(drUser[Users_Column.PRIMARY_EMAIL]).Trim(),
                            SecondaryEmail = Convert.ToString(drUser[Users_Column.SECONDARY_EMAIL]).Trim(),
                            SecondaryEmailNotify = Convert.ToString(drUser[Users_Column.SECONDARY_EMAIL]).Trim(),
                            AppId = Convert.ToInt32(drUser[Users_Column.APPID]),
                            AppName = Convert.ToString(drUser[Users_Column.APP_NAME]).Trim(),
                            RoleId = Convert.ToInt32(drUser[Users_Column.ROLE_ID]),
                            RoleName = Convert.ToString(drUser[Users_Column.ROLE_NAME]).Trim(),
                        };
                        lstUsers.Add(user);
                    }
                }
                return lstUsers;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<List<string>> GetTerminatedUsers()
        {
            List<string> employees = new();
            var parameters = new List<OracleParameter>
            {
                new OracleParameter()
                {
                    Direction = ParameterDirection.Output,
                    ParameterName = Users_Parameter.EMP_REF_CURSOR,
                    UdtTypeName = "SYS.ODCIVARCHAR2LIST",
                    OracleDbType = OracleDbType.Array,
                },
            };
            _ = await _oracleRepository.Update(Users_SP.TERMINATE_EMPLOYEES, CommandType.StoredProcedure, parameters.ToArray());

            if (parameters != null && parameters.Any())
            {
                StringArrayType stringArray = (StringArrayType)parameters[0].Value;
                foreach (var oracleString in stringArray.Values)
                {
                    if (!string.IsNullOrEmpty(oracleString))
                    {
                        employees.Add(oracleString.ToString());
                    }
                }
            }
            return employees;
        }

        public async Task<int> UpdatePKIAsync(User user, string userId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Users_Parameter.EMPLOYEE_ID, Value = user.EmployeeId },
                new OracleParameter(){ ParameterName = Users_Parameter.THUMB_PRINT, Value = user.Thumbprint },
                new OracleParameter(){ ParameterName = Users_Parameter.EXPIRATION_DATE, Value = user.ExpirationDate },
                new OracleParameter(){ ParameterName = Users_Parameter.ISSUER_NAME, Value = user.IssuerName },
            };
            await _oracleRepository.Update(Users_SP.SP_UPDATE_PKI_DETAIL, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }

        #region Helpers
        private List<User> GetListFromDataTable(DataTable dtUsers)
        {
            if (dtUsers == null || dtUsers.Rows.Count == 0)
                return null;

            return (from DataRow drUser in dtUsers.Rows.Cast<DataRow>() select GetUserFromDataRow(drUser)).ToList();
        }
        private User GetUserFromDataRow(DataRow drUser)
        {
            if (drUser == null)
                return null;

            return new User()
            {
                EmployeeId = Convert.ToString(drUser[Users_Column.EMPLOYEE_ID]).Trim(),
                Password = Convert.ToString(drUser[Users_Column.PASSWORD]),
                FirstName = Convert.ToString(drUser[Users_Column.FIRST_NAME]).Trim(),
                LastName = Convert.ToString(drUser[Users_Column.LAST_NAME]).Trim(),
                PrimaryEmail = Convert.ToString(drUser[Users_Column.PRIMARY_EMAIL]).Trim(),
                SecondaryEmail = Convert.ToString(drUser[Users_Column.SECONDARY_EMAIL]).Trim(),
                PhoneNumber = Convert.ToString(drUser[Users_Column.PHONE_NUMBER]).Trim(),
                PhoneNumberType = Convert.ToString(drUser[Users_Column.PHONE_NUMBER_TYPE]).Trim(),
                Annex = Convert.ToString(drUser[Users_Column.ANNEX]),
                AnnexDesc = Convert.ToString(drUser[Users_Column.ANNEX_DESC]).Trim(),
                Department = Convert.ToString(drUser[Users_Column.DEPARTMENT]).Trim(),
                JobPosition = Convert.ToString(drUser[Users_Column.JOB_POSITION]).Trim(),
                SupervisorName = Convert.ToString(drUser[Users_Column.SUPERVISOR_NAME]).Trim(),
                SupervisorEmail = Convert.ToString(drUser[Users_Column.SUPERVISOR_EMAIL]).Trim(),
                Status = Convert.ToString(drUser[Users_Column.STATUS]),
                HireDate = drUser[Users_Column.HIRE_DATE] != DBNull.Value ? Convert.ToDateTime(drUser[Users_Column.HIRE_DATE]) : null,
                RegistrationDate = drUser[Users_Column.REGISTRATION_DATE] != DBNull.Value ? Convert.ToDateTime(drUser[Users_Column.REGISTRATION_DATE]) : null,
                TerminationDate = drUser[Users_Column.TERMINATION_DATE] != DBNull.Value ? Convert.ToDateTime(drUser[Users_Column.TERMINATION_DATE]) : null,
                DateOfBirth = drUser[Users_Column.DATE_OF_BIRTH] != DBNull.Value ? Convert.ToDateTime(drUser[Users_Column.DATE_OF_BIRTH]) : null,
                AnnexKey = Convert.ToString(drUser[Users_Column.ANNEX_KEY]),
                DepartmentKey = Convert.ToString(drUser[Users_Column.DEP_KEY]),
                SecondaryEmailNotify = Convert.ToString(drUser[Users_Column.SECONDARY_EMAIL_NOTIFY]),
                FailedRegistrationAttempt = Convert.ToInt32(drUser[Users_Column.FAILED_LOGIN_ATTEMPT]),
                FailedLoginAttempt = Convert.ToInt32(drUser[Users_Column.FAILED_LOGIN_ATTEMPT]),
                LastLogon = drUser[Users_Column.LAST_LOGON] != DBNull.Value ? Convert.ToDateTime(drUser[Users_Column.LAST_LOGON]) : null,
                FailedLoginDate = drUser[Users_Column.FAILED_LOGIN_DT] != DBNull.Value ? Convert.ToDateTime(drUser[Users_Column.FAILED_LOGIN_DT]) : null,
                LastPasswordChangeDate = drUser[Users_Column.LASTPSWD_CHANGE_DT] != DBNull.Value ? Convert.ToDateTime(drUser[Users_Column.LASTPSWD_CHANGE_DT]) : null,
                Thumbprint = Convert.ToString(drUser[Users_Column.THUMB_PRINT]),
                ExpirationDate = drUser[Users_Column.EXPIRATION_DATE] != DBNull.Value ? Convert.ToDateTime(drUser[Users_Column.EXPIRATION_DATE]) : null,
                IssuerName = Convert.ToString(drUser[Users_Column.ISSUER_NAME]),
            };
        }
        private User GetUserRegisterFromDataRow(DataRow drUser)
        {
            if (drUser == null)
                return null;

            return new User()
            {
                EmployeeId = Convert.ToString(drUser[Users_Column.USR_KEY]),
                FirstName = Convert.ToString(drUser[Users_Column.USR_FIRST_NAME]),
                LastName = Convert.ToString(drUser[Users_Column.USR_LAST_NAME]),
                PrimaryEmail = Convert.ToString(drUser[Users_Column.USR_EMAIL]),
                SecondaryEmail = string.Empty,
                PhoneNumber = Convert.ToString(drUser[Users_Column.USR_PRIMARY_PHONE]),
                Annex = Convert.ToString(drUser[Users_Column.USR_ANNEX]),
                AnnexDesc = Convert.ToString(drUser[Users_Column.USR_ANNEX_DESC]),
                Department = Convert.ToString(drUser[Users_Column.USR_DEPARTMENT]),
                JobPosition = Convert.ToString(drUser[Users_Column.USR_JOB_POSITION]),
                SupervisorId = Convert.ToString(drUser[Users_Column.USR_SUPERVISOR_ID]),
                SupervisorName = Convert.ToString(drUser[Users_Column.USR_SUPERVISOR_NAME]),
                SupervisorEmail = Convert.ToString(drUser[Users_Column.USR_SUPERVISOR_EMAIL]),
                HireDate = drUser[Users_Column.USR_HIRE_DATE] != DBNull.Value ? Convert.ToDateTime(drUser[Users_Column.USR_HIRE_DATE]) : null,
                DateOfBirth = drUser[Users_Column.USR_BIRTH_DATE] != DBNull.Value ? Convert.ToDateTime(drUser[Users_Column.USR_BIRTH_DATE]) : null,
                AnnexKey = Convert.ToString(drUser[Users_Column.ANNEX_KEY]),
                DepartmentKey = Convert.ToString(drUser[Users_Column.DEP_KEY]),
                Status = Convert.ToString(drUser[Users_Column.USR_STATUS])
            };
        }

        private PreRegistration GePreRegiterUserFromDataRow(DataRow drUser)
        {
            if (drUser == null)
                return null;

            return new PreRegistration()
            {
                EmployeeId = Convert.ToString(drUser[Users_Column.EMPLOYEE_ID]).Trim(),
                FailedRegistrationAttempt = Convert.ToInt32(drUser[Users_Column.FAILED_REGISTRATION_ATTEMPT]),
                FailedRegistrationAttemptDate = drUser[Users_Column.FAILED_REGISTRATION_ATTEMPT_DT] != DBNull.Value ? Convert.ToDateTime(drUser[Users_Column.FAILED_REGISTRATION_ATTEMPT_DT]) : null,

            };
        }
        private List<RoleModuleMapping> GetListRoleModuleFromDataTable(DataTable dtRoleModules)
        {
            if (dtRoleModules == null || dtRoleModules.Rows.Count == 0)
                return null;

            return (from DataRow drRoleModule in dtRoleModules.Rows.Cast<DataRow>() select GetRoleModuleFromDataRow(drRoleModule)).ToList();
        }
        private RoleModuleMapping GetRoleModuleFromDataRow(DataRow drRoleModule)
        {
            if (drRoleModule == null)
                return null;

            return new RoleModuleMapping()
            {
                RoleId = drRoleModule[Users_Column.ROLE_ID] != DBNull.Value ? Convert.ToInt32(drRoleModule[Users_Column.ROLE_ID]) : 0,
                RoleName = Convert.ToString(drRoleModule[Users_Column.ROLE_NAME]),
                AppId = Convert.ToInt32(drRoleModule[Users_Column.APPID]),
                AppName = Convert.ToString(drRoleModule[Users_Column.APP_NAME]),
                ModuleId = Convert.ToInt32(drRoleModule[Users_Column.MODULE_ID]),
                ModuleName = Convert.ToString(drRoleModule[Users_Column.MODULE_NAME]),
                IsAdd = Convert.ToInt32(drRoleModule[Users_Column.IS_ADD]),
                IsDelete = Convert.ToInt32(drRoleModule[Users_Column.IS_DELETE]),
                IsEdit = Convert.ToInt32(drRoleModule[Users_Column.IS_EDIT]),
                IsView = Convert.ToInt32(drRoleModule[Users_Column.IS_VIEW]),
                IsDefault = Convert.ToInt32(drRoleModule[Users_Column.IS_DEFAULT]),
                IsDepartmentBase = Convert.ToInt32(drRoleModule[Users_Column.IS_DEPARTMENT_BASE]),
                Departments = Convert.ToString(drRoleModule[Users_Column.DEP_KEYS]),
            };
        }

        private List<UserSettingModel> GetUserSettingListFromDataTable(DataTable dtUsers)
        {
            if (dtUsers == null || dtUsers.Rows.Count == 0)
                return null;

            return (from DataRow drUser in dtUsers.Rows.Cast<DataRow>() select GetUserSettingListFromDataRow(drUser)).ToList();
        }
        private UserSettingModel GetUserSettingListFromDataRow(DataRow drUser)
        {
            if (drUser == null)
                return null;

            return new UserSettingModel()
            {
                USER_ID = Convert.ToString(drUser[Users_Column.USER_ID]).Trim(),
                TABLE_KEY = Convert.ToString(drUser[Users_Column.TABLE_KEY]),
                SETTINGS = Convert.ToString(drUser[Users_Column.SETTINGS]).Trim()
            };
        }

        #endregion
    }
}
