using component.common.model.Struct.EPortal.ApiRoute;
using engine.portal.Interface;

using Microsoft.AspNetCore.Mvc;

using model.portal;

using System.Net;

using static component.helper.EnumHelper;

namespace host.portal.Controllers
{
    /// <summary>
    /// FormEngine
    /// </summary>
    [Route(FormEngineApiRoute.Route.Global)]
    public class FormEngineController : BaseController
    {
        #region Properties

        private readonly IFormEngine _formEngine;

        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="formEngine"></param>
        public FormEngineController(IFormEngine formEngine)
        {
            _formEngine = formEngine;
        }
        #endregion
        [ProducesResponseType(typeof(GetFormEngineResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(FormEngineApiRoute.Route.List, Name = FormEngineApiRoute.Name.List)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.FormEngine, isView: 1)]
        public async Task<IActionResult> Get([FromBody] GetFormEngineRequestModel model)
        {
            return Ok(await _formEngine.GetAllAsync(model));
        }

        [ProducesResponseType(typeof(ViewFormEngineModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(FormEngineApiRoute.Route.Edit, Name = FormEngineApiRoute.Name.Edit)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.FormEngine, isView: 1)]
        public async Task<IActionResult> GetFormDetailById(string id)
        {
            return Ok(await _formEngine.GetFormDetailById(id));
        }

        [ProducesResponseType(typeof(ViewFormContentModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(FormEngineApiRoute.Route.Content, Name = FormEngineApiRoute.Name.Content)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.FormEngine, isView: 1)]
        public async Task<IActionResult> GetFormContentById(string id)
        {
            return Ok(await _formEngine.GetFormContentById(id));
        }

        [ProducesResponseType(typeof(ViewFormApproversModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(FormEngineApiRoute.Route.Approvers, Name = FormEngineApiRoute.Name.Approvers)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.FormEngine, isView: 1)]
        public async Task<IActionResult> GetFormApproversById(string id)
        {
            return Ok(await _formEngine.GetFormApproversById(id));
        }

        /// <summary>
        /// Add Form Detail
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddUpdateFormDetailResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(FormEngineApiRoute.Route.AddDetail, Name = FormEngineApiRoute.Name.AddDetail)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.FormEngine, isAdd: 1, isEdit: 1)]
        public async Task<IActionResult> Post([FromBody] AddUpdateFormDetailRequestModel model)
        {
            return Ok(await _formEngine.UpsertFormDetails(model));
        }

        /// <summary>
        /// Add Form Content
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddUpdateFormContentResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(FormEngineApiRoute.Route.AddContent, Name = FormEngineApiRoute.Name.AddContent)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.FormEngine, isAdd: 1, isEdit: 1)]
        public async Task<IActionResult> Post([FromBody] AddUpdateFormContentRequestModel model)
        {
            return Ok(await _formEngine.UpsertFormContent(model));
        }


        /// <summary>
        /// Add Form Approver data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddUpdateFormApproversResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(FormEngineApiRoute.Route.AddApprovers, Name = FormEngineApiRoute.Name.AddApprovers)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.FormEngine, isAdd: 1, isEdit: 1)]
        public async Task<IActionResult> Post([FromBody] AddUpdateFormApproversRequestModel model)
        {
            return Ok(await _formEngine.UpsertFormApprovers(model));
        }
    }
}
