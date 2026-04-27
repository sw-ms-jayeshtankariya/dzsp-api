using component.common.model;
using component.common.model.EPortal.Entity;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace access.mytraining.Interface
{
    public interface IUserData
    {
        Task<User> GetByIdAsync(string employeeId);
        Task<List<ApplicationModel>> GetUserRoleApplicationModels(string employeeId);
        Task<GetUserResponseModel> GetAllAsync(GetUserRequestModel model);
    }
}
