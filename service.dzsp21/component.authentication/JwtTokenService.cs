
using component.common.model;
using component.common.model.Struct;
using component.exception;
using component.helper.Interface;

using Microsoft.IdentityModel.Tokens;

using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace component.authentication
{
    public class JwtTokenService : ITokenService
    {
        private readonly AppSettings _appSettings;
        private readonly ICryptographyHelper _cryptographyHelper;
        public JwtTokenService(AppSettings appSettings, ICryptographyHelper cryptographyHelper)
        {
            _appSettings = appSettings;
            _cryptographyHelper = cryptographyHelper;
        }
        public AuthenticationResult GenerateToken(UserModel userModel, List<ApplicationModel> applications = null)
        {
            IEnumerable<Claim> claims = new[] {
                        new Claim(ClaimType.EmployeeId, userModel.EmployeeId),
                        new Claim(ClaimTypes.Name,userModel.EmployeeId),
                        new Claim(ClaimTypes.Email, userModel.PrimaryEmail),
                        new Claim(ClaimType.FirstName, userModel.FirstName),
                        new Claim(ClaimType.LastName, userModel.LastName),
                        new Claim(ClaimType.PrimaryEmail, userModel.PrimaryEmail),
                        new Claim(ClaimType.SecondaryEmail, userModel.SecondaryEmail),
                        //new Claim(ClaimType.Applications, userModel.Applications.Any() ? JsonConvert.SerializeObject(userModel.Applications) : "[]"),
                        new Claim(ClaimType.NotifyChangePassword,JsonConvert.SerializeObject(userModel.NotifyChangePassword)),
                        new Claim(ClaimType.IsPasswordExpired,JsonConvert.SerializeObject(userModel.IsPasswordExpired)),
                        new Claim(ClaimType.PasswordReminderDays,userModel.PasswordReminderDays.ToString() ),
                        new Claim(ClaimType.IsPKILogin,JsonConvert.SerializeObject(userModel.IsPKILogin)),
                        new Claim(JwtRegisteredClaimNames.Sub, userModel.EmployeeId),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                    };

            return new AuthenticationResult()
            {
                AccessToken = GenerateAccessToken(claims),
                RefreshToken = GenerateRefreshToken(userModel),
                ExpiresOn = DateTime.UtcNow.AddMinutes(_appSettings.JWTSettigns.TimeOutMin),
                Applications = applications ?? new List<ApplicationModel>() //userModel.Applications
            };
        }

        public AuthenticationResult GenerateToken(string refreshToken, string accessToken)
        {
            var principal = GetPrincipalFromExpiredToken(accessToken);
            var username = principal.Identity.Name;
            if (username != null)
            {
                string decryptString = _cryptographyHelper.Decrypt(Encoding.UTF8.GetString(Convert.FromBase64String(refreshToken)), _appSettings.CryptoKey);
                UserModel userModel = JsonConvert.DeserializeObject<UserModel>(decryptString);
                if (userModel != null && userModel.EmployeeId == username)
                {
                    var newAccessToken = GenerateAccessToken(principal.Claims);
                    var newRefreshToken = GenerateRefreshToken(userModel);
                    return new AuthenticationResult()
                    {
                        AccessToken = newAccessToken,
                        RefreshToken = newRefreshToken,
                        ExpiresOn = DateTime.UtcNow.AddMinutes(_appSettings.JWTSettigns.TimeOutMin)
                    };
                }
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND);
            }
            throw new SecurityTokenException("InvalidTokenRequest");
        }

        private string GenerateAccessToken(IEnumerable<Claim> claims)
        {
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_appSettings.JWTSettigns.SigningKey));
            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var tokeOptions = new JwtSecurityToken(
                issuer: _appSettings.JWTSettigns.HostName,
                audience: _appSettings.JWTSettigns.HostName,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_appSettings.JWTSettigns.TimeOutMin),
                signingCredentials: signinCredentials

            );

            return new JwtSecurityTokenHandler().WriteToken(tokeOptions);
        }

        private string GenerateRefreshToken(UserModel userModel)
        {
            string JSONresult = JsonConvert.SerializeObject(userModel);
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(_cryptographyHelper.Encrypt(JSONresult, _appSettings.CryptoKey)));
        }

        public string GetRefreshTokenData(string refreshToken)
        {
            var bytArray = Convert.FromBase64String(refreshToken);
            string str_byte = Encoding.UTF8.GetString(bytArray);
            string dec_values = _cryptographyHelper.Decrypt(str_byte, _appSettings.CryptoKey);
            return dec_values;
        }

        public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false, //you might want to validate the audience and issuer depending on your use case
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_appSettings.JWTSettigns.SigningKey)),
                ValidateLifetime = false //here we are saying that we don't care about the token's expiration date                
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            SecurityToken securityToken;
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out securityToken);
            var jwtSecurityToken = securityToken as JwtSecurityToken;
            if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                throw new SecurityTokenException("Invalid token");

            return principal;

        }
    }
}
