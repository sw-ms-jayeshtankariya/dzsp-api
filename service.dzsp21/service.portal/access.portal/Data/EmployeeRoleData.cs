using access.portal.Interface;

using AutoMapper;
using component.common.model;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.helper;
using component.repository;

using db.portal.Entity;

using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

using static component.repository.OracleRepository;

using EmployeeRoles_Column = component.common.model.Struct.EPortal.Database.EmployeeRoles.DBColumns;
using EmployeeRoles_Parameter = component.common.model.Struct.EPortal.Database.EmployeeRoles.Parameters;
using EmployeeRoles_SP = component.common.model.Struct.EPortal.Database.EmployeeRoles.StoredProcedures;

namespace access.portal.Data
{
    public class EmployeeRoleData : DatabaseHelper, IEmployeeRoleData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        public EmployeeRoleData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
            _mapper = mapper;
        }

        public async Task<GetEmployeeRoleResponseModel> GetAutoAssignEmployeeRole()
        {
            List<EmployeeRole> lstEmpRole = new List<EmployeeRole>();
            var response = new GetEmployeeRoleResponseModel();
            var count = 0;

            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = EmployeeRoles_Parameter.EMPROLE_REF_CURSOR, OracleDbType=OracleDbType.RefCursor,Direction=ParameterDirection.Output },
            };
            DataTable dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(EmployeeRoles_SP.GET_EMPLOYEE_ROLE, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtUsers != null && dtUsers.Rows.Count > 0)
            {
                lstEmpRole = GetListFromDataTable(dtUsers);
                count = lstEmpRole.Count;
                return new GetEmployeeRoleResponseModel()
                {
                    EmployeeRoles = _mapper.Map<List<GetEmployeeRole>>(lstEmpRole)
                };
            }
            return null;
        }

        public async Task<GetEmployeeRoleResponseModel> GetEmployeeRoleByEmployeeIdRoleId(int? roleId = null, string employeeId = null)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = EmployeeRoles_Parameter.EMPROLE_REF_CURSOR, OracleDbType = OracleDbType.RefCursor, Direction = ParameterDirection.Output },
                new OracleParameter(){ ParameterName = EmployeeRoles_Parameter.ROLE_ID, Value = (roleId == null) ? DBNull.Value : roleId },
                new OracleParameter(){ ParameterName = EmployeeRoles_Parameter.EMPL_ID, Value = string.IsNullOrEmpty(employeeId) ? DBNull.Value : employeeId  },
            };
            DataTable dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(EmployeeRoles_SP.GET_EMPLOYEE_ROLE_BY_EMPLID_ROLEID, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtUsers != null && dtUsers.Rows.Count > 0)
            {
                List<EmployeeRole> lstEmpRole = GetListFromDataTable(dtUsers);
                return new GetEmployeeRoleResponseModel()
                {
                    EmployeeRoles = _mapper.Map<List<GetEmployeeRole>>(lstEmpRole)
                };
            }
            return null;
        }
        public async Task<int> DeleteEmployeeRoleByRoleId(int roleId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = EmployeeRoles_Parameter.ROLE_ID, Value = roleId },
            };
            await _oracleRepository.Delete(EmployeeRoles_SP.DELETE_EMPLOYEE_ROLE_BY_ROLEID, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }

        /// <summary>
        /// Add or Update Employee Roles for Employee Id
        /// </summary>
        /// <param name="roleModules"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<int> UpsertRoleModuleAsync(List<EmployeeRole> employeeRoles)
        {
            var employeeRole = new List<Employee_Role_Record_Obj>();
            foreach (EmployeeRole empRole in employeeRoles)
            {
                Employee_Role_Record_Obj employee_Role = new()
                {
                    roleid = empRole.ROLE_ID,
                    modifiedby = empRole.MODIFIEDBY,
                    assigndate = empRole.ASSIGN_DT,
                    employeeid = empRole.EMPL_ID,
                    expiredate = empRole.EXPIRE_DT,
                    modifieddate = DateTime.Now,
                    depkeys = (empRole.DEP_KEYS != null && empRole.DEP_KEYS.Any()) ? string.Join(",", empRole.DEP_KEYS) : string.Empty
                };
                employeeRole.Add(employee_Role);
            }
            var obj = new Employee_Role_Table_Type
            {
                Values = employeeRole.ToArray()
            };

            var parameters = new List<OracleParameter>
            {
                new OracleParameter() {
                        ParameterName = EmployeeRoles_Parameter.EMPLOYEE_ROLE_DATA
                        ,OracleDbType = OracleDbType.Array
                        ,UdtTypeName =  EmployeeRoles_Parameter.EMPLOYEE_ROLE_TABLE_TYPE
                        ,Value = obj
                        ,Direction = ParameterDirection.Input
                        }
                };
            return await _oracleRepository.BulkUpdate(EmployeeRoles_SP.SP_UPSERT_EMPLOYEE_ROLES_MAPPING, CommandType.StoredProcedure, parameters.ToArray());
        }


        #region Helpers
        private List<EmployeeRole> GetListFromDataTable(DataTable drEmpRole)
        {
            if (drEmpRole == null || drEmpRole.Rows.Count == 0)
                return null;

            return (from DataRow drEmp in drEmpRole.Rows.Cast<DataRow>() select GetEmpRoleFromDataRow(drEmp)).ToList();
        }
        private EmployeeRole GetEmpRoleFromDataRow(DataRow drEmpRole)
        {
            if (drEmpRole == null)
                return null;

            return new EmployeeRole()
            {
                EMPROLE_ID = Convert.ToString(drEmpRole[EmployeeRoles_Column.EMPROLE_ID]),
                EMPL_ID = Convert.ToString(drEmpRole[EmployeeRoles_Column.EMPL_ID]),
                ROLE_ID = Convert.ToInt32(drEmpRole[EmployeeRoles_Column.ROLE_ID]),
                ROLE_NAME = Convert.ToString(drEmpRole[EmployeeRoles_Column.ROLE_NAME]),
                APP_ID = Convert.ToInt32(drEmpRole[EmployeeRoles_Column.APP_ID]),
                APP_NAME = Convert.ToString(drEmpRole[EmployeeRoles_Column.APP_NAME]),
                MODIFIED = drEmpRole[EmployeeRoles_Column.MODIFIED] != DBNull.Value ? Convert.ToDateTime(drEmpRole[EmployeeRoles_Column.MODIFIED]) : null,
                MODIFIEDBY = Convert.ToString(drEmpRole[EmployeeRoles_Column.MODIFIEDBY]),
                ASSIGN_DT = drEmpRole[EmployeeRoles_Column.ASSIGN_DT] != DBNull.Value ? Convert.ToDateTime(drEmpRole[EmployeeRoles_Column.ASSIGN_DT]) : null,
                EXPIRE_DT = drEmpRole[EmployeeRoles_Column.EXPIRE_DT] != DBNull.Value ? Convert.ToDateTime(drEmpRole[EmployeeRoles_Column.EXPIRE_DT]) : null,
                DEP_KEYS = string.IsNullOrEmpty(Convert.ToString(drEmpRole[EmployeeRoles_Column.DEP_KEYS])) ? null : Convert.ToString(drEmpRole[EmployeeRoles_Column.DEP_KEYS]).Split(",").ToList(),
                STATUS = Convert.ToInt32(drEmpRole[EmployeeRoles_Column.STATUS])
            };
        }
        private IQueryable<Annex> GetFilteredResult(IQueryable<Annex> result, string searchkey)
        {
            if (!string.IsNullOrEmpty(searchkey))
            {
                result = result.Where(column => column.AnnexId.Contains(searchkey) || column.AnnexNo.Contains(searchkey)
                    || column.AnnexDescription.Contains(searchkey) || column.Annexs.Contains(searchkey));
            }
            return result;
        }

        /*
        private IQueryable<Annex> GetSortedResult(IQueryable<Annex> result, string sortColumn, string sortDirection)
        {
            if (string.IsNullOrEmpty(sortDirection) || !(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                sortDirection = DatabaseOrderBy.ASC;

            sortDirection = sortDirection.ToLower();
            var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

            switch (sortColumn)
            {
                case Annexs_Column.ANX_KEY:
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexId) : result.OrderByDescending(column => column.AnnexId));
                    break;
                case Annexs_Column.ANX_NO:
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexNo) : result.OrderByDescending(column => column.AnnexNo));
                    break;
                case Annexs_Column.ANX_DESCRIPTION:
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexDescription) : result.OrderByDescending(column => column.AnnexDescription));
                    break;
                case Annexs_Column.ANNEXS:
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Annexs) : result.OrderByDescending(column => column.Annexs));
                    break;
                default:
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexId) : result.OrderByDescending(column => column.AnnexId));
                    break;
            }
            return result;
        }

        */
        #endregion

        #region CustomUDT

        [OracleCustomTypeMapping(EmployeeRoles_Parameter.EMPLOYEE_ROLE_TABLE_TYPE)]
        private class Employee_Role_Table_Type : CustomCollectionTypeBase<Employee_Role_Table_Type, Employee_Role_Record_Obj>
        {
        }

        [OracleCustomTypeMapping(EmployeeRoles_Parameter.EMPLOYEE_ROLE_RECORD)]
        private class Employee_Role_Record_Obj : CustomTypeBase<Employee_Role_Record_Obj>
        {
            //Note: variable name will be same as used in Oracle Object Type name and OracleMapping attrName will be same as variable name but in Capital
            [OracleObjectMapping("EMPROLEID")]
            public string emproleid;
            [OracleObjectMapping("EMPLOYEEID")]
            public string employeeid;
            [OracleObjectMapping("ROLEID")]
            public int roleid;
            [OracleObjectMapping("MODIFIEDBY")]
            public string modifiedby;
            [OracleObjectMapping("MODIFIEDDATE")]
            public DateTime? modifieddate;
            [OracleObjectMapping("ASSIGNDATE")]
            public DateTime? assigndate;
            [OracleObjectMapping("EXPIREDATE")]
            public DateTime? expiredate;
            [OracleObjectMapping("DEPKEYS")]
            public string depkeys;

            public override void FromCustomObject(OracleConnection connection, object pointerUdt)
            {
                OracleUdt.SetValue(connection, pointerUdt, "EMPROLEID", emproleid);
                OracleUdt.SetValue(connection, pointerUdt, "EMPLOYEEID", employeeid);
                OracleUdt.SetValue(connection, pointerUdt, "ROLEID", roleid);
                OracleUdt.SetValue(connection, pointerUdt, "MODIFIEDBY", modifiedby);
                OracleUdt.SetValue(connection, pointerUdt, "MODIFIEDDATE", modifieddate);
                OracleUdt.SetValue(connection, pointerUdt, "ASSIGNDATE", assigndate);
                OracleUdt.SetValue(connection, pointerUdt, "EXPIREDATE", expiredate);
                OracleUdt.SetValue(connection, pointerUdt, "DEPKEYS", depkeys);
            }
            public override void ToCustomObject(OracleConnection connection, object pointerUdt)
            {
                emproleid = (string)OracleUdt.GetValue(connection, pointerUdt, "EMPROLEID");
                employeeid = (string)OracleUdt.GetValue(connection, pointerUdt, "EMPLOYEEID");
                roleid = (int)OracleUdt.GetValue(connection, pointerUdt, "ROLEID");
                modifiedby = (string)OracleUdt.GetValue(connection, pointerUdt, "MODIFIEDBY");
                modifieddate = (DateTime?)OracleUdt.GetValue(connection, pointerUdt, "MODIFIEDDATE");
                assigndate = (DateTime?)OracleUdt.GetValue(connection, pointerUdt, "ASSIGNDATE");
                expiredate = (DateTime?)OracleUdt.GetValue(connection, pointerUdt, "EXPIREDATE");
                depkeys = (string)OracleUdt.GetValue(connection, pointerUdt, "DEPKEYS");
            }
        }
        #endregion

    }
}
