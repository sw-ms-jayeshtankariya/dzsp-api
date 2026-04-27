using component.common.model;

using System.Threading.Tasks;

namespace component.helper.Interface
{
    public interface IAccessTokenHelper
    {
        Task<string> GetNewAccessTokenAsync();
        Task<string> GenerateAccessTokenAsync();
        Task<TokenResponseModel> RequestAccessTokenAsync(string refreshToken);
    }
}
