using model.portal;

using System.Threading.Tasks;

namespace engine.portal.Interface
{
    public interface IAuditLogEngine
    {
        Task<GetAuditLogFilterResponseModel> GetFilterAsync();
        Task<GetAuditLogResponseModel> GetAllAsync(GetAuditLogRequestModel model);
    }
}
