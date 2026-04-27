using component.common.model.Struct.MyTraining.ApiRoute;

using engine.mytraining.Interface;
using Microsoft.AspNetCore.Mvc;

using model.mytraining;

using System.Net;
using static component.helper.EnumHelper;

namespace host.mytraining.Controllers
{
    /// <summary>
    /// Providers
    /// </summary>
    [Route(ProviderApiRoute.Route.Global)]
    public class ProviderController : BaseController
    {
        #region Properties

        private readonly IProviderEngine _providerEngine;

        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="providerEngine"></param>
        public ProviderController(IProviderEngine providerEngine)
        {
            _providerEngine = providerEngine;
        }

        #endregion

        /// <summary>
        /// GET Provider Filter data
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetProviderFilterResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(ProviderApiRoute.Route.Filter, Name = ProviderApiRoute.Name.Filter)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ProviderManagement, isView: 1)]
        public async Task<IActionResult> GetFilter()
        {
            return Ok(await _providerEngine.GetFilterAsync());
        }

        /// <summary>
        /// Get all Providers
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetProviderResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(ProviderApiRoute.Route.List, Name = ProviderApiRoute.Name.List)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ProviderManagement, isView: 1)]
        public async Task<IActionResult> Get([FromBody] GetProviderRequestModel model)
        {
            return Ok(await _providerEngine.GetAllAsync(model));
        }

        /// <summary>
        /// GET Provider data
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ViewProviderModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(ProviderApiRoute.Route.Edit, Name = ProviderApiRoute.Name.Edit)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, new[] { (int)ModuleEnum.CourseManagement, (int)ModuleEnum.ProviderManagement }, isView: 1)]
        public async Task<IActionResult> GetById(string id)
        {
            return Ok(await _providerEngine.GetAsync(id));
        }
        /// <summary>
        /// Add Provider data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddUpdateProviderResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(ProviderApiRoute.Route.Add, Name = ProviderApiRoute.Name.Add)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ProviderManagement, isAdd: 1)]
        public async Task<IActionResult> Post([FromBody] AddUpdateProviderRequestModel model)
        {
            return Ok(await _providerEngine.AddAsync(model));
        }

        /// <summary>
        /// Updates Provider data
        /// </summary>
        /// <param name="model"></param>        
        /// <returns></returns>
        [ProducesResponseType(typeof(AddUpdateProviderResponseModel), (int)HttpStatusCode.OK)]
        [HttpPut]
        [Route(ProviderApiRoute.Route.Update, Name = ProviderApiRoute.Name.Update)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ProviderManagement, isEdit: 1)]
        public async Task<IActionResult> Put([FromBody] AddUpdateProviderRequestModel model)
        {
            return Ok(await _providerEngine.UpdateAsync(model));
        }

        /// <summary>
        /// Deletes Provider data
        /// </summary>
        /// <param name="providerId"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpDelete]
        [Route(ProviderApiRoute.Route.Delete, Name = ProviderApiRoute.Name.Delete)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ProviderManagement, isDelete: 1)]
        public async Task<IActionResult> Delete(string providerId)
        {
            return Ok(await _providerEngine.DeleteAsync(providerId));
        }


        /// <summary>
        /// GET All Provider Employee data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetProviderEmployeeResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(ProviderApiRoute.Route.Employees, Name = ProviderApiRoute.Name.Employees)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ProviderManagement, isView: 1)]
        public async Task<IActionResult> GetEmployees([FromBody] GetProviderEmployeeRequestModel model)
        {
            return Ok(await _providerEngine.GetAllEmployeeAsync(model));
        }

        /// <summary>
        ///  GET Employee data
        /// </summary>
        /// <param name="providerId"></param>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ViewProviderEmployeeModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(ProviderApiRoute.Route.Employee, Name = ProviderApiRoute.Name.Employee)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ProviderManagement, isView: 1)]
        public async Task<IActionResult> GetEmployee(string providerId, string employeeId)
        {
            return Ok(await _providerEngine.GetEmployeeAsync(providerId, employeeId));
        }

        /// <summary>
        /// Add Provider Employee data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddProviderEmployeeResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(ProviderApiRoute.Route.Employee, Name = ProviderApiRoute.Name.Employee)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ProviderManagement, isAdd: 1)]
        public async Task<IActionResult> AddEmployee([FromBody] AddProviderEmployeeRequestModel model)
        {
            return Ok(await _providerEngine.AddEmployeeAsync(model));
        }

        /// <summary>
        /// Delete Provider Employee data
        /// </summary>
        /// <param name="providerEmployeeId"></param>        
        /// <returns></returns>
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpDelete]
        [Route(ProviderApiRoute.Route.Employee, Name = ProviderApiRoute.Name.Employee)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ProviderManagement, isDelete: 1)]
        public async Task<IActionResult> DeleteEmployee(string providerEmployeeId)
        {
            return Ok(await _providerEngine.DeleteEmployeeAsync(providerEmployeeId));
        }
    }
}
