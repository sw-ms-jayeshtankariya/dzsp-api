using component.common.model.Struct.MyTraining.ApiRoute;

using engine.mytraining.Interface;
using Microsoft.AspNetCore.Mvc;

using model.mytraining;

using System.Net;
using static component.helper.EnumHelper;

namespace host.mytraining.Controllers
{
    /// <summary>
    /// Rosters
    /// </summary>
    [Route(RosterApiRoute.Route.Global)]
    public class RosterController : BaseController
    {
        #region Properties

        private readonly IRosterEngine _rosterEngine;
        private readonly IEmployeeEngine _employeeEngine;
        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="rosterEngine"></param>
        /// <param name="materialEngine"></param>
        public RosterController(IRosterEngine rosterEngine, IEmployeeEngine employeeEngine)
        {
            _rosterEngine = rosterEngine;
            _employeeEngine = employeeEngine;
        }

        #endregion

        /// <summary>
        /// Get Roster Filter Data
        /// </summary>
        /// <param name="scheduleId"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetRosterFilterResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(RosterApiRoute.Route.Filter, Name = RosterApiRoute.Name.Filter)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.RosterManagement, isView: 1)]
        public async Task<IActionResult> GetFilter(string scheduleId)
        {
            return Ok(await _rosterEngine.GetFilterAsync(scheduleId));
        }

        /// <summary>
        /// Get all Rosters
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetRosterResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(RosterApiRoute.Route.List, Name = RosterApiRoute.Name.List)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.RosterManagement, isView: 1)]
        public async Task<IActionResult> Get([FromBody] GetRosterRequestModel model)
        {
            return Ok(await _rosterEngine.GetAllAsync(model));
        }

        /// <summary>
        /// GET Roster data
        /// </summary>
        /// <param name="RosterId"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ViewRosterModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(RosterApiRoute.Route.Edit, Name = RosterApiRoute.Name.Edit)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.RosterManagement, isView: 1)]
        public async Task<IActionResult> GetById(string rosterId)
        {
            return Ok(await _rosterEngine.GetAsync(rosterId));
        }
        /// <summary>
        /// Add Roster data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(RosterResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(RosterApiRoute.Route.Add, Name = RosterApiRoute.Name.Add)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.RosterManagement, isAdd: 1)]
        public async Task<IActionResult> Post([FromBody] AddUpdateRosterRequestModel model)
        {
            return Ok(await _rosterEngine.AddAsync(model));
        }

        /// <summary>
        /// Export Roster data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(RosterApiRoute.Route.Export, Name = RosterApiRoute.Name.Export)]
        public async Task<IActionResult> Export([FromBody] GetRosterRequestModel model)
        {
            return Ok(await _rosterEngine.ExportAsync(model));
        }

        /// <summary>
        /// Updates Roster Status
        /// </summary>
        /// <param name="model"></param>        
        /// <returns></returns>
        [ProducesResponseType(typeof(RosterResponseModel), (int)HttpStatusCode.OK)]
        [HttpPut]
        [Route(RosterApiRoute.Route.UpdateStatus, Name = RosterApiRoute.Name.UpdateStatus)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.RosterManagement, isEdit: 1)]
        public async Task<IActionResult> UpdateStatus([FromBody] AddUpdateRosterRequestModel model)
        {
            return Ok(await _rosterEngine.UpdateStatusAsync(model));
        }

        /// <summary>
        /// Deletes Roster data
        /// </summary>
        /// <param name="model"></param>        
        /// <returns></returns>
        [ProducesResponseType(typeof(RosterResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(RosterApiRoute.Route.Delete, Name = RosterApiRoute.Name.Delete)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.RosterManagement, isDelete: 1)]
        public async Task<IActionResult> Delete([FromBody] DeleteRosterRequestModel model)
        {
            return Ok(await _rosterEngine.DeleteAsync(model));
        }

        /// <summary>
        /// Get All Employees for Roster
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetRosterEmployeeResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(RosterApiRoute.Route.Employees, Name = RosterApiRoute.Name.Employees)]
        public async Task<IActionResult> GetEmployees([FromBody] GetRosterEmployeeRequestModel model)
        {
            return Ok(await _rosterEngine.GetAllEmployeeAsync(model));
        }



        /// <summary>
        /// Update Course Employee data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddUpdateCourseEmployeeResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(RosterApiRoute.Route.UploadCertificate, Name = RosterApiRoute.Name.UploadCertificate)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.RosterManagement, isAdd: 1)]
        public async Task<IActionResult> UpdateCourseEmployee([FromBody] AddUpdateCourseEmployeeRequestModel model)
        {
            return Ok(await _employeeEngine.AddUpdateCourseEmployeeAsync(model, null, false));
        }

        /// <summary>
        /// Deletes Course Certificate File data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(RosterApiRoute.Route.DeleteCertificate, Name = RosterApiRoute.Name.DeleteCertificate)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.RosterManagement, isEdit: 1)]
        public async Task<IActionResult> DeleteCertificate([FromBody] RosterCertificateRequestModel model)
        {
            return Ok(await _rosterEngine.DeleteCertificateAsync(model));
        }

        /// <summary>
        /// Download Course Certificate File data
        /// </summary>
        /// <param name="courseEmployeeId"></param>
        /// <param name="fileId"></param>
        /// <param name="fileName"></param>
        /// <param name="uniqueName"></param>
        /// <returns></returns>
        [HttpGet, DisableRequestSizeLimit]
        [Route(RosterApiRoute.Route.DownloadCertificate, Name = RosterApiRoute.Name.DownloadCertificate)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.RosterManagement, isView: 1)]
        public async Task<IActionResult> DownloadCertificate(string courseEmployeeId, string courseId, string employeeId, string scheduleId, string rosterId, string employeeName)
        {
            RosterCertificateRequestModel model = new RosterCertificateRequestModel()
            {
                CourseEmployeeId = courseEmployeeId,
                CourseId = courseId,
                EmployeeId = employeeId,
                ScheduleId = scheduleId,
                RosterId = rosterId,
                EmployeeName = employeeName
            };

            var response = await _rosterEngine.DownloadFile(model);

            var fileName = response.FileInfo.FileName;
            var uniqueName = response.FileInfo.UniqueName;

            var fileNameExt = Path.GetExtension(fileName);
            var uniqueNameExt = Path.GetExtension(uniqueName);

            var downloadFileName = !string.IsNullOrEmpty(fileNameExt) && fileNameExt.ToLower() == uniqueNameExt.ToLower() ? fileName : (fileName + uniqueNameExt);
            return File(response.FileBytes, "application/octet-stream", downloadFileName);
        }
    }
}
