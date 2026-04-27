using component.common.model.Struct.MyTraining.ApiRoute;

using engine.mytraining.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using model.mytraining;

using System.Net;
using static component.helper.EnumHelper;

namespace host.mytraining.Controllers
{
    /// <summary>
    /// Schedules
    /// </summary>
    [Route(ScheduleApiRoute.Route.Global)]
    public class ScheduleController : BaseController
    {
        #region Properties

        private readonly IScheduleEngine _scheduleEngine;
        private readonly IEmployeeEngine _employeeEngine;
        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="scheduleEngine"></param>
        public ScheduleController(IScheduleEngine scheduleEngine, IEmployeeEngine employeeEngine)
        {
            _scheduleEngine = scheduleEngine;
            _employeeEngine = employeeEngine;
        }

        #endregion

        /// <summary>
        /// GET Schedule Filter data
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetScheduleFilterResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(ScheduleApiRoute.Route.Filter, Name = ScheduleApiRoute.Name.Filter)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ScheduleManagement, isView: 1)]
        public async Task<IActionResult> GetFilter()
        {
            return Ok(await _scheduleEngine.GetFilterAsync());
        }

        /// <summary>
        /// Get all Schedules
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetScheduleResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(ScheduleApiRoute.Route.List, Name = ScheduleApiRoute.Name.List)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ScheduleManagement, isView: 1)]
        public async Task<IActionResult> Get([FromBody] GetScheduleRequestModel model)
        {
            return Ok(await _scheduleEngine.GetAllAsync(model));
        }

        /// <summary>
        /// Get schedule by id
        /// </summary>
        /// <param name="scheduleId"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ViewScheduleModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(ScheduleApiRoute.Route.Edit, Name = ScheduleApiRoute.Name.Edit)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ScheduleManagement, isView: 1)]
        public async Task<IActionResult> GetById(string scheduleId)
        {
            return Ok(await _scheduleEngine.GetAsync(scheduleId));
        }

        /// <summary>
        /// Add Schedule data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddUpdateScheduleResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(ScheduleApiRoute.Route.Add, Name = ScheduleApiRoute.Name.Add)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ScheduleManagement, isAdd: 1)]
        public async Task<IActionResult> Post([FromBody] AddUpdateScheduleRequestModel model)
        {
            return Ok(await _scheduleEngine.AddAsync(model));
        }

        /// <summary>
        /// Updates Schedule data
        /// </summary>
        /// <param name="model"></param>        
        /// <returns></returns>
        [ProducesResponseType(typeof(AddUpdateScheduleResponseModel), (int)HttpStatusCode.OK)]
        [HttpPut]
        [Route(ScheduleApiRoute.Route.Update, Name = ScheduleApiRoute.Name.Update)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ScheduleManagement, isEdit: 1)]
        public async Task<IActionResult> Put([FromBody] AddUpdateScheduleRequestModel model)
        {
            return Ok(await _scheduleEngine.UpdateAsync(model));
        }

        /// <summary>
        /// Deletes Schedule data
        /// </summary>
        /// <param name="scheduleId"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpDelete]
        [Route(ScheduleApiRoute.Route.Delete, Name = ScheduleApiRoute.Name.Delete)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ScheduleManagement, isDelete: 1)]
        public async Task<IActionResult> Delete(string scheduleId)
        {
            return Ok(await _scheduleEngine.DeleteAsync(scheduleId));
        }

        [HttpGet, DisableRequestSizeLimit]
        [Route(ScheduleApiRoute.Route.DownloadFile, Name = ScheduleApiRoute.Name.DownloadFile)]
        public async Task<IActionResult> DownloadFile(string scheduleId, string fileName, string uniqueName, string fileType, string courseName)
        {
            FileInfoModel model = new FileInfoModel()
            {
                FileId = scheduleId,
                FileName = fileName,
                UniqueName = uniqueName,
                FileType = fileType,
                ReferenceName = courseName
            };
            var response = await _scheduleEngine.DownloadFile(model);
            var fileNameExt = Path.GetExtension(model.FileName);
            var uniqueNameExt = Path.GetExtension(model.UniqueName);

            var downloadFileName = !string.IsNullOrEmpty(fileNameExt) && fileNameExt.ToLower() == uniqueNameExt.ToLower() ? model.FileName : (model.FileName + uniqueNameExt);
            return File(response.FileBytes, "application/octet-stream", downloadFileName);
        }

        /// <summary>
        /// Add Schedule data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(GenerateCertificateResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(ScheduleApiRoute.Route.GenerateCertificate, Name = ScheduleApiRoute.Name.GenerateCertificate)]
        //[CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.ScheduleManagement, isAdmin: true)]
        [AllowAnonymous]
        public async Task<IActionResult> GenerateCertificate([FromBody] GenerateCertificateRequestModel model)
        {
            return Ok(await _employeeEngine.GenerateCertificate(model));
        }
    }
}
