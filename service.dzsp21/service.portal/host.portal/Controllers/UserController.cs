using component.common.model;
using component.common.model.Struct.EPortal.ApiRoute;

using engine.portal.Interface;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using model.portal;

using System.Net;

using static component.helper.EnumHelper;

namespace host.portal.Controllers
{
    /// <summary>
    /// Users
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
        /// GET User Filter
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetUserFilterResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(UserApiRoute.Route.Filter, Name = UserApiRoute.Name.Filter)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.UserManagement, isView: 1)]
        public async Task<IActionResult> GetFilter()
        {
            return Ok(await _userEngine.GetFilterAsync());
        }

        /// <summary>
        /// Get all users
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetUserResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.List, Name = UserApiRoute.Name.List)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.UserManagement, isView: 1)]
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
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.UserManagement, isView: 1)]
        public async Task<IActionResult> GetById(string id)
        {
            return Ok(await _userEngine.GetAsync(id));
        }
        /// <summary>
        /// Add user data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddUserResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.Add, Name = UserApiRoute.Name.Add)]
        [AllowAnonymous]
        public async Task<IActionResult> Post([FromBody] AddUserRequsetModel model)
        {
            return Ok(await _userEngine.AddAsync(model));
        }

        /// <summary>
        /// Updates user data
        /// </summary>
        /// <param name="model"></param>        
        /// <returns></returns>
        [ProducesResponseType(typeof(UpdateUserResponseModel), (int)HttpStatusCode.OK)]
        [HttpPut]
        [Route(UserApiRoute.Route.Update, Name = UserApiRoute.Name.Update)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.UserManagement, isEdit: 1)]
        public async Task<IActionResult> Put([FromBody] UpdateUserRequestModel model)
        {
            return Ok(await _userEngine.UpdateAsync(model));
        }

        /// <summary>
        /// Deletes user data
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpDelete]
        [Route(UserApiRoute.Route.Delete, Name = UserApiRoute.Name.Delete)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.UserManagement, isDelete: 1)]
        public async Task<IActionResult> Delete(string employeeId)
        {
            return Ok(await _userEngine.DeleteAsync(employeeId));
        }

        [ProducesResponseType(typeof(UserRegistrationResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.VerifyRegistration, Name = UserApiRoute.Name.VerifyRegistration)]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyRegistration([FromBody] UserRegistrationRequestModel model)
        {
            return Ok(await _userEngine.VerifyRegistration(model));
        }

        /// <summary>
        /// GET Get User Profile
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ViewUserModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(UserApiRoute.Route.Profile, Name = UserApiRoute.Name.Profile)]
        public async Task<IActionResult> GetUserProfile()
        {
            return Ok(await _userEngine.GetUserProfileAsync());
        }

        /// <summary>
        /// Updates set profile data
        /// </summary>
        /// <param name="model"></param>        
        /// <returns></returns>
        [ProducesResponseType(typeof(UpdateUserProfileResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.Profile, Name = UserApiRoute.Name.Profile)]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserProfileRequestModel model)
        {
            return Ok(await _userEngine.UpdateUserProfileAsync(model));
        }

        /// <summary>
        /// Change user password
        /// </summary>
        /// <param name="model"></param>        
        /// <returns></returns>
        [ProducesResponseType(typeof(ChangePasswordResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.ChangePassword, Name = UserApiRoute.Name.ChangePassword)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestModel model)
        {
            return Ok(await _userEngine.ChangePasswordAsync(model));
        }

        [ProducesResponseType(typeof(ForgotPasswordResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(UserApiRoute.Route.VerifyUser, Name = UserApiRoute.Name.VerifyUser)]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyUser(string id)
        {
            return Ok(await _userEngine.VerifyUser(id));
        }

        [ProducesResponseType(typeof(ForgotPasswordResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.ResetPassword, Name = UserApiRoute.Name.ResetPassword)]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ForgotPasswordRequestModel model)
        {
            return Ok(await _userEngine.ResetPasswordAsync(model));
        }

        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.Logout, Name = UserApiRoute.Name.Logout)]
        [AllowAnonymous]
        public async Task<IActionResult> Logout([FromBody] LogoutModel model)
        {
            return Ok(await _userEngine.LogoutAsync(model));
        }

        [ProducesResponseType(typeof(UserSettingModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.Setting, Name = UserApiRoute.Name.Setting)]
        public async Task<IActionResult> GetUserSettingByTableKey([FromBody] GetUserSettingRequest request)
        {
            return Ok(await _userEngine.GetUserSettingByKey(request));
        }

        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpDelete]
        [Route(UserApiRoute.Route.RemovePkiCertificate, Name = UserApiRoute.Name.RemovePkiCertificate)]
        public async Task<IActionResult> RemovePkiCertificate()
        {
            return Ok(await _userEngine.RemovePkiCertificate());
        }

        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.UpdatePkiCertificate, Name = UserApiRoute.Name.UpdatePkiCertificate)]
        public async Task<IActionResult> UpdatePkiCertificate(UpdatePKIRequestModel request)
        {
            return Ok(await _userEngine.UpdatePkiCertificate(request));
        }

        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(UserApiRoute.Route.VerifyThumbprint, Name = UserApiRoute.Name.VerifyThumbprint)]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyThumbprint(UserRegistrationRequestModel request)
        {
            return Ok(await _userEngine.VerifyThumbprint(request));
        }
    }
}
