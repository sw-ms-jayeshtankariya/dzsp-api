using access.mytraining.Interface;

using AutoMapper;

using component.common.model.Struct;
using component.helper;
using component.repository;

using db.mytraining.Entity;

using model.mytraining;

using Oracle.ManagedDataAccess.Client;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using AppSetting_Column = component.common.model.Struct.EPortal.Database.AppSetting.Columns;
using AppSetting_Parameter = component.common.model.Struct.EPortal.Database.AppSetting.Parameters;
using AppSetting_SP = component.common.model.Struct.EPortal.Database.AppSetting.StoredProcedures;

namespace access.portal.Data
{
    public class AppSettingData : DatabaseHelper, IAppSettingData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        private readonly GetAppSettingResponseModel _appSettingResponseModel;
        public AppSettingData(IOracleRepository oracleRepository, IMapper mapper, GetAppSettingResponseModel appSettingResponseModel)
        {
            _mapper = mapper;
            lock (appSettingResponseModel)
            {
                _appSettingResponseModel = appSettingResponseModel;
                if (!_appSettingResponseModel.HasData)
                {
                    _oracleRepository = oracleRepository;
                    _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
                    GetAllAsync();
                }
            }
        }
        public string GetValue(string appSettingKey)
        {
            lock (_appSettingResponseModel)
            {
                return _appSettingResponseModel.GetValue(appSettingKey);
            }
        }
        private void GetAllAsync()
        {
            var lstAppSetting = new List<AppSetting>();
            var parameters = new OracleParameter[1] { new OracleParameter(AppSetting_Parameter.APP_SETTING_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) };
            var dtAppSetting = _oracleRepository.GetDataTable(AppSetting_SP.SP_GET_APP_SETTINGS, CommandType.StoredProcedure, parameters);
            if (dtAppSetting != null && dtAppSetting.Rows.Count > 0)
            {
                lstAppSetting = GetAppSettingFromDataTable(dtAppSetting);
            }

            _appSettingResponseModel.Data = _mapper.Map<List<ViewAppSettingModel>>(lstAppSetting);
            _appSettingResponseModel.TotalRecords = lstAppSetting.Count;
        }

        #region Helpers
        public List<AppSetting> GetAppSettingFromDataTable(DataTable dtAppSetting)
        {
            if (dtAppSetting == null || dtAppSetting.Rows.Count == 0)
                return null;

            return (from DataRow drValue in dtAppSetting.Rows.Cast<DataRow>() select GetAppSettingFromDataRow(drValue)).ToList();
        }
        private AppSetting GetAppSettingFromDataRow(DataRow drValue)
        {
            if (drValue == null)
                return null;

            return new AppSetting()
            {
                KeyName = Convert.ToString(drValue[AppSetting_Column.KEY_NAME]),
                KeyValue = Convert.ToString(drValue[AppSetting_Column.KEY_VALUE]),
            };
        }
        #endregion
    }
}
