using access.portal.Interface;

using AutoMapper;

using component.common.model;
using component.common.model.Struct;
using component.helper;
using component.repository;

using db.portal.Entity;

using model.portal;

using Oracle.ManagedDataAccess.Client;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

using AuditLog_Column = component.common.model.Struct.EPortal.Database.AuditLogs.Columns;
using AuditLog_Parameter = component.common.model.Struct.EPortal.Database.AuditLogs.Parameters;
using AuditLog_SP = component.common.model.Struct.EPortal.Database.AuditLogs.StoredProcedures;

namespace access.portal.Data
{
    public class AuditLogData : DatabaseHelper, IAuditLogData
    {
        private readonly IOracleRepository _oracleRepository;
        public readonly List<Department> department = new List<Department>();
        private readonly IMapper _mapper;

        public AuditLogData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
            _mapper = mapper;
        }

        public async Task<GetAuditLogFilterResponseModel> GetFilterAsync()
        {
            var response = new GetAuditLogFilterResponseModel();
            var lstAuditLogs = new List<FilterValueModel>();
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = AuditLog_Parameter.AUDITLOGFILTER_REF_CURSOR, OracleDbType = OracleDbType.RefCursor,Direction= ParameterDirection.Output },
            };
            var dtAuditLogs = await Task.FromResult(_oracleRepository.GetDataTable(AuditLog_SP.GET_AUDIT_LOG_FILTER, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtAuditLogs != null && dtAuditLogs.Rows.Count > 0)
            {
                lstAuditLogs = GetFilterListFromDataTable(dtAuditLogs);
                if (lstAuditLogs != null && lstAuditLogs.Any())
                {
                    response.AppName = lstAuditLogs.Where(x => x.Type == "Application").DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                    response.Module = lstAuditLogs.Where(x => x.Type == "Module").DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                    response.User = lstAuditLogs.Where(x => x.Type == "Employee").DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                }
            }
            return response;
        }
        public async Task<GetAuditLogResponseModel> GetAllAsync(GetAuditLogRequestModel model)
        {
            List<AuditLog> lstAuditLogs = new List<AuditLog>();
            var count = 0;
            string EmployeeNames = string.Empty;
            string ApplicationIds = string.Empty;
            string ModuleIds = string.Empty;
            DateTime? StartDate = null;
            DateTime? EndDate = null;
            if (model.Filters != null)
            {
                EmployeeNames = model.Filters?.Users?.Length > 0 ? string.Join(",", model.Filters.Users) : string.Empty;
                ApplicationIds = model.Filters?.AppNames?.Length > 0 ? string.Join(",", model.Filters.AppNames) : string.Empty;
                ModuleIds = model.Filters?.Modules?.Length > 0 ? string.Join(",", model.Filters.Modules) : string.Empty;
                StartDate = model.Filters?.StartDate != null ? model.Filters?.StartDate.Value.Date : null;
                EndDate = model.Filters?.EndDate != null ? model.Filters?.EndDate.Value.Date : null;
            }
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = AuditLog_Parameter.AUDITLOG_REF_CURSOR, OracleDbType = OracleDbType.RefCursor,Direction= ParameterDirection.Output },
                new OracleParameter(){ ParameterName = AuditLog_Parameter.SEARCH_KEY, Value = model.SearchKey },
                new OracleParameter(){ ParameterName = AuditLog_Parameter.SORT_COLUMN, Value = model.SortColumn },
                new OracleParameter(){ ParameterName = AuditLog_Parameter.SORT_DIRECTION, Value = model.SortDirection },
                new OracleParameter(){ ParameterName = AuditLog_Parameter.PAGE_INDEX, Value = model.PageIndex},
                new OracleParameter(){ ParameterName = AuditLog_Parameter.PAGE_SIZE, Value = model.PageSize},
                new OracleParameter(){ ParameterName = AuditLog_Parameter.EMPLOYEE_NAMES, Value = EmployeeNames},
                new OracleParameter(){ ParameterName = AuditLog_Parameter.APPLICATION_IDS, Value = ApplicationIds},
                new OracleParameter(){ ParameterName = AuditLog_Parameter.MODULE_IDS, Value = ModuleIds},
                new OracleParameter(){ ParameterName = AuditLog_Parameter.START_DATE, Value = StartDate},
                new OracleParameter(){ ParameterName = AuditLog_Parameter.END_DATE, Value = EndDate},
                new OracleParameter(){ ParameterName = AuditLog_Parameter.TOTAL_RECORD, OracleDbType = OracleDbType.Int32, Direction= ParameterDirection.Output },
            };

            DataTable dtAuditLogs = await Task.FromResult(_oracleRepository.GetDataTable(AuditLog_SP.GET_AUDIT_LOGS, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtAuditLogs != null && dtAuditLogs.Rows.Count > 0)
            {
                count = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters[11].Value).Value);
                lstAuditLogs = GetListFromDataTable(dtAuditLogs);
            }
            return new GetAuditLogResponseModel()
            {
                Data = _mapper.Map<List<ViewAuditLogModel>>(lstAuditLogs),
                TotalRecords = count
            };
        }
        public async Task<int> AddAsync(AddAuditLogModel model)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = AuditLog_Parameter.APP_ID, Value = model.AppId },
                new OracleParameter(){ ParameterName = AuditLog_Parameter.EMPL_NAME, Value = model.EmplName },
                new OracleParameter(){ ParameterName = AuditLog_Parameter.MODULE_ID, Value = model.ModuleId },
                new OracleParameter(){ ParameterName = AuditLog_Parameter.ACTION, Value = model.Activity },
                new OracleParameter(){ ParameterName = AuditLog_Parameter.LOG_DATE, Value = DateTime.Now }
            };
            await _oracleRepository.Insert(AuditLog_SP.INSERT_AUDIT_LOGS, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }

        #region Helpers
        private List<AuditLog> GetListFromDataTable(DataTable dtAuditLogs)
        {
            if (dtAuditLogs == null || dtAuditLogs.Rows.Count == 0)
                return null;

            return (from DataRow drAuditLog in dtAuditLogs.Rows.Cast<DataRow>() select GetAuditLogFromDataRow(drAuditLog)).ToList();
        }
        private AuditLog GetAuditLogFromDataRow(DataRow drAuditLog)
        {
            if (drAuditLog == null)
                return null;

            return new AuditLog()
            {
                Id = Convert.ToInt32(drAuditLog[AuditLog_Column.ID]),
                EmplName = Convert.ToString(drAuditLog[AuditLog_Column.EMPL_NAME]).Trim(),
                AppId = Convert.ToInt32(drAuditLog[AuditLog_Column.APP_ID]),
                ModuleId = Convert.ToInt32(drAuditLog[AuditLog_Column.MODULE_ID]),
                Action = Convert.ToString(drAuditLog[AuditLog_Column.ACTION]).Trim(),
                LogDate = drAuditLog[AuditLog_Column.LOG_DATE] != DBNull.Value ? Convert.ToDateTime(drAuditLog[AuditLog_Column.LOG_DATE]) : null,
                AppName = Convert.ToString(drAuditLog[AuditLog_Column.APP_NAME]).Trim(),
                ModuleName = Convert.ToString(drAuditLog[AuditLog_Column.MODULE_NAME]),
            };
        }
        #endregion
    }
}
