using access.portal.Interface;

using AutoMapper;

using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.helper;
using component.repository;

using model.portal;

using Oracle.ManagedDataAccess.Client;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

using static component.repository.OracleRepository;

using GroupApprovers_Column = component.common.model.Struct.EPortal.Database.GroupApprovers.DBColumns;
using GroupApprovers_Field = component.common.model.Struct.EPortal.Database.GroupApprovers.Field;
using GroupApprovers_Parameter = component.common.model.Struct.EPortal.Database.GroupApprovers.Parameters;
using GroupApprovers_SP = component.common.model.Struct.EPortal.Database.GroupApprovers.StoredProcedures;

namespace access.portal.Data
{
    public class GroupApproverData : DatabaseHelper, IGroupApproverData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        public GroupApproverData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
            _mapper = mapper;
        }

        /// <summary>
        /// Get All Groups
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<GetGroupApproverResponseModel> GetAllAsync(GetGroupApproverRequestModel model)
        {
            List<GroupApprover> lstGroups = new();
            var count = 0;
            DataTable dtGroups = await Task.FromResult(_oracleRepository.GetDataTable(GroupApprovers_SP.GET_GROUPS, CommandType.StoredProcedure, SetParameterForGetGroups(groupTypes: model.Filters?.GroupTypes).ToArray()));
            if (dtGroups != null && dtGroups.Rows.Count > 0)
            {
                lstGroups = GetListFromDataTable(dtGroups);
                count = lstGroups.Count;
                if (model != null)
                {
                    var result = GetFilteredResult(lstGroups.AsQueryable(), model.SearchKey);
                    if (result != null)
                    {
                        count = result.Count();
                        result = GetSortedResult(result, model.SortColumn, model.SortDirection);
                        result = GetPaginationResult(result, model.PageIndex, model.PageSize);
                        lstGroups = result.ToList();
                    }
                }
            }

            return new GetGroupApproverResponseModel()
            {
                Data = _mapper.Map<List<ViewGroupApproverModel>>(lstGroups),
                TotalRecords = count
            };
        }
        /// <summary>
        /// Get Group by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<(List<GroupApprover>, List<GroupUsers>)> GetByIdAsync(List<string> groupIds)
        {
            StringArrayType groupKeys = new()
            {
                Values = groupIds == null ? Array.Empty<string>() : groupIds.ToArray()
            };

            List<GroupApprover> groups = new();
            List<GroupUsers> lstUsers = new();
            var parameters = new List<OracleParameter>
            {
                //new OracleParameter() { ParameterName = GroupApprovers_Parameter.GRP_KEY, Value = id },
                 new OracleParameter(){
                    ParameterName = GroupApprovers_Parameter.GRP_KEY,
                    UdtTypeName = "SYS.ODCIVARCHAR2LIST",
                    OracleDbType = OracleDbType.Array,
                    Value =  groupKeys
                },

                new OracleParameter(GroupApprovers_Parameter.GROUPS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter(GroupApprovers_Parameter.GROUP_USERS_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
            };
            DataSet dsGroups = await Task.FromResult(_oracleRepository.GetDataSet(GroupApprovers_SP.GET_GROUP_BY_ID, CommandType.StoredProcedure, parameters.ToArray()));

            if (dsGroups != null && dsGroups.Tables.Count > 0)
            {
                var dtGroups = dsGroups.Tables[0];
                if (dtGroups != null && dtGroups.Rows.Count > 0)
                {
                    //groups = GetGroupsFromDataRow(dtGroups.Rows[0]);
                    groups = GetListFromDataTable(dtGroups);
                    if (groups != null)
                        lstUsers = GetUserListFromDataTable(dsGroups.Tables[1]);
                }
            }
            return (groups, lstUsers);
        }
        /// <summary>
        /// Get Group by Name
        /// </summary>
        /// <param name="groupName"></param>
        /// <returns></returns>
        public async Task<GroupApprover> GetByNameAsync(string groupName)
        {
            DataTable dtGroups = await Task.FromResult(_oracleRepository.GetDataTable(GroupApprovers_SP.GET_GROUPS, CommandType.StoredProcedure, SetParameterForGetGroups(groupName).ToArray()));
            if (dtGroups != null && dtGroups.Rows.Count > 0)
            {
                GroupApprover group = GetGroupsFromDataRow(dtGroups.Rows[0]);
                if (group != null)
                    return group;
            }
            return null;
        }
        /// <summary>
        /// Add Group
        /// </summary>
        /// <param name="groupApprover"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(GroupApprover groupApprover)
        {
            List<OracleParameter> parameters = GetParametersFromModel(groupApprover);
            await _oracleRepository.Insert(GroupApprovers_SP.UPSERT_GROUP, CommandType.StoredProcedure, parameters.ToArray());

            string groupKey = parameters.Single(parameter => parameter.ParameterName == GroupApprovers_Parameter.NEW_GRP_KEY).Value.ToString();
            //GetByNameAsync(groupApprover.GroupName)?.Result?.GroupKey;
            return groupKey;
        }
        /// <summary>
        /// Update Group
        /// </summary>
        /// <param name="groupApprover"></param>
        /// <returns></returns>
        public async Task<int> UpdateAsync(GroupApprover groupApprover)
        {
            await _oracleRepository.Update(GroupApprovers_SP.UPSERT_GROUP, CommandType.StoredProcedure, GetParametersFromModel(groupApprover).ToArray());
            return 1;
        }
        /// <summary>
        /// Delete Group
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<int> DeleteAsync(string grpKey, string modifiedBy)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = GroupApprovers_Parameter.GRP_KEY, Value = grpKey },
                new OracleParameter(){ ParameterName = GroupApprovers_Parameter.MODIFIED_BY, Value = modifiedBy},
            };
            await _oracleRepository.Delete(GroupApprovers_SP.DELETE_GROUP_BY_ID, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }
        /// <summary>
        /// Add Group Users
        /// </summary>
        /// <param name="groupKey"></param>
        /// <param name="employeeIds"></param>
        /// <returns></returns>
        public async Task<int> AddGroupUsersAsync(string groupKey, List<string> employeeIds)
        {
            StringArrayType employees = new()
            {
                Values = employeeIds == null ? Array.Empty<string>() : employeeIds.ToArray()
            };

            var parameters = new List<OracleParameter>
            {
                new OracleParameter() { ParameterName = GroupApprovers_Parameter.GRP_KEY, Value = groupKey },
                 new OracleParameter(){
                    ParameterName = GroupApprovers_Parameter.EMPL_IDS,
                    UdtTypeName = "SYS.ODCIVARCHAR2LIST",
                    OracleDbType = OracleDbType.Array,
                    Value =  employees
                },
            };

            await _oracleRepository.Insert(GroupApprovers_SP.ADD_GROUP_APPROVERS, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }

        #region Helpers
        private List<OracleParameter> GetParametersFromModel(GroupApprover groupApprover)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = GroupApprovers_Parameter.GRP_KEY, Value = string.IsNullOrEmpty(groupApprover.GroupKey) ? DBNull.Value: groupApprover.GroupKey  },
                new OracleParameter(){ ParameterName = GroupApprovers_Parameter.GRP_NAME, Value = groupApprover.GroupName},
                new OracleParameter(){ ParameterName = GroupApprovers_Parameter.GRP_TYPE, Value = groupApprover.GroupType },
                new OracleParameter(){ ParameterName = GroupApprovers_Parameter.STATUS, Value = groupApprover.Status },
                new OracleParameter(){ ParameterName = GroupApprovers_Parameter.CREATED_BY, Value = groupApprover.CreatedBy },
                new OracleParameter(){ ParameterName = GroupApprovers_Parameter.MODIFIED_BY, Value = groupApprover.ModifiedBy },
                new OracleParameter() { ParameterName = GroupApprovers_Parameter.NEW_GRP_KEY, OracleDbType = OracleDbType.Varchar2, Direction = ParameterDirection.Output , Size = 50 }
            };
            return parameters;
        }
        private List<OracleParameter> SetParameterForGetGroups(string groupName = null, string[] groupTypes = null)
        {
            StringArrayType groupType = new()
            {
                Values = groupTypes == null ? Array.Empty<string>() : groupTypes
            };

            var parameters = new List<OracleParameter>
            {
             new OracleParameter(GroupApprovers_Parameter.GROUPS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
             new OracleParameter() { ParameterName = GroupApprovers_Parameter.GRP_NAME, Value = groupName == null ? DBNull.Value : groupName},
             new OracleParameter(){
                    ParameterName = GroupApprovers_Parameter.GRP_TYPE,
                    UdtTypeName = "SYS.ODCIVARCHAR2LIST",
                    OracleDbType = OracleDbType.Array,
                    Value =  groupType
                },
            };

            return parameters;
        }
        private List<GroupUsers> GetUserListFromDataTable(DataTable dtUsers)
        {
            if (dtUsers == null || dtUsers.Rows.Count == 0)
                return null;

            return (from DataRow drGroup in dtUsers.Rows.Cast<DataRow>() select GetUsersFromDataRow(drGroup)).ToList();
        }
        private GroupUsers GetUsersFromDataRow(DataRow drGroup)
        {
            if (drGroup == null)
                return null;

            return new GroupUsers()
            {
                EmployeeId = Convert.ToString(drGroup[GroupApprovers_Column.EMPL_ID]),
                FirstName = Convert.ToString(drGroup[GroupApprovers_Column.FIRST_NAME]),
                LastName = Convert.ToString(drGroup[GroupApprovers_Column.LAST_NAME]),
                AnnexKey = Convert.ToString(drGroup[GroupApprovers_Column.ANNEX_KEY]),
                DepartmentKey = Convert.ToString(drGroup[GroupApprovers_Column.DEP_KEY]),
                PrimaryEmail = Convert.ToString(drGroup[GroupApprovers_Column.EMAIL]),
                SecondaryEmail = Convert.ToString(drGroup[GroupApprovers_Column.SECONDARY_EMAIL]),
                SecondaryEmailNotify = Convert.ToString(drGroup[GroupApprovers_Column.SECONDARY_EMAIL_NOTIFY]),
                GroupKey = Convert.ToString(drGroup[GroupApprovers_Column.GRP_KEY]),
            };
        }
        private List<GroupApprover> GetListFromDataTable(DataTable dtGroups)
        {
            if (dtGroups == null || dtGroups.Rows.Count == 0)
                return null;

            return (from DataRow drGroup in dtGroups.Rows.Cast<DataRow>() select GetGroupsFromDataRow(drGroup)).ToList();
        }
        private GroupApprover GetGroupsFromDataRow(DataRow drGroup)
        {
            if (drGroup == null)
                return null;

            return new GroupApprover()
            {
                GroupKey = Convert.ToString(drGroup[GroupApprovers_Column.GRP_KEY]),
                GroupName = Convert.ToString(drGroup[GroupApprovers_Column.GRP_NAME]),
                GroupType = Convert.ToString(drGroup[GroupApprovers_Column.GRP_TYPE]),
                CreatedBy = Convert.ToString(drGroup[GroupApprovers_Column.CREATED_BY]),
                CreatedDate = Convert.ToDateTime(drGroup[GroupApprovers_Column.CREATED_DATE]),
                Status = Convert.ToInt32(drGroup[GroupApprovers_Column.STATUS]),
                ModifiedBy = Convert.ToString(drGroup[GroupApprovers_Column.MODIFIED_BY]),
                ModifiedDate = drGroup[GroupApprovers_Column.MODIFIED_DATE] == DBNull.Value ? null : Convert.ToDateTime(drGroup[GroupApprovers_Column.MODIFIED_DATE]),
                Users = Convert.ToInt32(drGroup[GroupApprovers_Column.USERS])
            };
        }
        private IQueryable<GroupApprover> GetFilteredResult(IQueryable<GroupApprover> result, string searchkey)
        {
            if (!string.IsNullOrEmpty(searchkey))
            {
                result = result.Where(column => column.GroupName.ToLower().Contains(searchkey.ToLower()));
            }
            return result;
        }
        private IQueryable<GroupApprover> GetSortedResult(IQueryable<GroupApprover> result, string sortColumn, string sortDirection)
        {
            if (string.IsNullOrEmpty(sortDirection) || !(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                sortDirection = DatabaseOrderBy.ASC;

            sortColumn = sortColumn.ToLower();
            sortDirection = sortDirection.ToLower();
            var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

            if (sortColumn == GroupApprovers_Field.GROUP_NAME.ToLower())
                result = sortDirection == databaseOrderByASC ? result.OrderBy(column => column.GroupName) : result.OrderByDescending(column => column.GroupName);
            else if (sortColumn == GroupApprovers_Field.USERS.ToLower())
                result = sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Users) : result.OrderByDescending(column => column.Users);
            else if (sortColumn == GroupApprovers_Field.CREATEDBY.ToLower())
                result = sortDirection == databaseOrderByASC ? result.OrderBy(column => column.CreatedBy) : result.OrderByDescending(column => column.CreatedBy);
            else if (sortColumn == GroupApprovers_Field.CREATEDDATE.ToLower())
                result = sortDirection == databaseOrderByASC ? result.OrderBy(column => column.CreatedDate) : result.OrderByDescending(column => column.CreatedDate);
            else if (sortColumn == GroupApprovers_Field.MODIFIEDBY.ToLower())
                result = sortDirection == databaseOrderByASC ? result.OrderBy(column => column.ModifiedBy) : result.OrderByDescending(column => column.ModifiedBy);
            else if (sortColumn == GroupApprovers_Field.MODIFIEDDATE.ToLower())
                result = sortDirection == databaseOrderByASC ? result.OrderBy(column => column.ModifiedDate) : result.OrderByDescending(column => column.ModifiedDate);
            else
                result = sortDirection == databaseOrderByASC ? result.OrderBy(column => column.GroupName) : result.OrderByDescending(column => column.GroupName);

            return result;
        }
        #endregion
    }
}
