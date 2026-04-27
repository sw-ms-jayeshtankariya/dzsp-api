using access.portal.Interface;

using component.common.model.Struct;
using component.helper;
using component.repository;

using model.portal;

using Oracle.ManagedDataAccess.Client;

using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

using JobHistory_Column = component.common.model.Struct.CronJobs.JobHistoryColumns;
using JobHistory_SP = component.common.model.Struct.CronJobs.StoredProcedures;

namespace access.portal.Data
{
    /// <summary>
    /// Job History
    /// </summary>
    public class JobHistoryData : DatabaseHelper, IJobHistoryData
    {
        private readonly IOracleRepository _oracleRepository;
        public JobHistoryData(IOracleRepository oracleRepository)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
        }
        /// <summary>
        /// Add Job History to DB
        /// </summary>
        /// <param name="jobHistory"></param>
        /// <returns></returns>
        public async Task<int> AddAsync(JobHistory jobHistory)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = JobHistory_Column.JOB_NAME, Value = jobHistory.Job_Name },
                new OracleParameter(){ ParameterName = JobHistory_Column.EXECUTION_DATE, Value = jobHistory.Execution_Date },
                new OracleParameter(){ ParameterName = JobHistory_Column.ERROR_DESCRIPTION, Value = jobHistory.Error_Description },
                new OracleParameter(){ ParameterName = JobHistory_Column.JOB_STATUS, Value = jobHistory.Job_Status }
            };
            return await _oracleRepository.Insert(JobHistory_SP.ADD_JOBHISTORY, CommandType.StoredProcedure, parameters.ToArray(), 0);
        }
    }
}
