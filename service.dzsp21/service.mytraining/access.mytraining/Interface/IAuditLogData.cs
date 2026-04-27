using component.common.model;

using System.Threading.Tasks;

namespace access.mytraining.Interface
{
    public interface IAuditLogData
    {
        Task<int> AddAsync(AddAuditLogModel model);
    }
}
