using access.portal.Interface;

using component.common.model.Struct;
using component.helper;
using component.repository;

using model.portal;

using Oracle.ManagedDataAccess.Client;

using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

using JobStatus_Column = component.common.model.Struct.CronJobs.JobStatusColumns;
using JobStatus_SP = component.common.model.Struct.CronJobs.StoredProcedures;

namespace access.portal.Data
{
    public class JobStatusData : DatabaseHelper, IJobStatusData
    {
        private readonly IOracleRepository _oracleRepository;
        public JobStatusData(IOracleRepository oracleRepository)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
        }
        /// <summary>
        /// Add Cron Job to Jobstatus
        /// </summary>
        /// <param name="jobStatus"></param>
        /// <returns></returns>
        public async Task<int> AddAsync(JobStatus jobStatus)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = JobStatus_Column.JOB_NAME, Value = jobStatus.Job_Name },
                new OracleParameter(){ ParameterName = JobStatus_Column.LAST_EXECUTION_DATE, Value = jobStatus.Last_Execution_Date },
                new OracleParameter(){ ParameterName = JobStatus_Column.IS_PROCESSING, Value = jobStatus.Is_Processing ? 1 : 0 },
                new OracleParameter() { ParameterName = JobStatus_Column.RETURNVALUE, OracleDbType = OracleDbType.Int32 , Direction = ParameterDirection.Output }
            };
            var result = _oracleRepository.InsertWithTransaction<int>(JobStatus_SP.ADD_JOBSTATUS, CommandType.StoredProcedure, parameters.ToArray());
            return result;
        }
        /// <summary>
        /// Update Cron Job to Jobstatus
        /// </summary>
        /// <param name="jobStatus"></param>
        /// <returns></returns>
        public async Task<int> UpdateAsync(JobStatus jobStatus)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = JobStatus_Column.ID_IU, Value = jobStatus.Id },
                new OracleParameter(){ ParameterName = JobStatus_Column.JOB_NAME_IU, Value = jobStatus.Job_Name },
                new OracleParameter(){ ParameterName = JobStatus_Column.LAST_EXECUTION_DATE_IU, Value = jobStatus.Last_Execution_Date },
                new OracleParameter(){ ParameterName = JobStatus_Column.IS_PROCESSING_IU, Value = jobStatus.Is_Processing ? 1 : 0 },
            };
            return await _oracleRepository.Update(JobStatus_SP.UPDATE_JOBSTATUS, CommandType.StoredProcedure, parameters.ToArray());
        }
        /// <summary>
        /// Get Job detail by Name
        /// </summary>
        /// <param name="jobName"></param>
        /// <returns></returns>
        public async Task<JobStatus> GetJobByNameAsync(string jobName)
        {
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = JobStatus_Column.JOB_NAME, Value = jobName } ,
                new OracleParameter() { ParameterName = "cvJOBSTATUS", OracleDbType = OracleDbType.RefCursor , Direction = ParameterDirection.Output }
            };

            DataTable dtJobStatus = await Task.FromResult(_oracleRepository.GetDataTable(JobStatus_SP.GET_JOBSTATUS_BY_NAME, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtJobStatus != null && dtJobStatus.Rows.Count > 0)
            {
                JobStatus jobStatus = GetJobStatusFromDataRow(dtJobStatus.Rows[0]);
                if (jobStatus != null)
                    return jobStatus;
            }
            return null;
        }

        #region Helpers
        private JobStatus GetJobStatusFromDataRow(DataRow drJobStatus)
        {
            if (drJobStatus == null)
                return null;

            return new JobStatus()
            {
                Id = Convert.ToInt32(drJobStatus[JobStatus_Column.ID]),
                Is_Processing = Convert.ToBoolean(drJobStatus[JobStatus_Column.IS_PROCESSING]),
                Job_Name = Convert.ToString(drJobStatus[JobStatus_Column.JOB_NAME]),
                Last_Execution_Date = Convert.ToDateTime(drJobStatus[JobStatus_Column.LAST_EXECUTION_DATE])
            };
        }
        #endregion
    }
}
