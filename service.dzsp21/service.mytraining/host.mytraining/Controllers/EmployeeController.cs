using component.common.model.Struct.MyTraining.ApiRoute;
using engine.mytraining.Interface;
using Microsoft.AspNetCore.Mvc;

using model.mytraining;

using System.Net;

using static component.helper.EnumHelper;

namespace host.mytraining.Controllers
{
    /// <summary>
    /// Schedules
    /// </summary>
    [Route(EmployeeApiRoute.Route.Global)]
    public class EmployeeController : BaseController
    {
        #region Properties

        private readonly IEmployeeEngine _employeeEngine;
        private readonly IRosterEngine _rosterEngine;
        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="employeeEngine"></param>
        public EmployeeController(IEmployeeEngine employeeEngine, IRosterEngine rosterEngine)
        {
            _employeeEngine = employeeEngine;
            _rosterEngine = rosterEngine;
        }

        #endregion

        /// <summary>
        /// GET Employee Filter data
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetEmployeeFilterResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(EmployeeApiRoute.Route.Filter, Name = EmployeeApiRoute.Name.Filter)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.EmployeeRecord, isView: 1)]
        public async Task<IActionResult> GetFilter([FromBody] GetEmployeeFilterModel model)
        {
            return Ok(await _employeeEngine.GetFilterAsync(model));
        }

        /// <summary>
        /// Get all Employees
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetEmployeeResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(EmployeeApiRoute.Route.List, Name = EmployeeApiRoute.Name.List)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.EmployeeRecord, isView: 1)]
        public async Task<IActionResult> Get([FromBody] GetEmployeeRequestModel model)
        {
            return Ok(await _employeeEngine.GetAllAsync(model));
        }


        /// <summary>
        /// GET Employee data
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ViewEmployeeModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(EmployeeApiRoute.Route.Edit, Name = EmployeeApiRoute.Name.Edit)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.EmployeeRecord, isView: 1)]
        public async Task<IActionResult> GetById(string id)
        {
            return Ok(await _employeeEngine.GetByIdAsync(id));
        }

        /// <summary>
        /// GET Employee Current Record Filter data
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetEmployeeCourseFilterResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(EmployeeApiRoute.Route.CurrentRecordFilters, Name = EmployeeApiRoute.Name.CurrentRecordFilters)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.EmployeeRecord, isView: 1)]
        public async Task<IActionResult> GetFilter(string id)
        {
            return Ok(await _employeeEngine.GetCurrentRecordFilterAsync(id));
        }

        /// <summary>
        /// Get all Current Record of Employee
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetEmployeeCourseResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(EmployeeApiRoute.Route.CurrentRecords, Name = EmployeeApiRoute.Name.CurrentRecords)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.EmployeeRecord, isView: 1)]
        public async Task<IActionResult> Get([FromBody] GetEmployeeCourseRequestModel model)
        {
            return Ok(await _employeeEngine.GetAllCurrentRecordsAsync(model));
        }

        /// <summary>
        /// GET Employee Archived Record Filter data
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetEmployeeCourseFilterResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(EmployeeApiRoute.Route.ArchivedRecordFilters, Name = EmployeeApiRoute.Name.ArchivedRecordFilters)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.EmployeeRecord, isView: 1)]
        public async Task<IActionResult> GetArchivedFilter(string id)
        {
            return Ok(await _employeeEngine.GetArchivedRecordFilterAsync(id));
        }

        /// <summary>
        /// Get all Archived Record of Employee
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetEmployeeCourseResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(EmployeeApiRoute.Route.ArchivedRecords, Name = EmployeeApiRoute.Name.ArchivedRecords)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.EmployeeRecord, isView: 1)]
        public async Task<IActionResult> GetArchivedRecords([FromBody] GetEmployeeCourseRequestModel model)
        {
            return Ok(await _employeeEngine.GetAllArchivedAsync(model));
        }

        /// <summary>
        /// Get all Training Schedule Record of Employee
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetEmployeeScheduleResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(EmployeeApiRoute.Route.ScheduleRecords, Name = EmployeeApiRoute.Name.ScheduleRecords)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.EmployeeRecord, isView: 1)]
        public async Task<IActionResult> GetScheduleRecords([FromBody] GetEmployeeScheduleRequestModel model)
        {
            return Ok(await _employeeEngine.GetAllScheduleAsync(model));
        }

        /// <summary>
        /// Deletes Current/Archived Record data
        /// </summary>
        /// <param name="courseEmployeeId"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpDelete]
        [Route(EmployeeApiRoute.Route.DeleteRecord, Name = EmployeeApiRoute.Name.DeleteRecord)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.EmployeeRecord, isDelete: 1)]
        public async Task<IActionResult> Delete(string courseEmployeeId, int type)
        {
            return Ok(await _employeeEngine.DeleteAsync(courseEmployeeId, type));
        }
        /// <summary>
        /// Download Course Certificate File data
        /// </summary>
        /// <param name="courseEmployeeId"></param>
        /// <param name="fileId"></param>
        /// <param name="fileName"></param>
        /// <param name="uniqueName"></param>
        /// <param name="filePath"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpGet, DisableRequestSizeLimit]
        [Route(EmployeeApiRoute.Route.DownloadFile, Name = EmployeeApiRoute.Name.DownloadFile)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.EmployeeRecord, isView: 1)]
        public async Task<IActionResult> DownloadFile(string courseEmployeeId, string fileId, string fileName, string uniqueName, string filePath, int type)
        {
            FileInfoModel model = new()
            {
                FileId = fileId,
                FileName = fileName,
                UniqueName = uniqueName,
                //FileType = fileType,
                //ReferenceName = plcName
            };

            var response = await _employeeEngine.DownloadFile(model, filePath, courseEmployeeId, type);

            var fileNameExt = Path.GetExtension(fileName);
            var uniqueNameExt = Path.GetExtension(uniqueName);

            var downloadFileName = !string.IsNullOrEmpty(fileNameExt) && fileNameExt.ToLower() == uniqueNameExt.ToLower() ? fileName : (fileName + uniqueNameExt);
            return File(response.FileBytes, "application/octet-stream", downloadFileName);
        }

        /// <summary>
        /// Update Employee Course data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddUpdateCourseEmployeeResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(EmployeeApiRoute.Route.UploadCertificate, Name = EmployeeApiRoute.Name.UploadCertificate)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.EmployeeRecord, isAdd: 1, isEdit: 1)]
        public async Task<IActionResult> UpdateCourseEmployee([FromBody] AddUpdateCourseEmployeeRequestModel model)
        {
            return Ok(await _employeeEngine.AddUpdateCourseEmployeeAsync(model, null, false));
        }

    }
}
