using access.portal.Interface;

using component.common.model.Struct;
using component.exception;
using component.helper;

using engine.portal.Interface;

using model.portal;

using System.Threading.Tasks;

namespace engine.portal
{
    public class JobHistoryEngine : ValidationHelper, IJobHistoryEngine
    {
        private readonly IJobHistoryData _jobHistoryData;
        public JobHistoryEngine(IJobHistoryData jobHistoryData)
        {
            _jobHistoryData = jobHistoryData;
        }
        /// <summary>
        /// Add Job History
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        public async Task<int> AddAsync(JobHistory model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _jobHistoryData.AddAsync(model);
        }
    }
}
