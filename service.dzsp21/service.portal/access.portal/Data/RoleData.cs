using access.portal.Interface;

using AutoMapper;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.helper;
using component.repository;

using db.portal.Entity;

using model.portal;

using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

using static component.repository.OracleRepository;

using RoleModule_Column = component.common.model.Struct.EPortal.Database.Roles.RoleModuleDBColumns;
using Roles_Column = component.common.model.Struct.EPortal.Database.Roles.DBColumns;
using Roles_Field = component.common.model.Struct.EPortal.Database.Roles.Field;
using Roles_Parameter = component.common.model.Struct.EPortal.Database.Roles.Parameters;
using Roles_SP = component.common.model.Struct.EPortal.Database.Roles.StoredProcedures;

namespace access.portal.Data
{
    public class RoleData : DatabaseHelper, IRoleData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        public RoleData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
            _mapper = mapper;
        }
        #region Roles
        /// <summary>
        /// Add Role
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        public async Task<int> AddAsync(Role role)
        {
            List<OracleParameter> parameters = GetParametersFromModel(role: role, inlclueRoleId: false, includeCreatedBy: true, includeModifiedBy: true);
            parameters.Add(new OracleParameter() { ParameterName = Roles_Parameter.ROLE_ID, OracleDbType = OracleDbType.Int32, Direction = ParameterDirection.Output });
            var result = _oracleRepository.InsertWithTransaction<int>(Roles_SP.SP_CREATE_ROLE, CommandType.StoredProcedure, parameters.ToArray());
            return result;
        }
        /// <summary>
        /// Update Role
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        public async Task<int> UpdateAsync(Role role)
        {
            await _oracleRepository.Update(Roles_SP.SP_UPDATE_ROLE, CommandType.StoredProcedure, GetParametersFromModel(role: role, inlclueRoleId: true, includeCreatedBy: false, includeModifiedBy: true, includeIsDeleted: true).ToArray());
            return 1;
        }
        /// <summary>
        /// Get All Roles
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<GetRoleResponseModel> GetAllAsync(GetRoleRequestModel model)
        {
            List<Role> lstRoles = new();
            var count = 0;

            DataTable dtRoles = await Task.FromResult(_oracleRepository.GetDataTable(Roles_SP.GET_ROLES, CommandType.StoredProcedure, SetParameterForGetRoles(applicationIds: model.Filters.AppIds).ToArray()));
            if (dtRoles != null && dtRoles.Rows.Count > 0)
            {
                lstRoles = GetListFromDataTable(dtRoles);
                count = lstRoles.Count;
                if (model != null)
                {
                    var result = GetFilteredResult(lstRoles.AsQueryable(), model.SearchKey, model.Filters.Status.ToList());
                    if (result != null)
                    {
                        count = result.Count();
                        result = GetSortedResult(result, model.SortColumn, model.SortDirection);
                        result = GetPaginationResult(result, model.PageIndex, model.PageSize);
                        lstRoles = result.ToList();
                    }
                }
            }

            return new GetRoleResponseModel()
            {
                Data = _mapper.Map<List<ViewRoleModel>>(lstRoles),
                TotalRecords = count
            };
        }
        /// <summary>
        /// Get Role by Id
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<Role> GetByIdAsync(int roleId)
        {
            Role role = null;
            var dtRoles = await Task.FromResult(_oracleRepository.GetDataTable(Roles_SP.GET_ROLES, CommandType.StoredProcedure, SetParameterForGetRoles(roleId: roleId).ToArray()));
            if (dtRoles != null && dtRoles.Rows.Count == 1)
            {
                role = GetRoleFromDataRow(dtRoles.Rows[0]);
            }
            return role;
        }
        /// <summary>
        /// Get Role with Name and AppId
        /// </summary>
        /// <param name="roleName"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<Role> GetByNameAsync(string roleName, int appId)
        {
            var dtRoles = await Task.FromResult(_oracleRepository.GetDataTable(Roles_SP.GET_ROLES, CommandType.StoredProcedure, SetParameterForGetRoles(roleName: roleName, applicationIds: new int[] { appId }).ToArray()));
            if (dtRoles != null && dtRoles.Rows.Count == 1)
            {
                Role role = GetRoleFromDataRow(dtRoles.Rows[0]);
                if (role != null)
                    return role;
            }
            return null;
        }
        #endregion

        #region Role Module Mapping
        /// <summary>
        /// Get Role Module by Role Id
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<List<ViewRoleModuleModel>> GetRoleModuleAsync(int appId, int? roleId = null)
        {
            List<RoleModuleMapping> roleModule = new();
            var parameters = new List<OracleParameter>
                {
                 new OracleParameter() { ParameterName = Roles_Parameter.ROLE_ID, Value = roleId == null ? DBNull.Value : roleId },
                 new OracleParameter() { ParameterName = Roles_Parameter.APP_ID, Value = appId },
                 new OracleParameter(Roles_Parameter.ROLE_MODULE_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
                };

            var dtRoleModules = await Task.FromResult(_oracleRepository.GetDataTable(Roles_SP.GET_ROLE_MODULE_MAPPING, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtRoleModules != null && dtRoleModules.Rows.Count > 0)
            {
                roleModule = GetListRoleModuleFromDataTable(dtRoleModules);
                if (roleModule.Count > 0)
                    roleModule = roleModule.OrderBy(data => data.ModuleName).ToList();
            }
            return _mapper.Map<List<ViewRoleModuleModel>>(roleModule);
        }
        /// <summary>
        /// Add or Update Role Modules for Role Id
        /// </summary>
        /// <param name="roleModules"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<int> UpsertRoleModuleAsync(List<UpsertModuleRoleRequestModel> roleModules, int roleId, string userId)
        {
            var roleMdules = new List<RoleMdule_Record_Obj>();
            foreach (UpsertModuleRoleRequestModel modules in roleModules)
            {
                RoleMdule_Record_Obj roleMdule = new()
                {
                    roleid = roleId,
                    moduleid = modules.ModuleId,
                    isadd = modules.IsAdd,
                    isedit = modules.IsEdit,
                    isview = modules.IsView,
                    isdelete = modules.IsDelete,
                    createdby = userId,
                    modifiedby = userId
                };
                roleMdules.Add(roleMdule);
            }
            var obj = new RoleModule_Table_Type
            {
                Values = roleMdules.ToArray()
            };

            var parameters = new List<OracleParameter>
            {
                new OracleParameter() {
                        ParameterName = Roles_Parameter.ROLE_MODULE_DATA
                        ,OracleDbType = OracleDbType.Array
                        ,UdtTypeName =  Roles_Parameter.ROLE_MODULE_TABLE_TYPE
                        ,Value = obj
                        ,Direction = ParameterDirection.Input
                        }
                };
            return await _oracleRepository.BulkUpdate(Roles_SP.UPSERT_ROLE_MODULE_MAPPING, CommandType.StoredProcedure, parameters.ToArray());
        }
        #endregion

        #region Application
        public async Task<GetApplicationResponseModel> GetAllApplication()
        {
            List<Applications> lstApplications = new List<Applications>();
            var count = 0;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(Roles_Parameter.APPLICATION_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) ,
            };
            DataTable dtApplications = await Task.FromResult(_oracleRepository.GetDataTable(Roles_SP.GET_APPLICATIONS, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtApplications != null && dtApplications.Rows.Count > 0)
            {
                lstApplications = GetApplicationListFromDataTable(dtApplications);
                count = lstApplications.Count;
            }

            return new GetApplicationResponseModel()
            {
                Data = _mapper.Map<List<GetApplicationModel>>(lstApplications),
            };
        }
        #endregion

        #region Helpers
        private List<OracleParameter> GetParametersFromModel(Role role, bool inlclueRoleId = false, bool includeCreatedBy = false, bool includeModifiedBy = false, bool includeIsDeleted = false)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Roles_Parameter.ROLE_NAME, Value = role.RoleName },
                new OracleParameter(){ ParameterName = Roles_Parameter.APP_ID, Value = role.AppId},
                new OracleParameter(){ ParameterName = Roles_Parameter.ROLE_DESCRIPTION, Value = role.RoleDescription },
                new OracleParameter(){ ParameterName = Roles_Parameter.STATUS, Value = role.Status },
            };

            if (includeIsDeleted)
                parameters.Add(new OracleParameter() { ParameterName = Roles_Parameter.IS_DELETED, Value = role.IsDeleted });

            if (includeCreatedBy)
                parameters.Add(new OracleParameter() { ParameterName = Roles_Parameter.CREATED_BY, Value = role.CreatedBy });

            if (includeModifiedBy)
                parameters.Add(new OracleParameter() { ParameterName = Roles_Parameter.MODIFIED_BY, Value = role.ModifiedBy });

            if (inlclueRoleId)
            {
                parameters.Add(new OracleParameter() { ParameterName = Roles_Parameter.ROLE_ID, Value = role.RoleId });
                parameters.Add(new OracleParameter() { ParameterName = Roles_Parameter.MODIFIED_DATE, Value = DateTime.Now });
            }

            return parameters;
        }
        private List<OracleParameter> SetParameterForGetRoles(int? roleId = null, string roleName = null, int[] applicationIds = null)
        {
            IntArrayType appIds = new()
            {
                Values = applicationIds == null ? Array.Empty<int>() : applicationIds.ToArray()
            };

            var parameters = new List<OracleParameter>
            {
                new OracleParameter(Roles_Parameter.ROLES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter() { ParameterName = Roles_Parameter.ROLE_NAME, Value = roleName == null ? DBNull.Value : roleName},
                new OracleParameter() { ParameterName = Roles_Parameter.ROLE_ID, Value = roleId == null ? DBNull.Value : roleId },
                 new OracleParameter(){
                    ParameterName = Roles_Parameter.APP_IDs,
                    UdtTypeName = "SYS.ODCINUMBERLIST",
                    OracleDbType = OracleDbType.Array,
                    Value =  appIds
                },
            };

            return parameters;
        }
        private List<Role> GetListFromDataTable(DataTable dtRoles)
        {
            if (dtRoles == null || dtRoles.Rows.Count == 0)
                return null;

            return (from DataRow drRole in dtRoles.Rows.Cast<DataRow>() select GetRoleFromDataRow(drRole)).ToList();
        }
        private Role GetRoleFromDataRow(DataRow drRole)
        {
            if (drRole == null)
                return null;

            return new Role()
            {
                RoleId = Convert.ToInt32(drRole[Roles_Column.ROLE_ID]),
                RoleName = Convert.ToString(drRole[Roles_Column.ROLE_NAME]),
                RoleDescription = Convert.ToString(drRole[Roles_Column.ROLE_DESCRIPTION]),
                AppId = Convert.ToInt32(drRole[Roles_Column.APPID]),
                CreatedBy = Convert.ToString(drRole[Roles_Column.CREATED_BY]),
                CreatedDate = Convert.ToDateTime(drRole[Roles_Column.CREATED_DATE]),
                Status = Convert.ToInt32(drRole[Roles_Column.STATUS]),
                IsDeleted = Convert.ToString(drRole[Roles_Column.IS_DELETED]),
                ModifiedBy = Convert.ToString(drRole[Roles_Column.MODIFIED_BY]),
                ModifiedDate = Convert.ToDateTime(drRole[Roles_Column.MODIFIED_DATE]),
                IsDefault = Convert.ToInt32(drRole[Roles_Column.IS_DEFAULT]),
                IsDepartmentBase = Convert.ToInt32(drRole[Roles_Column.IS_DEPARTMENT_BASE]) != 0,
                IsAdmin = Convert.ToInt32(drRole[Roles_Column.IS_ADMIN]),
                IsAutoAssign = Convert.ToInt32(drRole[Roles_Column.IS_AUTO_ASSIGN])
            };
        }
        private IQueryable<Role> GetFilteredResult(IQueryable<Role> result, string searchkey, List<int> status)
        {
            if (!string.IsNullOrEmpty(searchkey))
            {
                result = result.Where(column => column.RoleName.ToLower().Contains(searchkey.ToLower()));
            }
            if (status.Any())
            {
                result = result.Where(x => status.Contains(x.Status));
            }
            return result;
        }
        private IQueryable<Role> GetSortedResult(IQueryable<Role> result, string sortColumn, string sortDirection)
        {
            if (string.IsNullOrEmpty(sortDirection) || !(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                sortDirection = DatabaseOrderBy.ASC;

            sortColumn = sortColumn.ToLower();
            sortDirection = sortDirection.ToLower();
            var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

            if (sortColumn == Roles_Field.ROLENAME.ToLower())
                result = sortDirection == databaseOrderByASC ? result.OrderBy(column => column.RoleName) : result.OrderByDescending(column => column.RoleName);
            else
                result = sortDirection == databaseOrderByASC ? result.OrderBy(column => column.RoleName) : result.OrderByDescending(column => column.RoleName);

            return result;
        }
        private List<Applications> GetApplicationListFromDataTable(DataTable dtRoles)
        {
            if (dtRoles == null || dtRoles.Rows.Count == 0)
                return null;

            return (from DataRow drRole in dtRoles.Rows.Cast<DataRow>() select GetApplicationFromDataRow(drRole)).ToList();
        }
        private Applications GetApplicationFromDataRow(DataRow drRole)
        {
            if (drRole == null)
                return null;

            return new Applications()
            {
                AppId = Convert.ToInt32(drRole[Roles_Column.APPID]),
                AppName = Convert.ToString(drRole[Roles_Column.APP_NAME]),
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
                Id = Convert.ToInt32(drRoleModule[RoleModule_Column.ID]),
                RoleId = drRoleModule[RoleModule_Column.ROLE_ID] != DBNull.Value ? Convert.ToInt32(drRoleModule[RoleModule_Column.ROLE_ID]) : 0,
                RoleName = Convert.ToString(drRoleModule[Roles_Column.ROLE_NAME]),
                AppId = Convert.ToInt32(drRoleModule[RoleModule_Column.APPID]),
                AppName = Convert.ToString(drRoleModule[Roles_Column.APP_NAME]),
                ModuleId = Convert.ToInt32(drRoleModule[RoleModule_Column.MODULE_ID]),
                ModuleName = Convert.ToString(drRoleModule[RoleModule_Column.MODULE_NAME]),
                IsAdd = Convert.ToInt32(drRoleModule[RoleModule_Column.IS_ADD]),
                AddDisabled = Convert.ToInt32(drRoleModule[RoleModule_Column.ADD_DISABLED]) == 1,
                IsDelete = Convert.ToInt32(drRoleModule[RoleModule_Column.IS_DELETE]),
                DeleteDisabled = Convert.ToInt32(drRoleModule[RoleModule_Column.DELETE_DISABLED]) == 1,
                IsEdit = Convert.ToInt32(drRoleModule[RoleModule_Column.IS_EDIT]),
                EditDisabled = Convert.ToInt32(drRoleModule[RoleModule_Column.EDIT_DISABLED]) == 1,
                IsView = Convert.ToInt32(drRoleModule[RoleModule_Column.IS_VIEW]),
                ViewDisabled = Convert.ToInt32(drRoleModule[RoleModule_Column.VIEW_DISABLED]) == 1,
                CreatedBy = drRoleModule[Roles_Column.CREATED_BY] != DBNull.Value ? Convert.ToString(drRoleModule[Roles_Column.CREATED_BY]) : string.Empty,
                CreatedDate = drRoleModule[Roles_Column.CREATED_DATE] != DBNull.Value ? Convert.ToDateTime(drRoleModule[Roles_Column.CREATED_DATE]) : null,
                ModifiedBy = drRoleModule[Roles_Column.MODIFIED_BY] != DBNull.Value ? Convert.ToString(drRoleModule[Roles_Column.MODIFIED_BY]) : string.Empty,
                ModifiedDate = drRoleModule[Roles_Column.MODIFIED_DATE] != DBNull.Value ? Convert.ToDateTime(drRoleModule[Roles_Column.MODIFIED_DATE]) : null,
                IsEditable = Convert.ToInt32(drRoleModule[RoleModule_Column.IS_EDITABLE]) != 0,
            };
        }

        #endregion

        #region CustomUDT

        [OracleCustomTypeMapping(Roles_Parameter.ROLE_MODULE_TABLE_TYPE)]
        private class RoleModule_Table_Type : CustomCollectionTypeBase<RoleModule_Table_Type, RoleMdule_Record_Obj>
        {
        }

        [OracleCustomTypeMapping(Roles_Parameter.ROLE_MODULE_RECORD)]
        private class RoleMdule_Record_Obj : CustomTypeBase<RoleMdule_Record_Obj>
        {
            //Note: variable name will be same as used in Oracle Object Type name and OracleMapping attrName will be same as variable name but in Capital
            [OracleObjectMapping("ID")]
            public int id;
            [OracleObjectMapping("ROLEID")]
            public int roleid;
            [OracleObjectMapping("MODULEID")]
            public int moduleid;
            [OracleObjectMapping("ISVIEW")]
            public int isview;
            [OracleObjectMapping("ISADD")]
            public int isadd;
            [OracleObjectMapping("ISEDIT")]
            public int isedit;
            [OracleObjectMapping("ISDELETE")]
            public int isdelete;
            [OracleObjectMapping("CREATEDBY")]
            public string createdby;
            [OracleObjectMapping("CREATEDDATE")]
            public DateTime createddate;
            [OracleObjectMapping("MODIFIEDBY")]
            public string modifiedby;
            [OracleObjectMapping("MODIFIEDDATE")]
            public DateTime modifieddate;

            public override void FromCustomObject(OracleConnection connection, object pointerUdt)
            {
                OracleUdt.SetValue(connection, pointerUdt, "ID", id);
                OracleUdt.SetValue(connection, pointerUdt, "ROLEID", roleid);
                OracleUdt.SetValue(connection, pointerUdt, "MODULEID", moduleid);
                OracleUdt.SetValue(connection, pointerUdt, "ISVIEW", isview);
                OracleUdt.SetValue(connection, pointerUdt, "ISADD", isadd);
                OracleUdt.SetValue(connection, pointerUdt, "ISEDIT", isedit);
                OracleUdt.SetValue(connection, pointerUdt, "ISDELETE", isdelete);
                OracleUdt.SetValue(connection, pointerUdt, "CREATEDBY", createdby);
                OracleUdt.SetValue(connection, pointerUdt, "CREATEDDATE", createddate);
                OracleUdt.SetValue(connection, pointerUdt, "MODIFIEDBY", modifiedby);
                OracleUdt.SetValue(connection, pointerUdt, "MODIFIEDDATE", modifieddate);
            }
            public override void ToCustomObject(OracleConnection connection, object pointerUdt)
            {
                id = (int)OracleUdt.GetValue(connection, pointerUdt, "ID");
                roleid = (int)OracleUdt.GetValue(connection, pointerUdt, "ROLEID");
                moduleid = (int)OracleUdt.GetValue(connection, pointerUdt, "MODULEID");
                isview = (int)OracleUdt.GetValue(connection, pointerUdt, "ISVIEW");
                isadd = (int)OracleUdt.GetValue(connection, pointerUdt, "ISADD");
                isedit = (int)OracleUdt.GetValue(connection, pointerUdt, "ISEDIT");
                isdelete = (int)OracleUdt.GetValue(connection, pointerUdt, "ISDELETE");
                createdby = (string)OracleUdt.GetValue(connection, pointerUdt, "CREATEDBY");
                createddate = (DateTime)OracleUdt.GetValue(connection, pointerUdt, "CREATEDDATE");
                modifiedby = (string)OracleUdt.GetValue(connection, pointerUdt, "MODIFIEDBY");
                modifieddate = (DateTime)OracleUdt.GetValue(connection, pointerUdt, "MODIFIEDDATE");
            }
        }
        #endregion

    }
}
