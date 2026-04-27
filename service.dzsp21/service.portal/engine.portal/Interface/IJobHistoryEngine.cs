using model.portal;

using System.Threading.Tasks;

namespace engine.portal.Interface
{
    /// <summary>
    /// IJobHistoryEngine
    /// </summary>
    public interface IJobHistoryEngine
    {
        /// <summary>
        /// Add Job History
        /// </summary>
        /// <param name="jobHistory"></param>
        /// <returns></returns>
        Task<int> AddAsync(JobHistory jobHistory);
    }
}
