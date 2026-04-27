using component.common.model;
using component.common.model.Struct.EPortal.ApiRoute;
using engine.mytraining.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using System.Net;
using static component.helper.EnumHelper;

namespace host.mytraining.Controllers
{
    /// <summary>
    /// Login
    /// </summary>
    [Route(UserApiRoute.Route.Global)]
    public class UserController : BaseController
    {
        #region Properties

        private readonly IUserEngine _userEngine;
        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="userEngine"></param>
        public UserController(IUserEngine userEngine)
        {
            _userEngine = userEngine;
        }

        #endregion

        /// <summary>
        /// Get all users
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetUserResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.List, Name = UserApiRoute.Name.List)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ProviderManagement, isView: 1)]
        public async Task<IActionResult> Get([FromBody] GetUserRequestModel model)
        {
            return Ok(await _userEngine.GetAllAsync(model));
        }

        /// <summary>
        /// GET user data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ViewUserModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(UserApiRoute.Route.Edit, Name = UserApiRoute.Name.Edit)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ProviderManagement, isView: 1)]
        public async Task<IActionResult> GetById(string id)
        {
            return Ok(await _userEngine.GetAsync(id));
        }

        /// <summary>
        /// Authenticate user and get permissions
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(AuthenticationResult), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.Authenticate, Name = UserApiRoute.Name.Authenticate)]
        public async Task<IActionResult> Post()
        {
            return Ok(await _userEngine.AuthenticateAsync());
        }

        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.Logout, Name = UserApiRoute.Name.Logout)]
        [AllowAnonymous]
        public async Task<IActionResult> Logout([FromBody] LogoutModel model)
        {
            return Ok(await _userEngine.LogoutAsync(model));
        }
    }
}
