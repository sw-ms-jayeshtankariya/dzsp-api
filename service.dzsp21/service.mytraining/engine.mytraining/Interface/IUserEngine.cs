using component.common.model;

using System.Threading.Tasks;

namespace engine.mytraining.Interface
{
    public interface IUserEngine
    {
        Task<AuthenticationResult> AuthenticateAsync();
        Task<bool> LogoutAsync(LogoutModel model);
        Task<ViewUserModel> GetAsync(string employeeId);
        Task<GetUserResponseModel> GetAllAsync(GetUserRequestModel model);
    }
}
