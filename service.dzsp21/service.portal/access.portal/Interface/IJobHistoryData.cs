using model.portal;

using System.Threading.Tasks;

namespace access.portal.Interface
{
    public interface IJobHistoryData
    {
        /// <summary>
        /// Add Job History to DB
        /// </summary>
        /// <param name="jobHistory"></param>
        /// <returns></returns>
        Task<int> AddAsync(JobHistory jobHistory);
    }
}
