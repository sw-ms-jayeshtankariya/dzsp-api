using component.caching;
using component.common.model;
using component.exception;
using component.helper.Interface;
using component.logger;

using IdentityModel.Client;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

using System.Net.Http;
using System.Threading.Tasks;

namespace component.helper
{
    public class AccessTokenHelper : IAccessTokenHelper
    {
        private readonly string _accessTokenKey = "access_token";
        private readonly ILogger _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICacheManager _cacheManager;
        private readonly IConfiguration _configuration;
        public AccessTokenHelper(ILogger logger, ICacheManager cacheManager, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _cacheManager = cacheManager;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<string> GetNewAccessTokenAsync()
        {
            var accessToken = string.Empty;
            if (_httpContextAccessor != null && _httpContextAccessor.HttpContext != null)
                accessToken = await _httpContextAccessor?.HttpContext?.GetTokenAsync(_accessTokenKey);

            if (!string.IsNullOrWhiteSpace(accessToken))
                return accessToken;

            var accessTokenCacheKey = "system.accesstoken.cache.key";
            string token = _cacheManager.Get<string>(accessTokenCacheKey);
            if (!string.IsNullOrEmpty(token))
            {
                return token;
            }

            token = await GenerateAccessTokenAsync();

            if (!string.IsNullOrEmpty(accessTokenCacheKey) && !string.IsNullOrEmpty(token))
            {
                _cacheManager.Add(accessTokenCacheKey, token);
            }
            return token;
        }
        public async Task<string> GenerateAccessTokenAsync()
        {
            //var idsAuthentication = _configuration.GetSection(ConfigurationKey.IdsAuthentication).Get<IdsAuthentication>();
            var httpClient = new HttpClient();
            var clientCredentialRequest = new ClientCredentialsTokenRequest()
            {
                //Address = $"{idsAuthentication.AuthorityUrl.ToLower()}/connect/token",
                //ClientId = idsAuthentication.ClientAuthentication.ClientId,
                //ClientSecret = idsAuthentication.ClientAuthentication.ClientSecret
            };
            var tokenResponse = await httpClient.RequestClientCredentialsTokenAsync(clientCredentialRequest);

            if (tokenResponse.IsError)
            {
                await _logger.LogError(tokenResponse.Error);
                throw new UnauthorizedCustomException(tokenResponse.Error);
            }

            return tokenResponse.AccessToken;
        }

        public async Task<TokenResponseModel> RequestAccessTokenAsync(string refreshToken)
        {
            //var idsAuthentication = _configuration.GetSection(ConfigurationKey.IdsAuthentication).Get<IdsAuthentication>();
            using (var httpClient = new HttpClient())
            {
                var _tokenResponse = await httpClient.RequestRefreshTokenAsync(new RefreshTokenRequest()
                {
                    //Address = $"{idsAuthentication.AuthorityUrl.ToLower()}/connect/token",
                    //ClientId = idsAuthentication.ApiAuthentication.ApiName,
                    //ClientSecret = idsAuthentication.ApiAuthentication.ApiSecret,
                    //RefreshToken = refreshToken
                });

                if (_tokenResponse?.IsError == false)
                {
                    return new TokenResponseModel() { AccessToken = _tokenResponse.AccessToken, RefreshToken = _tokenResponse.RefreshToken };
                }
                await _logger.LogError($"Http client request failed with status code : {_tokenResponse.ErrorDescription}");
            }
            return null;
        }
    }
}
