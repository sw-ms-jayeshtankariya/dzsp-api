using component.common.model;

using System.Collections.Generic;

namespace component.authentication
{
    public interface ITokenService
    {
        AuthenticationResult GenerateToken(UserModel userModel, List<ApplicationModel> applications = null);
        AuthenticationResult GenerateToken(string refreshToken, string accessToken);
    }
}
