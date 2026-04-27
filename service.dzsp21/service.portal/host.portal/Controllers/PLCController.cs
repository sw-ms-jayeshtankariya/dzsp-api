using component.common.model.Struct.EPortal.ApiRoute;

using engine.portal.Interface;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using model.portal;

using System.Net;

namespace host.portal.Controllers
{
    /// <summary>
    /// PLC
    /// </summary>
    [Route(PLCApiRoute.Route.Global)]
    public class PLCController : BaseController
    {
        #region Properties

        private readonly IPLCEngine _plcEngine;

        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="plcEngine"></param>
        public PLCController(IPLCEngine plcEngine)
        {
            _plcEngine = plcEngine;
        }

        #endregion

        /// <summary>
        /// Get all PLC
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetPLCResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(PLCApiRoute.Route.List, Name = PLCApiRoute.Name.List)]
        [AllowAnonymous]
        public async Task<IActionResult> Get([FromBody] GetPLCRequestModel model)
        {
            return Ok(await _plcEngine.GetAllAsync(model));
        }
    }
}
