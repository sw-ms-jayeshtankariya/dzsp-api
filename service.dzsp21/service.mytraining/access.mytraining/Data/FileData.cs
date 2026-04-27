using access.mytraining.Interface;

using component.common.model;
using component.common.model.Struct;
using component.helper;
using component.repository;

using model.mytraining;

using Oracle.ManagedDataAccess.Client;

using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

using AppSetting_Keys = component.common.model.Struct.EPortal.Database.AppSetting.AppSettingKeys;
using File_Parameter = component.common.model.Struct.MyTraining.Database.Files.Parameters;
using File_SP = component.common.model.Struct.MyTraining.Database.Files.StoredProcedures;

namespace access.portal.Data
{
    public class FileData : DatabaseHelper, IFileData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IAppSettingData _appSettingData;
        private readonly AppSettings _appSettings;
        public FileData(IOracleRepository oracleRepository, IAppSettingData appSettingData, AppSettings appSettings)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.MY_TRAINING_CONNECTION);
            _appSettingData = appSettingData;
            _appSettings = appSettings;
        }

        public async Task<ValidFileInfo> ValidFiles(string category)
        {
            var validFileInfo = new ValidFileInfo();

            if (category == "JOB")
            {
                validFileInfo.ValidFileTypes = _appSettingData.GetValue(AppSetting_Keys.VALID_FILE_TYPES_FOR_JOB_FILE);
                validFileInfo.MaxUploadSizeBytes = Convert.ToInt64(_appSettingData.GetValue(AppSetting_Keys.MAX_UPLOAD_SIZE_BYTES_FOR_JOB_FILE));
            }
            else
            {
                validFileInfo.ValidFileTypes = _appSettingData.GetValue(AppSetting_Keys.VALID_FILE_TYPES);
                validFileInfo.MaxUploadSizeBytes = Convert.ToInt64(_appSettingData.GetValue(AppSetting_Keys.MAX_UPLOAD_SIZE_BYTES));
            }

            validFileInfo.MaxUploadChunkBytes = Convert.ToInt64(_appSettingData.GetValue(AppSetting_Keys.MAX_UPLOAD_CHUNK_BYTES));

            return validFileInfo;
        }

        public async Task<bool> DeleteAsync(string fileId, string fileCategory)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = File_Parameter.FILE_ID, Value = fileId },
                new OracleParameter(){ ParameterName = File_Parameter.FILE_CATEGORY, Value = fileCategory }
            };
            await _oracleRepository.Delete(File_SP.SP_DELETE_MATERIAL, CommandType.StoredProcedure, parameters.ToArray());

            return true;
        }
    }
}
