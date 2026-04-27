using model.portal;

using System.Threading.Tasks;

namespace engine.portal.Interface
{
    public interface IJobStatusEngine
    {
        /// <summary>
        /// Add Job Status
        /// </summary>
        /// <param name="jobStatus"></param>
        /// <returns></returns>
        Task<int> AddAsync(JobStatus jobStatus);
        /// <summary>
        /// Update Job Status
        /// </summary>
        /// <param name="jobStatus"></param>
        /// <returns></returns>
        Task<int> UpdateAsync(JobStatus jobStatus);
        /// <summary>
        /// Get Job by Name
        /// </summary>
        /// <param name="jobName"></param>
        /// <returns></returns>
        Task<JobStatus> GetJobByNameAsync(string jobName);
    }
}
