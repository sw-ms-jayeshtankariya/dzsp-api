using component.common.model;
using model.portal;
using System.Threading.Tasks;

namespace access.portal.Interface
{
    public interface IAuditLogData
    {
        Task<GetAuditLogFilterResponseModel> GetFilterAsync();
        Task<GetAuditLogResponseModel> GetAllAsync(GetAuditLogRequestModel model);
        Task<int> AddAsync(AddAuditLogModel model);
    }
}
