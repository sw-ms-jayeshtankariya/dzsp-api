using component.common.model;
using component.common.model.Struct.EPortal.ApiRoute;

using engine.portal.Interface;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace host.portal.Controllers
{
    /// <summary>
    /// Login
    /// </summary>
    [Route(UserApiRoute.Route.Global)]
    public class LoginController : BaseController
    {
        #region Properties

        private readonly IUserEngine _userEngine;
        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="userEngine"></param>
        public LoginController(IUserEngine userEngine)
        {
            _userEngine = userEngine;
        }

        #endregion

        /// <summary>
        /// Get Login 
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(AuthenticationResult), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(UserApiRoute.Route.Login, Name = UserApiRoute.Name.Login)]
        [AllowAnonymous]
        public async Task<IActionResult> Get()
        {
            X509Certificate2? certificate2 = null;
            return Ok(await _userEngine.LoginAsync(certificate2));
        }

        /// <summary>
        /// Login user
        /// </summary>
        /// <param name="loginModel"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AuthenticationResult), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.Login, Name = UserApiRoute.Name.Login)]
        [AllowAnonymous]
        public async Task<IActionResult> Post([FromBody] LoginModel loginModel)
        {
            return Ok(await _userEngine.LoginAsync(loginModel));
        }

        /// <summary>
        /// Refresh token
        /// </summary>
        /// <param name="refreshTokenModel"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(Guid), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.RefreshToken, Name = UserApiRoute.Name.RefreshToken)]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenModel refreshTokenModel)
        {
            return Ok(await _userEngine.RefreshTokenAsync(refreshTokenModel));
        }


    }
}
