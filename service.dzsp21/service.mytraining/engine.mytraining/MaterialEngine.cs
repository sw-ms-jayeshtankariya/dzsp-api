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
using Course_Actions = component.common.model.Struct.EPortal.Database.AuditLogs.CourseActions;
using File_Fields = component.common.model.Struct.MyTraining.Database.Files.Fields;
using Material_Fields = component.common.model.Struct.MyTraining.Database.Material.Fields;


namespace engine.portal
{
    public class MaterialEngine : ValidationHelper, IMaterialEngine
    {
        #region Properties
        private readonly IMaterialData _materialData;
        private readonly IFileData _fileData;
        private readonly AppSettings _appSettings;
        private readonly IAppSettingData _appSettingData;
        private readonly IMapper _mapper;
        private readonly IFileStorageHelper _fileStorageHelper;
        private readonly IAuditLogData _auditLogData;
        private readonly ISessionTokenHandler _sessionTokenHandler;
        #endregion

        public MaterialEngine(IMaterialData materialData, IMapper mapper, IFileStorageHelper fileStorageHelper, AppSettings appSettings, IAppSettingData appSettingData, IFileData fileData, IAuditLogData auditLogData, ISessionTokenHandler sessionTokenHandler)
        {
            _materialData = materialData;
            _appSettings = appSettings;
            _appSettingData = appSettingData;
            _mapper = mapper;
            _fileStorageHelper = fileStorageHelper;
            _fileData = fileData;
            _auditLogData = auditLogData;
            _sessionTokenHandler = sessionTokenHandler;
        }

