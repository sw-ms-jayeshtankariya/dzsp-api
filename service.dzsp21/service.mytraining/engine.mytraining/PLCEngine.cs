using access.mytraining.Interface;
using AutoMapper;
using component.common.model;
using component.common.model.Struct;
using component.exception;
using component.helper;
using component.helper.Interface;
using component.sessiontoken;
using engine.mytraining.Interface;
using model.mytraining;
using System;
using System.IO;
using System.Threading.Tasks;
using static component.helper.EnumHelper;
using AppSetting_Keys = component.common.model.Struct.EPortal.Database.AppSetting.AppSettingKeys;
using File_Fields = component.common.model.Struct.MyTraining.Database.Files.Fields;
using PLC_Actions = component.common.model.Struct.EPortal.Database.AuditLogs.PLC_Action;
using PLC_Fields = component.common.model.Struct.MyTraining.Database.PLCs.Fields;
namespace engine.mytraining
{
    public class PLCEngine : ValidationHelper, IPLCEngine
    {
        #region Properties
        private readonly IPLCData _plcData;
        private readonly IAuditLogData _auditLogData;
        private readonly IMapper _mapper;
        private readonly ISessionTokenHandler _sessionTokenHandler;
        private readonly IFileStorageHelper _fileStorageHelper;
        private readonly IFileData _fileData;
        private readonly AppSettings _appSettings;
        private readonly IAppSettingData _appSettingData;
        #endregion

        public PLCEngine(IPLCData plcData, IMapper mapper, ISessionTokenHandler sessionTokenHandler, IAuditLogData auditLogData, IFileStorageHelper fileStorageHelper,
            IFileData fileData, AppSettings appSettings, IAppSettingData appSettingData)
        {
            _plcData = plcData;
            _mapper = mapper;
            _sessionTokenHandler = sessionTokenHandler;
            _auditLogData = auditLogData;
            _fileStorageHelper = fileStorageHelper;
            _fileData = fileData;
            _appSettings = appSettings;
            _appSettingData = appSettingData;
        }

        #region Files        
        public async Task<GetPLCFileResponseModel> GetAllPLCFileAsync(GetPLCFileRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _plcData.GetAllPLCFileAsync(model);
        }
        public async Task<PLCFileResponseModel> AddPLCFileAsync(AddPLCFileRequestModel model)
        {
            _validateModel(model);

            var success = false;
            if (!string.IsNullOrEmpty(model.UniqueName) && !string.IsNullOrEmpty(model.FileName))
            {
                var sourcePath = Path.Combine(_appSettingData.GetValue(AppSetting_Keys.TEMP_UPLOAD_FILE_PATH), model.UniqueName);
                if (!File.Exists(sourcePath))
                    throw new BadRequestCustomException(File_Fields.FILE_PATH, CommonException.FILE_NOT_FOUND);

                model.FilePath = $"~/{_appSettingData.GetValue(AppSetting_Keys.JOB_DESCRIPTION_FILE_PATH)}/";
                model.FileSize = new FileInfo(sourcePath).Length;
                model.FileType = Path.GetExtension(model.UniqueName).ToLower();

                model.UploadedBy = _sessionTokenHandler.SessionToken.EmployeeId;

                var response = await _plcData.AddPLCFileAsync(model);
                if (response == null)
                    throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, File_Fields.FILE_ID);

                if (response.FilePath != null && !string.IsNullOrEmpty(Convert.ToString(response.FilePath)))
                {
                    var destinationPath = Convert.ToString(response.FilePath).Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));
                    _fileStorageHelper.TransferFile(sourcePath, destinationPath, true);

