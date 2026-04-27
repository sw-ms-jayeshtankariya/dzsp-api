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
using System.Threading.Tasks;

using ValuesList_Column = component.common.model.Struct.MyTraining.Database.ValueList.Columns;
using ValuesList_Parameter = component.common.model.Struct.MyTraining.Database.ValueList.Parameters;
using ValuesList_SP = component.common.model.Struct.MyTraining.Database.ValueList.StoredProcedures;

namespace access.portal.Data
{
    public class ValueListData : DatabaseHelper, IValueListData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        public ValueListData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.MY_TRAINING_CONNECTION);
            _mapper = mapper;
        }

        public async Task<GetValueListResponseModel> GetAllAsync(GetValueListRequestModel model)
        {
            var lstValueList = new List<ValueList>();
            var parameters = new OracleParameter[2] {
                new OracleParameter(ValuesList_Parameter.LIST_NAME, OracleDbType.Varchar2, model.SearchKey, ParameterDirection.Input),
                new OracleParameter(ValuesList_Parameter.VALUE_LIST_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };
            var dtValueList = await Task.FromResult(_oracleRepository.GetDataTable(ValuesList_SP.SP_GET_VALUE_LIST, CommandType.StoredProcedure, parameters));
            if (dtValueList != null && dtValueList.Rows.Count > 0)
            {
                lstValueList = GetValueListFromDataTable(dtValueList);
            }
            var result = lstValueList.AsQueryable();//GetFilteredResult(lstValueList.AsQueryable(), model);
            var count = result.Count();
            //result = GetSortedResult(result, model.SortColumn, model.SortDirection);
            result = GetPaginationResult<ValueList>(result, model.PageIndex, model.PageSize);
            return new GetValueListResponseModel()
            {
                Data = _mapper.Map<List<ViewValueListModel>>(lstValueList),
                TotalRecords = count
            };
        }
        public async Task<List<ViewValueListModel>> GetAllByListNameAsync(string listName)
        {
            var lstValueList = new List<ValueList>();
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(ValuesList_Parameter.VALUE_LIST_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };
            if (!string.IsNullOrEmpty(listName))
            {
                parameters.Add(new OracleParameter(ValuesList_Parameter.LIST_NAME, OracleDbType.Varchar2, listName, ParameterDirection.Input));
            }
            var dtValueList = await Task.FromResult(_oracleRepository.GetDataTable(ValuesList_SP.SP_GET_VALUE_LIST, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtValueList != null && dtValueList.Rows.Count > 0)
            {
                lstValueList = GetValueListFromDataTable(dtValueList);
            }
            return _mapper.Map<List<ViewValueListModel>>(lstValueList);
        }
        #region Helpers
        public List<ValueList> GetValueListFromDataTable(DataTable dtValueList)
        {
            if (dtValueList == null || dtValueList.Rows.Count == 0)
                return null;

            return (from DataRow drValue in dtValueList.Rows.Cast<DataRow>() select GetValueListFromDataRow(drValue)).ToList();
        }
        private ValueList GetValueListFromDataRow(DataRow drValue)
        {
            if (drValue == null)
                return null;

            return new ValueList()
            {
                Id = Convert.ToString(drValue[ValuesList_Column.ID]),
                ListName = Convert.ToString(drValue[ValuesList_Column.LIST_NAME]),
                Value = Convert.ToString(drValue[ValuesList_Column.VALUE]),
                Active = Convert.ToString(drValue[ValuesList_Column.ACTIVE]),
                Default = Convert.ToString(drValue[ValuesList_Column.DEFAULT]),
                Display = Convert.ToString(drValue[ValuesList_Column.DISPLAY]),
                Type = Convert.ToString(drValue[ValuesList_Column.TYPE]),
                AltValue = Convert.ToString(drValue[ValuesList_Column.ALTVALUE]),
            };
        }
        #endregion
    }
}