        public async Task<AddMaterialResponseModel> AddAsync(AddMaterialRequestModel model, bool createLog)
        {
            _validateModel(model);

            var filePath = "LINK";
            long fileSize = 0;
            var fileType = ".url";

            if (model.IsFile && !string.IsNullOrEmpty(model.UniqueName) && !string.IsNullOrEmpty(model.FileName))
            {
                var sourcePath = Path.Combine(_appSettingData.GetValue(AppSetting_Keys.TEMP_UPLOAD_FILE_PATH), model.UniqueName);
                if (File.Exists(sourcePath))
                {
                    fileType = Path.GetExtension(model.UniqueName).ToLower();
                    fileSize = new FileInfo(sourcePath).Length;
                    filePath = $"~/{_appSettingData.GetValue(AppSetting_Keys.MATERIAL_FILE_PATH)}/";
                }
            }
            model.FilePath = filePath;
            model.FileSize = fileSize;
            model.FileType = fileType;

            var material = await _materialData.AddAsync(model);
            if (material == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, File_Fields.FILE_ID);

            if (model.IsFile)
            {
                if (!string.IsNullOrEmpty(material.FilePath))
                {
                    var sourcePath = Path.Combine(_appSettingData.GetValue(AppSetting_Keys.TEMP_UPLOAD_FILE_PATH), model.UniqueName);
                    var destinationPath = material.FilePath.Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));
                    _fileStorageHelper.TransferFile(sourcePath, destinationPath, true);

                    if (createLog)
                        await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Course_Actions.ADD_MATERIAL_FILE, _sessionTokenHandler.SessionToken.FirstName, model.CourseName)));
                }
            }
            else if (createLog)
                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Course_Actions.ADD_MATERIAL_LINK, _sessionTokenHandler.SessionToken.FirstName, model.CourseName)));

            return new AddMaterialResponseModel()
            {
                Success = true,
                MaterialId = material.FileId
            };
        }

        public async Task<GetMaterialResponseModel> GetAllAsync(GetMaterialRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _materialData.GetAllAsync(model);
        }

        public async Task<ViewMaterialModel> GetAsync(string materialId)
        {
            _validateRequiredField(File_Fields.FILE_ID, materialId);

            var material = await _materialData.GetByIdAsync(materialId);
            if (material == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, File_Fields.FILE_ID);

            return _mapper.Map<ViewMaterialModel>(material);
        }

        public async Task<bool> DeleteAsync(string fileId, string courseName, bool createLog)
        {
            _validateRequiredField(File_Fields.FILE_ID, fileId);

            var material = await _materialData.GetByIdAsync(fileId);
            if (material == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, File_Fields.FILE_ID);

            var result = await _fileData.DeleteAsync(fileId, "MAT");
            if (result)
            {
                var isLink = material.FileType.ToLower() == ".url";
                if (isLink)
                {
                    if (createLog)
                        await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Course_Actions.DELETE_MATERIAL_LINK, _sessionTokenHandler.SessionToken.FirstName, courseName)));
                }
                else
                {
                    var filePath = material.FilePath.Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));

                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                        if (createLog)
                            await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Course_Actions.DELETE_MATERIAL_FILE, _sessionTokenHandler.SessionToken.FirstName, courseName)));
                    }
                }
            }
            return result;
        }
        public async Task<ValidFileInfo> ValidFiles()
        {
            return await _fileData.ValidFiles("MAT");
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

        public async Task<DownloadFileResponseModel> DownloadFile(FileInfoModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(File_Fields.FILE_ID, model.FileId);
            _validateRequiredField(File_Fields.FILE_NAME, model.FileName);
            _validateRequiredField(File_Fields.FILE_UNIQUE_NAME, model.UniqueName);

            var material = await _materialData.GetByIdAsync(model.FileId);
            if (material == null || material.FileType == ".url")
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, File_Fields.FILE_ID);

            var filePath = material.FilePath.Replace("~", _appSettingData.GetValue(AppSetting_Keys.BASE_DIRECTORY_PATH));

            if (Path.GetFileName(filePath).ToLower() != model.UniqueName.ToLower() || !File.Exists(filePath))
                throw new BadRequestCustomException(CommonException.FILE_NOT_FOUND, File_Fields.FILE_PATH);

            if (!string.IsNullOrEmpty(model.FileType))
            {
                string auditLogText = string.Empty;
                switch (model.FileType)
                {
                    case "MATERIAL":
                        auditLogText = string.Format(Course_Actions.DOWNLOAD_MATERIAL_FILE, _sessionTokenHandler.SessionToken.FirstName, model.ReferenceName);
                        break;
                    case "ACKNOWLEDGEMENT":
                        auditLogText = string.Format(Course_Actions.DOWNLOAD_ACKNOWLEDGEMENT_FILE, _sessionTokenHandler.SessionToken.FirstName, model.ReferenceName);
                        break;
                }
                if (!string.IsNullOrEmpty(auditLogText))
                    await _auditLogData.AddAsync(GetAuditLogRequestModel(auditLogText));
            }

            return new DownloadFileResponseModel()
            {
                Success = true,
                FileBytes = _fileStorageHelper.GetBytes(filePath),
                DownloadUrl = string.Empty
            };
        }

        #region Helper
        private void _validateModel(AddMaterialRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(File_Fields.FILE_NAME, model.FileName);
            _validateRequiredField(Material_Fields.COURSE_ID, model.CourseId);
            _validateRequiredField(File_Fields.FILE_UNIQUE_NAME, model.UniqueName);
            _validateRequiredField(Material_Fields.PLC_ONLY, model.PLCOnly);
            if (model.PLCOnly.ToLower() != "y" && model.PLCOnly.ToLower() != "n")
                model.PLCOnly = "n";
            model.PLCOnly = model.PLCOnly.ToUpper();
        }
        private AddAuditLogModel GetAuditLogRequestModel(string message, string emplName = "")
        {
            return new AddAuditLogModel()
            {
                EmplName = string.IsNullOrEmpty(emplName) ? (_sessionTokenHandler?.SessionToken?.FirstName ?? "-") : emplName,
                AppId = Convert.ToInt32(ApplicationEnum.MyTraining),
                ModuleId = Convert.ToInt32(ModuleEnum.CourseManagement),
                Activity = message
            };
        }
        #endregion
    }
}
