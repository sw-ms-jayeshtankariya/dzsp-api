using component.common.model;
using component.helper.Interface;

using IdentityServer4.AccessTokenValidation;

using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace component.helper
{
    public class AuthenticationDelegatingHandler : DelegatingHandler
    {
        public TokenResponseModel Token { get; set; }
        private readonly IAccessTokenHelper _accessTokenHelper;
        public AuthenticationDelegatingHandler(IAccessTokenHelper accessTokenHelper)
        {
            _accessTokenHelper = accessTokenHelper;

        }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            string accessToken;
            if (Token == null)
                accessToken = await _accessTokenHelper.GetNewAccessTokenAsync();
            else
            {
                if (InnerHandler == null)
                    InnerHandler = new HttpClientHandler();
                accessToken = Token.AccessToken;
            }
            request.Headers.Authorization = new AuthenticationHeaderValue(IdentityServerAuthenticationDefaults.AuthenticationScheme, accessToken);
            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
            {
                if (!string.IsNullOrEmpty(Token?.RefreshToken))
                {
                    Token = await _accessTokenHelper.RequestAccessTokenAsync(Token.RefreshToken);
                    accessToken = Token.AccessToken;
                }
                else
                    accessToken = await _accessTokenHelper.GenerateAccessTokenAsync();
                request.Headers.Authorization = new AuthenticationHeaderValue(IdentityServerAuthenticationDefaults.AuthenticationScheme, accessToken);
                response = await base.SendAsync(request, cancellationToken);
            }
            return response;
        }
    }
}
