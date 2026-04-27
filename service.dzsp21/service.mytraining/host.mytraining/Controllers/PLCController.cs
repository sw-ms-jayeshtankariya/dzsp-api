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
    /// PLC and Job Positions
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

        #region Files

        /// <summary>
        /// Get Files for PLC
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetPLCFileResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(PLCApiRoute.Route.Files, Name = PLCApiRoute.Name.Files)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.PLCJobDescriptions, isView: 1)]
        public async Task<IActionResult> GetFiles([FromBody] GetPLCFileRequestModel model)
        {
            return Ok(await _plcEngine.GetAllPLCFileAsync(model));
        }

        /// <summary>
        /// Add PLC File
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(PLCFileResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(PLCApiRoute.Route.AddPLCFile, Name = PLCApiRoute.Name.AddPLCFile)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.PLCJobDescriptions, isAdd: 1)]
        public async Task<IActionResult> AddPLCFile([FromBody] AddPLCFileRequestModel model)
        {
            return Ok(await _plcEngine.AddPLCFileAsync(model));
        }

        /// <summary>
        /// Deletes PLC File data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(PLCApiRoute.Route.DeletePLCFile, Name = PLCApiRoute.Name.DeletePLCFile)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.PLCJobDescriptions, isDelete: 1)]
        public async Task<IActionResult> DeletePLCFile([FromBody] DeletePLCFileRequestModel model)
        {
            return Ok(await _plcEngine.DeletePLCFileAsync(model));
        }

        /// <summary>
        /// Download PLC File data
        /// </summary>
        /// <param name="plcId"></param>
        /// <param name="plcName"></param>
        /// <param name="fileId"></param>
        /// <param name="fileName"></param>
        /// <param name="uniqueName"></param>
        /// /// <param name="fileType"></param>
        /// <returns></returns>
        [HttpGet, DisableRequestSizeLimit]
        [Route(PLCApiRoute.Route.DownloadPLCFile, Name = PLCApiRoute.Name.DownloadPLCFile)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.PLCJobDescriptions, isView: 1)]
        public async Task<IActionResult> DownloadPLCFile(string plcId, string plcName, string fileId, string fileName, string uniqueName, string fileType)
        {
            FileInfoModel model = new FileInfoModel()
            {
                FileId = fileId,
                FileName = fileName,
                UniqueName = uniqueName,
                FileType = fileType,
                ReferenceName = plcName
            };

            var response = await _plcEngine.DownloadPLCFile(plcId, model);

            var fileNameExt = Path.GetExtension(fileName);
            var uniqueNameExt = Path.GetExtension(uniqueName);

            var downloadFileName = !string.IsNullOrEmpty(fileNameExt) && fileNameExt.ToLower() == uniqueNameExt.ToLower() ? fileName : (fileName + uniqueNameExt);
            return File(response.FileBytes, "application/octet-stream", downloadFileName);
        }

        /// <summary>
        /// Get Unique File Names For Job
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetVerifyFilesResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(PLCApiRoute.Route.VerifyFiles, Name = PLCApiRoute.Name.VerifyFiles)]
        [AllowAnonymous]
        public async Task<IActionResult> GetUniqueFileNames(GetVerifyFilesRequestModel model)
        {

            return Ok(await _plcEngine.GetVerifiedFiles(model));
        }

        /// <summary>
        /// Upload File For Job
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(PLCApiRoute.Route.UploadFile, Name = PLCApiRoute.Name.UploadFile)]
        public async Task<IActionResult> UploadFile([FromForm] UploadFileInfoModel model)
        {
            return Ok(await _plcEngine.UploadFile(model));
        }

        /// <summary>
        /// Valid Files For JOB
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(ValidFileInfo), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(PLCApiRoute.Route.ValidFiles, Name = PLCApiRoute.Name.ValidFiles)]
        [AllowAnonymous]
        public async Task<IActionResult> ValidFiles()
        {
            return Ok(await _plcEngine.ValidFiles());
        }
        #endregion

        #region Course
        /// <summary>
        /// Get PLC Course Filter Data
        /// </summary>
        /// <param name="plcId"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetPLCCourseFilterResponseModel), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(PLCApiRoute.Route.CourseFilter, Name = PLCApiRoute.Name.CourseFilter)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.PLCJobDescriptions, isView: 1)]
        public async Task<IActionResult> GetCourseFilter(string plcId)
        {
            return Ok(await _plcEngine.GetCourseFilterAsync(plcId));
        }

        /// <summary>
        /// Get Courses for PLC
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetPLCCourseResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(PLCApiRoute.Route.PLCCourses, Name = PLCApiRoute.Name.PLCCourses)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.PLCJobDescriptions, isView: 1)]
        public async Task<IActionResult> GetPLCCourses([FromBody] GetPLCCourseRequestModel model)
        {
            return Ok(await _plcEngine.GetAllPLCCourseAsync(model));
        }

        /// <summary>
        /// Get Courses
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetPLCCourseResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(PLCApiRoute.Route.Courses, Name = PLCApiRoute.Name.Courses)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.PLCJobDescriptions, isView: 1)]
        public async Task<IActionResult> GetCourses([FromBody] GetPLCCourseRequestModel model)
        {
            return Ok(await _plcEngine.GetAllCourseAsync(model));
        }
        /// <summary>
        /// Add PLC Course data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(PLCCourseResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(PLCApiRoute.Route.AddPLCCourses, Name = PLCApiRoute.Name.AddPLCCourses)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.PLCJobDescriptions, isAdd: 1)]
        public async Task<IActionResult> AddPLCCourse([FromBody] AddPLCCourseRequestModel model)
        {
            return Ok(await _plcEngine.AddPLCCourseAsync(model));
        }

        /// <summary>
        /// Deletes PLC Course data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpDelete]
        [Route(PLCApiRoute.Route.DeletePLCCourse, Name = PLCApiRoute.Name.DeletePLCCourse)]
        [CustomAuthorize((int)ApplicationEnum.MyTraining, (int)ModuleEnum.PLCJobDescriptions, isDelete: 1)]
        public async Task<IActionResult> DeletePLCCourse(string plcCourseId)
        {
            return Ok(await _plcEngine.DeletePLCCourseAsync(plcCourseId));
        }
        #endregion


    }
}
