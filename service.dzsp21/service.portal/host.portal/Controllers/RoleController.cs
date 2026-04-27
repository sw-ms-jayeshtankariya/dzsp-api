using component.common.model;
using component.common.model.Struct.EPortal.ApiRoute;

using engine.portal.Interface;

using Microsoft.AspNetCore.Mvc;

using model.portal;

using System.Net;
using static component.helper.EnumHelper;

namespace host.portal.Controllers
{
    /// <summary>
    /// Role
    /// </summary>
    [Route(RoleApiRoute.Route.Global)]
    public class RoleController : BaseController
    {
        #region Properties

        private readonly IRoleEngine _roleEngine;

        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="roleEngine"></param>
        public RoleController(IRoleEngine roleEngine)
        {
            _roleEngine = roleEngine;
        }

        #endregion

        /// <summary>
        /// Get all Roles
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetRoleResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(RoleApiRoute.Route.List, Name = RoleApiRoute.Name.List)]

        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.RoleManagement, isView: 1)]
        public async Task<IActionResult> Get([FromBody] GetRoleRequestModel model)
        {
            return Ok(await _roleEngine.GetAllAsync(model));
        }

        [ProducesResponseType(typeof(ViewUserModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(RoleApiRoute.Route.Edit, Name = RoleApiRoute.Name.Edit)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.RoleManagement, isView: 1)]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _roleEngine.GetAsync(id));
        }
        /// <summary>
        /// Add Role data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddRoleResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(RoleApiRoute.Route.Add, Name = RoleApiRoute.Name.Add)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.RoleManagement, isAdd: 1)]
        public async Task<IActionResult> Post([FromBody] AddRoleRequestModel model)
        {
            return Ok(await _roleEngine.AddAsync(model));
        }

        /// <summary>
        /// Updates Role data
        /// </summary>
        /// <param name="model"></param>        
        /// <returns></returns>
        [ProducesResponseType(typeof(UpdateRoleResponseModel), (int)HttpStatusCode.OK)]
        [HttpPut]
        [Route(RoleApiRoute.Route.Update, Name = RoleApiRoute.Name.Update)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.RoleManagement, isEdit: 1)]
        public async Task<IActionResult> Put([FromBody] UpdateRoleRequestModel model)
        {
            return Ok(await _roleEngine.UpdateAsync(model));
        }
        /// <summary>
        /// Delete Role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(UpdateRoleResponseModel), (int)HttpStatusCode.OK)]
        [HttpDelete]
        [Route(RoleApiRoute.Route.Delete, Name = RoleApiRoute.Name.Delete)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.RoleManagement, isDelete: 1)]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _roleEngine.DeleteAsync(id));
        }

        /// <summary>
        /// Verify Role Assigned to Users
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetAssignedUserResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(RoleApiRoute.Route.RoleId, Name = RoleApiRoute.Name.VerifyUsers)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.RoleManagement, isEdit: 1, isView: 1)]
        public async Task<IActionResult> GetAssignedUsersToRoleCount(int roleId)
        {
            return Ok(await _roleEngine.GetAssignedUserCount(roleId));
        }

        /// <summary>
        /// Get Role Modules base on App Id
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetAssignedUserResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(RoleApiRoute.Route.RoleModules, Name = RoleApiRoute.Name.RoleModules)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.RoleManagement, isView: 1)]
        public async Task<IActionResult> GetRoleModules(int appId)
        {
            return Ok(await _roleEngine.GetRoleModulesAsync(appId));
        }

        /// <summary>
        /// Get Application data
        /// </summary>
        /// <param name="model"></param>        
        /// <returns></returns>
        [ProducesResponseType(typeof(GetApplicationResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(RoleApiRoute.Route.Application, Name = RoleApiRoute.Name.Application)]
        public async Task<IActionResult> GetAllApplication()
        {
            return Ok(await _roleEngine.GetAllApplication());
        }


    }
}
