using model.portal;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace engine.portal.Interface
{
    public interface IRoleEngine
    {
        Task<GetRoleResponseModel> GetAllAsync(GetRoleRequestModel model);
        Task<AddRoleResponseModel> AddAsync(AddRoleRequestModel model);
        Task<UpdateRoleResponseModel> UpdateAsync(UpdateRoleRequestModel model);
        Task<ViewRoleModel> GetAsync(int roleId);
        Task<GetApplicationResponseModel> GetAllApplication();
        Task<UpdateRoleResponseModel> DeleteAsync(int roleId);
        Task<GetAssignedUserResponseModel> GetAssignedUserCount(int roleId);
        Task<List<ViewRoleModuleModel>> GetRoleModulesAsync(int appId);
    }
}
