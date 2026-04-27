using component.common.model.Struct.EPortal.ApiRoute;
using engine.portal.Interface;
using Microsoft.AspNetCore.Mvc;

using model.portal;

using System.Net;
using static component.helper.EnumHelper;

namespace host.portal.Controllers
{
    /// <summary>
    /// AuditLog
    /// </summary>
    [Route(AuditLogApiRoute.Route.Global)]
    public class AuditLogController : BaseController
    {
        #region Properties

        private readonly IAuditLogEngine _auditlogEngine;

        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="auditlogEngine"></param>
        public AuditLogController(IAuditLogEngine auditlogEngine)
        {
            _auditlogEngine = auditlogEngine;
        }

        #endregion

        [ProducesResponseType(typeof(GetAuditLogFilterResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(AuditLogApiRoute.Route.Filter, Name = AuditLogApiRoute.Name.Filter)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.AuditLogs, isView: 1)]
        public async Task<IActionResult> GetFilter()
        {
            return Ok(await _auditlogEngine.GetFilterAsync());
        }

        [ProducesResponseType(typeof(GetAuditLogResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(AuditLogApiRoute.Route.List, Name = AuditLogApiRoute.Name.List)]
        [CustomAuthorize((int)ApplicationEnum.Eportal, (int)ModuleEnum.AuditLogs, isView: 1)]
        public async Task<IActionResult> Get([FromBody] GetAuditLogRequestModel model)
        {
            return Ok(await _auditlogEngine.GetAllAsync(model));
        }

    }
}
