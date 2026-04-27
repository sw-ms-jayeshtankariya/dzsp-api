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
            X509Certificate2? certificate2 = await GetClientCertificate();

            return Ok(await _userEngine.LoginAsync(certificate2));
        }

        /// <summary>
        /// Get Login 
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(PKICertificateInfo), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(UserApiRoute.Route.GetPKICertificateInfo, Name = UserApiRoute.Name.GetPKICertificateInfo)]
        [AllowAnonymous]
        public async Task<IActionResult> GetPKICertificateInfo()
        {
            X509Certificate2? certificate2 = await GetClientCertificate();

            return Ok(await _userEngine.GetPKICertificateInfoAsync(certificate2));
        }

        private async Task<X509Certificate2?> GetClientCertificate()
        {
            X509Certificate2? certificate2 = null;
            try
            {
                certificate2 = HttpContext.Connection.ClientCertificate;
                if (certificate2 == null)
                {
                    certificate2 = await HttpContext.Connection.GetClientCertificateAsync();
                }
            }
            catch { }
            return certificate2;
        }
    }
}
