using component.common.model.Struct.MyTraining.ApiRoute;

using engine.mytraining.Interface;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using model.mytraining;

using System.Net;

namespace host.mytraining.Controllers
{
    /// <summary>
    /// Materials
    /// </summary>
    [Route(MaterialApiRoute.Route.Global)]
    public class MaterialController : BaseController
    {
        #region Properties
        private readonly IMaterialEngine _materialEngine;
        #endregion

        #region Constructor
        /// <summary>
        /// Default constructor with injection parameter
        /// </summary>
        /// <param name="MaterialEngine"></param>
        public MaterialController(IMaterialEngine materialEngine)
        {
            _materialEngine = materialEngine;
        }

        #endregion


        /// <summary>
        /// Get all Materials
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetMaterialResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(MaterialApiRoute.Route.List, Name = MaterialApiRoute.Name.List)]
        public async Task<IActionResult> Get(GetMaterialRequestModel model)
        {
            return Ok(await _materialEngine.GetAllAsync(model));
        }

        /// <summary>
        /// Get Unique File Names
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(GetVerifyFilesResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(MaterialApiRoute.Route.VerifyFiles, Name = MaterialApiRoute.Name.VerifyFiles)]
        [AllowAnonymous]
        public async Task<IActionResult> GetUniqueFileNames(GetVerifyFilesRequestModel model)
        {

            return Ok(await _materialEngine.GetVerifiedFiles(model));
        }

        /// <summary>
        /// Add File
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(AddMaterialResponseModel), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(MaterialApiRoute.Route.AddFile, Name = MaterialApiRoute.Name.AddFile)]
        public async Task<IActionResult> AddFile([FromBody] AddMaterialRequestModel model)
        {
            return Ok(await _materialEngine.AddAsync(model, true));
        }

        /// <summary>
        /// Delete File
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpDelete]
        [Route(MaterialApiRoute.Route.DeleteFile, Name = MaterialApiRoute.Name.DeleteFile)]
        public async Task<IActionResult> DeleteFile(string fileId, string courseName)
        {
            return Ok(await _materialEngine.DeleteAsync(fileId, courseName, true));
        }

        /// <summary>
        /// Upload File
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [HttpPost]
        [Route(MaterialApiRoute.Route.UploadFile, Name = MaterialApiRoute.Name.UploadFile)]
        public async Task<IActionResult> UploadFile([FromForm] UploadFileInfoModel model)
        {
            return Ok(await _materialEngine.UploadFile(model));
        }

        /// <summary>
        /// Download File
        /// </summary>
        /// <param name="fileId"></param>
        /// <param name="fileName"></param>
        /// <param name="uniqueName"></param>
        /// <returns></returns>
        [HttpGet, DisableRequestSizeLimit]
        [Route(MaterialApiRoute.Route.DownloadFile, Name = MaterialApiRoute.Name.DownloadFile)]
        public async Task<IActionResult> DownloadFile(string fileId, string fileName, string uniqueName, string fileType, string courseName)
        {
            FileInfoModel model = new FileInfoModel()
            {
                FileId = fileId,
                FileName = fileName,
                UniqueName = uniqueName,
                FileType = fileType,
                ReferenceName = courseName
            };
            var response = await _materialEngine.DownloadFile(model);
            var fileNameExt = Path.GetExtension(model.FileName);
            var uniqueNameExt = Path.GetExtension(model.UniqueName);

            var downloadFileName = !string.IsNullOrEmpty(fileNameExt) && fileNameExt.ToLower() == uniqueNameExt.ToLower() ? model.FileName : (model.FileName + uniqueNameExt);
            return File(response.FileBytes, "application/octet-stream", downloadFileName);
        }

        /// <summary>
        /// Valid Files
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(typeof(ValidFileInfo), (int)HttpStatusCode.OK)]
        [HttpGet]
        [Route(MaterialApiRoute.Route.ValidFiles, Name = MaterialApiRoute.Name.ValidFiles)]
        [AllowAnonymous]
        public async Task<IActionResult> ValidFiles()
        {
            return Ok(await _materialEngine.ValidFiles());
        }
    }
}
