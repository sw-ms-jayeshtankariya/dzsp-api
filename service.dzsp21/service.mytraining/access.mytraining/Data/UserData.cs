using access.mytraining.Interface;
using AutoMapper;
using component.common.model;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.helper;
using component.repository;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static component.helper.EnumHelper;
using Users_Column = component.common.model.Struct.EPortal.Database.Users.Columns;
using Users_Field = component.common.model.Struct.EPortal.Database.Users.Field;
using Users_Parameter = component.common.model.Struct.EPortal.Database.Users.Parameters;
using Users_SP = component.common.model.Struct.EPortal.Database.Users.StoredProcedures;

namespace access.mytraining.Data
{
    public class UserData : DatabaseHelper, IUserData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        public UserData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
            _mapper = mapper;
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

        public async Task<GetUserResponseModel> GetAllAsync(GetUserRequestModel model)
        {
            List<User> lstUsers = new List<User>();
            var count = 0;
            var refparameters = new OracleParameter[1];
            refparameters[0] = (new OracleParameter(Users_Parameter.EMP_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            DataTable dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Users_SP.SP_GET_USERS, CommandType.StoredProcedure, refparameters));
            if (dtUsers != null && dtUsers.Rows.Count > 0)
            {
                lstUsers = GetListFromDataTable(dtUsers);
                var result = GetFilteredResult(lstUsers.AsQueryable(), model);
                if (result != null)
                {
                    count = result.Count();
                    result = GetSortedResult(result, model.SortColumn, model.SortDirection);
                    result = GetPaginationResult<User>(result, model.PageIndex, model.PageSize);
                    lstUsers = result.ToList();
                }
            }
            return new GetUserResponseModel()
            {
                Data = _mapper.Map<List<ViewUserModel>>(lstUsers),
                TotalRecords = count
            };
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
                //Thumbprint = Convert.ToString(drUser[Users_Column.THUMBPRINT])
            };
        }
        private IQueryable<User> GetFilteredResult(IQueryable<User> result, GetUserRequestModel model)
        {
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.SearchKey))
                {
                    var searchKey = model.SearchKey.ToLower();
                    result = result.Where(column => (column.EmployeeId != null && column.EmployeeId.ToLower().Contains(searchKey))
                        || (column.FirstName != null && column.FirstName.ToLower().Contains(searchKey))
                        || (column.LastName != null && column.LastName.ToLower().Contains(searchKey))
                        || (column.PrimaryEmail != null && column.PrimaryEmail.ToLower().Contains(searchKey)));
                }
                if (model.Filters != null)
                {

                    if (model.Filters.FirstNames?.Length > 0)
                    {
                        result = result.Where(column => column.FirstName != null && model.Filters.FirstNames.Any(value => column.FirstName.ToLower().Contains(value.ToLower())));
                    }
                    if (model.Filters.LastNames?.Length > 0)
                    {
                        result = result.Where(column => column.LastName != null && model.Filters.LastNames.Any(value => column.LastName.ToLower().Contains(value.ToLower())));
                    }
                    if (model.Filters.PrimaryEmails?.Length > 0)
                    {
                        result = result.Where(column => column.PrimaryEmail != null && model.Filters.PrimaryEmails.Any(value => column.PrimaryEmail.ToLower().Contains(value.ToLower())));
                    }
                    if (model.Filters.Annexes?.Length > 0)
                    {
                        result = result.Where(column => column.AnnexKey != null && model.Filters.Annexes.Any(value => value.ToLower() == column.AnnexKey.ToLower()));
                    }
                    if (model.Filters.Departments?.Length > 0)
                    {
                        result = result.Where(column => column.DepartmentKey != null && model.Filters.Departments.Any(value => value.ToLower() == column.DepartmentKey.ToLower()));
                    }
                    if (model.Filters.JobPositions?.Length > 0)
                    {
                        result = result.Where(column => column.JobPosition != null && model.Filters.JobPositions.Any(value => column.JobPosition.ToLower().Contains(value.ToLower())));
                    }
                    if (model.Filters.SupervisorNames?.Length > 0)
                    {
                        result = result.Where(column => column.SupervisorName != null && model.Filters.SupervisorNames.Any(value => column.SupervisorName.ToLower().Contains(value.ToLower())));
                    }
                    if (model.Filters.Status?.Length > 0)
                    {
                        result = result.Where(column => column.Status != null && model.Filters.Status.Any(value => value.ToLower() == column.Status.ToLower()));
                    }
                    if (model.Filters.StartDate != null)
                    {
                        result = result.Where(column => column.RegistrationDate != null && Convert.ToDateTime(column.RegistrationDate).Date >= model.Filters.StartDate.Value.Date);
                    }
                    if (model.Filters.EndDate != null)
                    {
                        result = result.Where(column => column.RegistrationDate != null && Convert.ToDateTime(column.RegistrationDate).Date <= model.Filters.EndDate.Value.Date);
                    }
                }
            }
            return result;
        }
        private IQueryable<User> GetSortedResult(IQueryable<User> result, string sortColumn, string sortDirection)
        {
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                if (!(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                    sortDirection = DatabaseOrderBy.ASC;
                sortColumn = sortColumn.ToLower();
                sortDirection = sortDirection.ToLower();
                var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

                if (sortColumn == Users_Field.FIRST_NAME.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.FirstName) : result.OrderByDescending(column => column.FirstName));

                else if (sortColumn == Users_Field.LAST_NAME.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.LastName) : result.OrderByDescending(column => column.LastName));

                else if (sortColumn == Users_Field.ANNEX.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Annex) : result.OrderByDescending(column => column.Annex));

                else if (sortColumn == Users_Field.DEPARTMENT.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Department) : result.OrderByDescending(column => column.Department));

                else if (sortColumn == Users_Field.JOB_POSITION.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.JobPosition) : result.OrderByDescending(column => column.JobPosition));
                else
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.EmployeeId) : result.OrderByDescending(column => column.EmployeeId));



            }
            return result;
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
        #endregion
    }
}
