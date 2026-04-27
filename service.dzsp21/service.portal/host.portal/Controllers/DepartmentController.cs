using component.common.model.Struct.EPortal.ApiRoute;

using engine.portal.Interface;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using model.portal;

using System.Net;

namespace host.portal.Controllers
{
    /// <summary>
    /// Department
    /// </summary>
    [Route(DepartmentApiRoute.Route.Global)]
    public class DepartmentController : BaseController
    {
        #region Properties

        private readonly IDepartmentEngine _departmentEngine;

        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="departmentEngine"></param>
        public DepartmentController(IDepartmentEngine departmentEngine)
        {
            _departmentEngine = departmentEngine;
        }

        #endregion

        /// <summary>
        /// Get all department
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetDepartmentResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(DepartmentApiRoute.Route.List, Name = DepartmentApiRoute.Name.List)]
        [AllowAnonymous]
        public async Task<IActionResult> Get([FromBody] GetDepartmentRequestModel model)
        {
            return Ok(await _departmentEngine.GetAllAsync(model));
        }
    }
}
