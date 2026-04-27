using component.common.model.Struct.MyTraining.ApiRoute;

using engine.mytraining.Interface;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using model.mytraining;

using System.Net;

namespace host.mytraining.Controllers
{
    /// <summary>
    /// ValueLists
    /// </summary>
    [Route(ValueListApiRoute.Route.Global)]
    public class ValueListController : BaseController
    {
        #region Properties
        private readonly IValueListEngine _ValueListEngine;
        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="ValueListEngine"></param>
        public ValueListController(IValueListEngine ValueListEngine)
        {
            _ValueListEngine = ValueListEngine;
        }

        #endregion


        /// <summary>
        /// Get all ValueLists
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetValueListResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(ValueListApiRoute.Route.List, Name = ValueListApiRoute.Name.List)]
        [AllowAnonymous]
        public async Task<IActionResult> Get(GetValueListRequestModel model)
        {
            return Ok(await _ValueListEngine.GetAllAsync(model));
        }

        /// <summary>
        /// Get all ValueLists
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetValueListResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(ValueListApiRoute.Route.ListName, Name = ValueListApiRoute.Name.ListName)]
        [AllowAnonymous]
        public async Task<IActionResult> GetByListName(string listName)
        {
            return Ok(await _ValueListEngine.GetAllByListNameAsync(listName));
        }
    }
}
