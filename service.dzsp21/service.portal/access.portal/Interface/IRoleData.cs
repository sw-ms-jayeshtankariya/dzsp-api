using component.common.model.EPortal.Entity;

using model.portal;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace access.portal.Interface
{
    public interface IRoleData
    {
        Task<GetRoleResponseModel> GetAllAsync(GetRoleRequestModel model);
        Task<Role> GetByNameAsync(string roleName, int appId);
        Task<int> AddAsync(Role role);
        Task<int> UpdateAsync(Role role);
        Task<Role> GetByIdAsync(int roleId);
        Task<GetApplicationResponseModel> GetAllApplication();

        Task<List<ViewRoleModuleModel>> GetRoleModuleAsync(int appId, int? roleId = null);
        Task<int> UpsertRoleModuleAsync(List<UpsertModuleRoleRequestModel> roleModules, int roleId, string userId);
    }
}
