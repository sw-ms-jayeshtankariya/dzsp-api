using component.common.model.Struct.EPortal.ApiRoute;

using engine.portal.Interface;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using model.portal;

using System.Net;

namespace host.portal.Controllers
{
    /// <summary>
    /// Annex
    /// </summary>
    [Route(AnnexApiRoute.Route.Global)]
    public class AnnexController : BaseController
    {
        #region Properties

        private readonly IAnnexEngine _annexEngine;

        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="annexEngine"></param>
        public AnnexController(IAnnexEngine annexEngine) : base()
        {
            _annexEngine = annexEngine;
        }

        #endregion

        /// <summary>
        /// Get all annex
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetAnnexResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(AnnexApiRoute.Route.List, Name = AnnexApiRoute.Name.List)]
        [AllowAnonymous]
        public async Task<IActionResult> Get([FromBody] GetAnnexRequestModel model)
        {
            return Ok(await _annexEngine.GetAllAsync(model));
        }
    }
}
