using access.portal.Interface;

using AutoMapper;
using component.common.model.Struct;
using component.helper;
using component.repository;

using db.portal.Entity;

using model.portal;

using Oracle.ManagedDataAccess.Client;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

using static component.helper.EnumHelper;
using static component.repository.OracleRepository;

using FormEngine_Column = component.common.model.Struct.EPortal.Database.FormEngines.Columns;
using FormEngine_Parameter = component.common.model.Struct.EPortal.Database.FormEngines.Parameters;
using FormEngine_SP = component.common.model.Struct.EPortal.Database.FormEngines.StoredProcedures;

namespace access.portal.Data
{
    public class FormEngineData : DatabaseHelper, IFormEngineData
    {
        private readonly IOracleRepository _oracleRepository;
        public readonly List<Department> department = new List<Department>();
        private readonly IMapper _mapper;

        public FormEngineData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
            _mapper = mapper;
        }


        public async Task<GetFormEngineResponseModel> GetAllAsync(GetFormEngineRequestModel model)
        {
            List<FormEngineModel> lstformEngines = new();
            var count = 0;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = FormEngine_Parameter.FORMENGINE_REF_CURSOR, OracleDbType = OracleDbType.RefCursor,Direction= ParameterDirection.Output },
                new OracleParameter(){ ParameterName = FormEngine_Parameter.SEARCH_KEY, Value = model.SearchKey },
                new OracleParameter(){ ParameterName = FormEngine_Parameter.SORT_COLUMN, Value = model.SortColumn },
                new OracleParameter(){ ParameterName = FormEngine_Parameter.SORT_DIRECTION, Value = model.SortDirection },
                new OracleParameter(){ ParameterName = FormEngine_Parameter.PAGE_INDEX, Value = model.PageIndex},
                new OracleParameter(){ ParameterName = FormEngine_Parameter.PAGE_SIZE, Value = model.PageSize},
                new OracleParameter(){ ParameterName = FormEngine_Parameter.TOTAL_RECORD, OracleDbType = OracleDbType.Int32, Direction= ParameterDirection.Output },
            };

            DataTable dtFormEngines = await Task.FromResult(_oracleRepository.GetDataTable(FormEngine_SP.GET_FORM_ENGINE, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtFormEngines != null && dtFormEngines.Rows.Count > 0)
            {
                count = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters[6].Value).Value);
                lstformEngines = GetListFromDataTable(dtFormEngines);
            }
            return new GetFormEngineResponseModel()
            {
                Data = _mapper.Map<List<ViewFormEngineModel>>(lstformEngines),
                TotalRecords = count
            };
        }

        public async Task<ViewFormEngineModel> GetFormDetailById(string formKey)
        {
            FormEngineModel lstformEngines = new();
            DataTable dtFormEngines = await Task.FromResult(_oracleRepository.GetDataTable(FormEngine_SP.GET_FORM_ENGINE_DETAIL_BY_ID, CommandType.StoredProcedure, SetParameterForGetFormDetails(formKey: formKey).ToArray()));

            if (dtFormEngines != null && dtFormEngines.Rows.Count > 0)
            {
                lstformEngines = GetFormEngineFromDataRow(dtFormEngines.Rows[0]);
            }
            return _mapper.Map<ViewFormEngineModel>(lstformEngines);
        }

        public async Task<FormEngineModel> GetFormDetailByFormNumber(string formNumber)
        {
            FormEngineModel formEngines = null;
            DataTable dtFormEngines = await Task.FromResult(_oracleRepository.GetDataTable(FormEngine_SP.GET_FORM_ENGINE_DETAIL_BY_ID, CommandType.StoredProcedure, SetParameterForGetFormDetails(formNumber: formNumber).ToArray()));
            if (dtFormEngines != null && dtFormEngines.Rows.Count > 0)
            {
                formEngines = GetFormEngineFromDataRow(dtFormEngines.Rows[0]);
            }
            return formEngines;
        }

        public async Task<ViewFormContentModel> GetFormContentById(string formKey)
        {
            FormContentModel formContent = new();
            var parameters = new List<OracleParameter>
            {
                 new OracleParameter(){ ParameterName = FormEngine_Parameter.FORMCONTENT_REF_CURSOR, OracleDbType = OracleDbType.RefCursor,Direction= ParameterDirection.Output },
                new OracleParameter(){ ParameterName = FormEngine_Parameter.FORM_KEY, Value = formKey },
            };

            DataTable dtFormContents = await Task.FromResult(_oracleRepository.GetDataTable(FormEngine_SP.GET_FORM_CONTENT_BY_ID, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtFormContents != null && dtFormContents.Rows.Count > 0)
            {
                formContent = GetFormContentFromDataRow(dtFormContents.Rows[0]);
            }
            return _mapper.Map<ViewFormContentModel>(formContent);
        }

        public async Task<ViewFormApproversModel> GetFormApproversById(string formKey)
        {
            List<FormApproversModel> lstApprovers = new();
            ViewFormApproversModel formApprovers = new()
            {
                FormKey = formKey
            };
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = FormEngine_Parameter.FORMAPPROVER_REF_CURSOR, OracleDbType = OracleDbType.RefCursor,Direction= ParameterDirection.Output },
                new OracleParameter(){ ParameterName = FormEngine_Parameter.MIS_ID, Direction= ParameterDirection.Output, OracleDbType = OracleDbType.Varchar2, Size = 500 },
                new OracleParameter(){ ParameterName = FormEngine_Parameter.FORM_KEY, Value = formKey },
            };

            DataTable dtFormApprovers = await Task.FromResult(_oracleRepository.GetDataTable(FormEngine_SP.GET_FORM_APPROVERS_BY_ID, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtFormApprovers != null && dtFormApprovers.Rows.Count > 0)
            {
                lstApprovers = GetApproverListFromDataTable(dtFormApprovers);
            }

            formApprovers.MISId = parameters.Single(parameter => parameter.ParameterName == FormEngine_Parameter.MIS_ID).Value.ToString();
            formApprovers.MISId = formApprovers.MISId == "null" ? null : formApprovers.MISId;

            formApprovers.FormApprovers = lstApprovers.Any() ? lstApprovers.Select(x => x.GroupKey).Distinct().ToList() : null; //_mapper.Map<List<FormApprovers>>(lstApprovers);
            return formApprovers;
        }

        public async Task<string> UpsertFormDetails(AddUpdateFormDetailRequestModel model, string userId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter() { ParameterName = FormEngine_Parameter.FORM_KEY, Value = model.FormKey },
                new OracleParameter() { ParameterName = FormEngine_Parameter.FORM_NAME, Value = model.FormName },
                new OracleParameter() { ParameterName = FormEngine_Parameter.FORM_NUMBER, Value = model.FormNumber },
                new OracleParameter() { ParameterName = FormEngine_Parameter.APP_ID, Value = model.AppId },
                new OracleParameter() { ParameterName = FormEngine_Parameter.FORM_TYPE, Value = model.FormType },
                new OracleParameter() { ParameterName = FormEngine_Parameter.USER_ID, Value = userId },
                new OracleParameter() { ParameterName = FormEngine_Parameter.NEW_FORM_KEY, OracleDbType = OracleDbType.Varchar2, Direction = ParameterDirection.Output , Size = 50 }
            };

            await _oracleRepository.Insert(FormEngine_SP.UPSERT_FORM_DETAILS, CommandType.StoredProcedure, parameters.ToArray());
            string formKey = parameters.Single(parameter => parameter.ParameterName == FormEngine_Parameter.NEW_FORM_KEY).Value.ToString();

            return formKey;
        }

        public async Task<int> UpsertFormContent(AddUpdateFormContentRequestModel model, string userId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter() { ParameterName = FormEngine_Parameter.FORM_KEY, Value = model.FormKey },
                new OracleParameter() { ParameterName = FormEngine_Parameter.FORM_DATA, Value = model.FormData, OracleDbType = OracleDbType.Clob },
                new OracleParameter() { ParameterName = FormEngine_Parameter.USER_ID, Value = userId },
            };

            await _oracleRepository.Insert(FormEngine_SP.UPSERT_FORM_CONTENT, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }

        public async Task<int> UpsertFormApprovers(AddUpdateFormApproversRequestModel model, string userId)
        {
            StringArrayType groups = new()
            {
                Values = model.Approvers == null ? Array.Empty<string>() : model.Approvers.Where(x => x.Action != (int)ActionEnum.Delete).Select(x => x.GroupKey).ToArray()
            };

            var parameters = new List<OracleParameter>
            {
                new OracleParameter() { ParameterName = FormEngine_Parameter.FORM_KEY, Value = model.FormKey },
                new OracleParameter() { ParameterName = FormEngine_Parameter.MIS_ID, Value = model.MISId },
                new OracleParameter() { ParameterName = FormEngine_Parameter.USER_ID, Value = userId },
                new OracleParameter(){
                    ParameterName = FormEngine_Parameter.GROUP_APPROVERS,
                    UdtTypeName = "SYS.ODCIVARCHAR2LIST",
                    OracleDbType = OracleDbType.Array,
                    Value =  groups
                },
            };

            await _oracleRepository.Insert(FormEngine_SP.UPSERT_FORM_APPROVERS, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }

        public async Task<string> CreateFormEngineDuplicate(string formKey, string userId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter() { ParameterName = FormEngine_Parameter.FORM_KEY, Value = formKey },
                new OracleParameter() { ParameterName = FormEngine_Parameter.USER_ID, Value = userId },
                new OracleParameter() { ParameterName = FormEngine_Parameter.NEW_FORM_KEY, OracleDbType = OracleDbType.Varchar2, Direction = ParameterDirection.Output , Size = 50 }
            };

            await _oracleRepository.Insert(FormEngine_SP.CREATE_DUPLICATE_FORM_ENGINE, CommandType.StoredProcedure, parameters.ToArray());
            string newFormKey = parameters.Single(parameter => parameter.ParameterName == FormEngine_Parameter.NEW_FORM_KEY).Value.ToString();

            return newFormKey;
        }

        public async Task<List<ViewFormEngineModel>> GetFormDetailByGroupId(string groupKey)
        {
            List<FormEngineModel> lstformEngines = new();

            var parameters = new List<OracleParameter>
            {
                new OracleParameter(FormEngine_Parameter.FORMENGINE_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter() { ParameterName = FormEngine_Parameter.GROUP_KEY, Value = groupKey },
            };

            DataTable dtFormEngines = await Task.FromResult(_oracleRepository.GetDataTable(FormEngine_SP.GET_FORM_BY_GROUPKEY, CommandType.StoredProcedure, parameters.ToArray()));

            if (dtFormEngines != null && dtFormEngines.Rows.Count > 0)
            {
                lstformEngines = GetListFromDataTable(dtFormEngines);
            }
            return _mapper.Map<List<ViewFormEngineModel>>(lstformEngines);
        }

        #region Helpers
        private List<OracleParameter> SetParameterForGetFormDetails(string formNumber = null, string formKey = null)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(FormEngine_Parameter.FORMENGINE_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter() { ParameterName = FormEngine_Parameter.FORM_NUMBER, Value = formNumber == null ? DBNull.Value : formNumber},
                new OracleParameter() { ParameterName = FormEngine_Parameter.FORM_KEY, Value = formKey == null ? DBNull.Value : formKey },
            };

            return parameters;
        }
        private List<FormEngineModel> GetListFromDataTable(DataTable dtFormEngines)
        {
            if (dtFormEngines == null || dtFormEngines.Rows.Count == 0)
                return null;

            return (from DataRow drFormEngine in dtFormEngines.Rows.Cast<DataRow>() select GetFormEngineFromDataRow(drFormEngine)).ToList();
        }
        private FormEngineModel GetFormEngineFromDataRow(DataRow drFormEngine)
        {
            if (drFormEngine == null)
                return null;

            return new FormEngineModel()
            {
                FormKey = Convert.ToString(drFormEngine[FormEngine_Column.FORM_KEY]),
                FormName = Convert.ToString(drFormEngine[FormEngine_Column.FORM_NAME]).Trim(),
                FormNumber = Convert.ToString(drFormEngine[FormEngine_Column.FORM_NUMBER]).Trim(),
                AppId = Convert.ToInt32(drFormEngine[FormEngine_Column.APP_ID]),
                AppName = Convert.ToString(drFormEngine[FormEngine_Column.APP_NAME]).Trim(),
                FormType = Convert.ToInt32(drFormEngine[FormEngine_Column.FORM_TYPE]),
                IsPublic = Convert.ToInt32(drFormEngine[FormEngine_Column.IS_PUBLIC]),
                MisId = Convert.ToString(drFormEngine[FormEngine_Column.MIS_ID]),
                Version = Convert.ToInt32(drFormEngine[FormEngine_Column.VERSION]),
                PendingRequests = Convert.ToInt32(drFormEngine[FormEngine_Column.PENDING_REQUEST]),
                CreatedBy = Convert.ToString(drFormEngine[FormEngine_Column.CREATED_BY]),
                CreatedDate = Convert.ToDateTime(drFormEngine[FormEngine_Column.CREATED_DATE]),
                ModifiedBy = Convert.ToString(drFormEngine[FormEngine_Column.MODIFIED_BY]),
                ModifiedDate = drFormEngine[FormEngine_Column.MODIFIED_DATE] == DBNull.Value ? null : Convert.ToDateTime(drFormEngine[FormEngine_Column.MODIFIED_DATE]),
            };
        }
        private FormContentModel GetFormContentFromDataRow(DataRow drFormEngine)
        {
            if (drFormEngine == null)
                return null;

            return new FormContentModel()
            {
                Id = Convert.ToInt32(drFormEngine[FormEngine_Column.ID]),
                FormKey = Convert.ToString(drFormEngine[FormEngine_Column.FORM_KEY]),
                FormData = Convert.ToString(drFormEngine[FormEngine_Column.FORM_DATA]).Trim(),
            };
        }
        private List<FormApproversModel> GetApproverListFromDataTable(DataTable dtFormApprovers)
        {
            if (dtFormApprovers == null || dtFormApprovers.Rows.Count == 0)
                return null;

            return (from DataRow drFormEngine in dtFormApprovers.Rows.Cast<DataRow>() select GetFormApproversFromDataRow(drFormEngine)).ToList();
        }
        private FormApproversModel GetFormApproversFromDataRow(DataRow drFormEngine)
        {
            if (drFormEngine == null)
                return null;

            return new FormApproversModel()
            {
                Id = Convert.ToInt32(drFormEngine[FormEngine_Column.ID]),
                FormKey = Convert.ToString(drFormEngine[FormEngine_Column.FORM_KEY]),
                GroupKey = Convert.ToString(drFormEngine[FormEngine_Column.GRP_KEY]).Trim(),
                GroupName = Convert.ToString(drFormEngine[FormEngine_Column.GRP_NAME]).Trim(),
            };
        }
        #endregion
    }
}
