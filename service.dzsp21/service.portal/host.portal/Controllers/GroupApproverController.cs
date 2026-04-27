using component.common.model.Struct.EPortal.ApiRoute;
using engine.portal.Interface;

using Microsoft.AspNetCore.Mvc;

using model.portal;
using System.Net;

using static component.helper.EnumHelper;

namespace host.portal.Controllers
{
    /// <summary>
    /// Group of Approvers
    /// </summary>
    [Route(GroupApproverApiRoute.Route.Global)]
    public class GroupApproverController : BaseController
    {
        #region Properties

        private readonly IGroupApproverEngine _groupApproverEngine;

        #endregion
        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="groupApproverEngine"></param>
        public GroupApproverController(IGroupApproverEngine groupApproverEngine)
        {
            _groupApproverEngine = groupApproverEngine;
        }

        #endregion
        /// <summary>
        /// Get all Groups
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetGroupApproverResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(GroupApproverApiRoute.Route.List, Name = GroupApproverApiRoute.Name.List)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.GroupsOfApprovers, isView: 1)]
        public async Task<IActionResult> Get([FromBody] GetGroupApproverRequestModel model)
        {
            return Ok(await _groupApproverEngine.GetAllAsync(model));
        }
        /// <summary>
        /// Get Group By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ViewGroupApproverModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(GroupApproverApiRoute.Route.Edit, Name = GroupApproverApiRoute.Name.Edit)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.GroupsOfApprovers, isView: 1)]
        public async Task<IActionResult> GetById(string id)
        {
            return Ok(await _groupApproverEngine.GetAsync(id));
        }
        /// <summary>
        /// Add Group Approver data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddGroupApproverResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(GroupApproverApiRoute.Route.Add, Name = GroupApproverApiRoute.Name.Add)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.GroupsOfApprovers, isAdd: 1)]
        public async Task<IActionResult> Post([FromBody] AddGroupApproverRequestModel model)
        {
            return Ok(await _groupApproverEngine.AddAsync(model));
        }
        /// <summary>
        /// Updates Group Approver data
        /// </summary>
        /// <param name="model"></param>        
        /// <returns></returns>
        [ProducesResponseType(typeof(UpdateGroupApproverResponseModel), (int)HttpStatusCode.OK)]
        [HttpPut]
        [Route(GroupApproverApiRoute.Route.Update, Name = GroupApproverApiRoute.Name.Update)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.GroupsOfApprovers, isEdit: 1)]
        public async Task<IActionResult> Put([FromBody] UpdateGroupApproverRequestModel model)
        {
            return Ok(await _groupApproverEngine.UpdateAsync(model));
        }
        /// <summary>
        /// Delete Group Approver data
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(UpdateGroupApproverResponseModel), (int)HttpStatusCode.OK)]
        [HttpDelete]
        [Route(GroupApproverApiRoute.Route.Delete, Name = GroupApproverApiRoute.Name.Delete)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.GroupsOfApprovers, isDelete: 1)]
        public async Task<IActionResult> Delete(string id)
        {
            return Ok(await _groupApproverEngine.DeleteAsync(id));
        }

    }
}