                    await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(PLC_Actions.ADD_JOB_DESCRIPTION_FILE, _sessionTokenHandler.SessionToken.FirstName, model.PLCName)));
                }

            }
            return new PLCFileResponseModel()
            {
                Success = success
            };
        }
        public async Task<bool> DeletePLCFileAsync(DeletePLCFileRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateModel(model);

            var plcJobDescription = await _plcData.GetPLCFileByIdAsync(model.FileId);
            if (plcJobDescription == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, File_Fields.FILE_ID);

            var result = await _fileData.DeleteAsync(model.FileId, "JOB");
            if (result)
            {
                var filePath = plcJobDescription.FilePath.Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(PLC_Actions.DELETE_JOB_DESCRIPTION_FILE, _sessionTokenHandler.SessionToken.FirstName, model.PLCName)));
                }
            }
            return result;
        }

        public async Task<ValidFileInfo> ValidFiles()
        {
            return await _fileData.ValidFiles("JOB");
        }
        public async Task<GetVerifyFilesResponseModel> GetVerifiedFiles(GetVerifyFilesRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            GetVerifyFilesResponseModel response = null;
            long maxUploadChunkBytes = long.Parse(_appSettingData.GetValue(AppSetting_Keys.MAX_UPLOAD_CHUNK_BYTES));

            if (model.Files != null && model.Files.Count > 0)
            {
                response = new GetVerifyFilesResponseModel();
                for (var iFileName = 0; iFileName < model.Files.Count; iFileName++)
                {
                    model.Files[iFileName].ChunkByteSize = maxUploadChunkBytes;
                    model.Files[iFileName].UniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Files[iFileName].FileName);
                    if (model.Files[iFileName].FileByteSize % maxUploadChunkBytes == 0)
                        model.Files[iFileName].NoOfChunkSize = model.Files[iFileName].FileByteSize / maxUploadChunkBytes;
                    else
                        model.Files[iFileName].NoOfChunkSize = (long)Math.Ceiling((double)model.Files[iFileName].FileByteSize / maxUploadChunkBytes);
                    model.Files[iFileName].Success = true;
                }
                response.Files = model.Files;
            }
            return await Task.FromResult(response);
        }
        public async Task<bool> UploadFile(UploadFileInfoModel model)
        {
            bool result = false;
            if (model == null || model.FormFile == null || model.FormFile.Length == 0 || string.IsNullOrEmpty(model.UniqueName)
                || !_appSettingData.GetValue(AppSetting_Keys.VALID_FILE_TYPES).Contains(Path.GetExtension(model.UniqueName).ToLower()))
                return result;

            var tempFilePath = Path.Combine(_appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH), _appSettingData.GetValue(AppSetting_Keys.TEMP_UPLOAD_FILE_PATH), model.UniqueName);

            if (model.IsChunkFile)
                result = _fileStorageHelper.CreateOrAppend(tempFilePath, model.FormFile);
            else
                result = _fileStorageHelper.Create(tempFilePath, model.FormFile);

            return await Task.FromResult(result);
        }
        public async Task<DownloadFileResponseModel> DownloadPLCFile(string plcId, FileInfoModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(File_Fields.FILE_ID, model.FileId);
            _validateRequiredField(File_Fields.FILE_NAME, model.FileName);
            _validateRequiredField(File_Fields.FILE_UNIQUE_NAME, model.UniqueName);

            var material = await _plcData.GetPLCFileByIdAsync(model.FileId);
            if (material == null || material.FileType == ".url")
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, File_Fields.FILE_ID);

            var filePath = material.FilePath.Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));

            if (Path.GetFileName(filePath).ToLower() != model.UniqueName.ToLower() || !File.Exists(filePath))
                throw new BadRequestCustomException(CommonException.FILE_NOT_FOUND, File_Fields.FILE_PATH);

            await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(PLC_Actions.DOWNLOAD_JOB_DESCRIPTION_FILE, _sessionTokenHandler.SessionToken.FirstName, model.ReferenceName)));

            return new DownloadFileResponseModel()
            {
                Success = true,
                FileBytes = _fileStorageHelper.GetBytes(filePath),
                DownloadUrl = string.Empty
            };
        }

        #endregion

        #region Courses        
        public async Task<GetPLCCourseFilterResponseModel> GetCourseFilterAsync(string plcId)
        {
            _validateRequiredField(PLC_Fields.PLC_ID, plcId);

            return await _plcData.GetCourseFilterAsync(plcId);
        }
        public async Task<GetPLCCourseResponseModel> GetAllPLCCourseAsync(GetPLCCourseRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(PLC_Fields.PLC_ID, model.ParentId);

            return await _plcData.GetAllPLCCourseAsync(model);
        }
        public async Task<GetPLCCourseResponseModel> GetAllCourseAsync(GetPLCCourseRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(PLC_Fields.PLC_ID, model.ParentId);

            return await _plcData.GetAllCourseAsync(model.ParentId);
        }
        public async Task<PLCCourseResponseModel> AddPLCCourseAsync(AddPLCCourseRequestModel model)
        {
            _validateModel(model);

            for (int iCourse = 0; iCourse < model.Courses.Count; iCourse++)
            {
                await _plcData.AddPLCCourseAsync(model.PLCId, model.Courses[iCourse].CourseId);

                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(PLC_Actions.ASSOCIATE_COURSE, _sessionTokenHandler.SessionToken.FirstName, model.Courses[iCourse].CourseName, model.PLCName)));
            }

            return new PLCCourseResponseModel()
            {
                Success = true
            };
        }
        public async Task<bool> DeletePLCCourseAsync(string plcCourseId)
        {
            _validateRequiredField(PLC_Fields.PLC_COURSE_ID, plcCourseId);

            var plcCourse = await _plcData.GetPLCCourseByIdAsync(plcCourseId, string.Empty, string.Empty);
            if (plcCourse == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, plcCourseId);

            var result = await _plcData.DeletePLCCourseAsync(plcCourseId);
            if (result)
            {
                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(PLC_Actions.DISASSOCIATE_COURSE, _sessionTokenHandler.SessionToken.FirstName, plcCourse.CourseFullName, plcCourse.PLCFullName)));
            }

            return result;
        }
        #endregion

        #region Helpers
        public void _validateModel(AddPLCFileRequestModel model)
        {

        }

        public void _validateModel(DeletePLCFileRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(File_Fields.FILE_ID, model.FileId);
            _validateRequiredField(PLC_Fields.PLC_ID, model.PLCId);
            _validateRequiredField(PLC_Fields.PLC_Name, model.PLCName);
        }

        public void _validateModel(AddPLCCourseRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(PLC_Fields.PLC_ID, model.PLCId);
            _validateRequiredField(PLC_Fields.PLC_Name, model.PLCName);

            if (model.Courses == null || model.Courses.Count == 0)
                throw new BadRequestCustomException(PLC_Fields.COURSE_ID, PLC_Fields.COURSE_ID);
        }
        private AddAuditLogModel GetAuditLogRequestModel(string message, string emplName = "")
        {
            return new AddAuditLogModel()
            {
                EmplName = string.IsNullOrEmpty(emplName) ? (_sessionTokenHandler?.SessionToken?.FirstName ?? "-") : emplName,
                AppId = Convert.ToInt32(ApplicationEnum.MyTraining),
                ModuleId = Convert.ToInt32(ModuleEnum.PLCJobDescriptions),
                Activity = message
            };
        }
        #endregion
    }
}
