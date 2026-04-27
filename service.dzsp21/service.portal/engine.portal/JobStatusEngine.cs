using access.portal.Interface;

using component.common.model.Struct;
using component.exception;
using component.helper;

using engine.portal.Interface;

using model.portal;

using System.Threading.Tasks;

namespace engine.portal
{
    public class JobStatusEngine : ValidationHelper, IJobStatusEngine
    {
        private readonly IJobStatusData _jobStatusData;
        /// <summary>
        /// JobStatusEngine
        /// </summary>
        /// <param name="jobStatusData"></param>
        public JobStatusEngine(IJobStatusData jobStatusData)
        {
            _jobStatusData = jobStatusData;
        }
        /// <summary>
        /// Add Job status
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        public async Task<int> AddAsync(JobStatus model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _jobStatusData.AddAsync(model);
        }
        /// <summary>
        /// Update Job Status
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        public async Task<int> UpdateAsync(JobStatus model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _jobStatusData.UpdateAsync(model);
        }
        /// <summary>
        /// Get Job by name
        /// </summary>
        /// <param name="jobName"></param>
        /// <returns></returns>
        public async Task<JobStatus> GetJobByNameAsync(string jobName)
        {
            return await _jobStatusData.GetJobByNameAsync(jobName);
        }
    }
}
