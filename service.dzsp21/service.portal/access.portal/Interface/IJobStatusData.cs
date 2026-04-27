using model.portal;

using System.Threading.Tasks;

namespace access.portal.Interface
{
    public interface IJobStatusData
    {
        /// <summary>
        /// Add Cron Job to Jobstatus
        /// </summary>
        /// <param name="jobStatus"></param>
        /// <returns></returns>
        Task<int> AddAsync(JobStatus jobStatus);
        /// <summary>
        /// Update Cron Job to Jobstatus
        /// </summary>
        /// <param name="jobStatus"></param>
        /// <returns></returns>
        Task<int> UpdateAsync(JobStatus jobStatus);
        /// <summary>
        /// Get Job detail by Name
        /// </summary>
        /// <param name="jobName"></param>
        /// <returns></returns>
        Task<JobStatus> GetJobByNameAsync(string jobName);
    }
}
