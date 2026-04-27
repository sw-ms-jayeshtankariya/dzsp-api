using access.mytraining.Interface;
using component.common.model;
using component.common.model.Struct;
using component.helper;
using component.repository;

using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;

using System.Threading.Tasks;

using AuditLog_Parameter = component.common.model.Struct.EPortal.Database.AuditLogs.Parameters;
using AuditLog_SP = component.common.model.Struct.EPortal.Database.AuditLogs.StoredProcedures;

namespace access.mytraining.Data
{
    public class AuditLogData : DatabaseHelper, IAuditLogData
    {
        private readonly IOracleRepository _oracleRepository;
        public AuditLogData(IOracleRepository oracleRepository)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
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
    }
}
