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
using Material_Column = component.common.model.Struct.MyTraining.Database.Material.Columns;
using Material_Parameter = component.common.model.Struct.MyTraining.Database.Material.Parameters;
using Material_SP = component.common.model.Struct.MyTraining.Database.Material.StoredProcedures;

namespace access.portal.Data
{
    public class MaterialData : DatabaseHelper, IMaterialData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        public MaterialData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.MY_TRAINING_CONNECTION);
            _mapper = mapper;
        }

        public async Task<GetMaterialResponseModel> GetAllAsync(GetMaterialRequestModel model)
        {
            var lstMaterial = new List<Material>();
            var count = 0;
            var parameters = new OracleParameter[2] {
                new OracleParameter(){ ParameterName = Material_Parameter.PCRS_ID, Value = model.CourseId },
                new OracleParameter(Material_Parameter.MATERIAL_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };
            var dtMaterial = await Task.FromResult(_oracleRepository.GetDataTable(Material_SP.SP_GET_MATERIALS, CommandType.StoredProcedure, parameters));
            if (dtMaterial != null && dtMaterial.Rows.Count > 0)
            {
                lstMaterial = GetMaterialFromDataTable(dtMaterial);
                var result = GetMaterialFilteredResult(lstMaterial.AsQueryable(), model);
                if (result != null)
                {
                    count = result.Count();
                    result = GetMaterialSortedResult(result, model.SortColumn, model.SortDirection);
                    result = GetPaginationResult<Material>(result, model.PageIndex, model.PageSize);
                    lstMaterial = result.ToList();
                }
            }

            return new GetMaterialResponseModel()
            {
                Data = _mapper.Map<List<ViewMaterialModel>>(lstMaterial),
                TotalRecords = count
            };
        }

        public async Task<Material> GetByIdAsync(string materialId)
        {
            Material material = null;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter() { ParameterName = Material_Parameter.ID, Value = materialId },
                new OracleParameter(Material_Parameter.MATERIAL_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtMaterial = await Task.FromResult(_oracleRepository.GetDataTable(Material_SP.SP_GET_MATERIAL_BY_ID, CommandType.StoredProcedure, parameters.ToArray()));

            if (dtMaterial != null && dtMaterial.Rows.Count == 1)
            {
                material = GetMaterialFromDataRow(dtMaterial.Rows[0]);
            }
            return material;
        }
        public async Task<Material> AddAsync(AddMaterialRequestModel model)
        {
            Material material = null;

            var parameters = GetParameters(model, true);

            var dtMaterial = await Task.FromResult(_oracleRepository.GetDataTable(Material_SP.SP_INSERT_MATERIAL, CommandType.StoredProcedure, parameters.ToArray()));

            if (dtMaterial != null && dtMaterial.Rows.Count == 1)
            {
                material = GetMaterialFromDataRow(dtMaterial.Rows[0]);
            }
            return material;
        }

        #region Helpers
        private List<OracleParameter> GetParameters(AddMaterialRequestModel model, bool isInsert)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Material_Parameter.OBJ_ID, Value = model.CourseId },
                new OracleParameter(){ ParameterName = Material_Parameter.NAME, Value = model.FileName },
                new OracleParameter(){ ParameterName = Material_Parameter.SIZE, Value = model.FileSize },
                new OracleParameter(){ ParameterName = Material_Parameter.TYPE, Value = model.FileType },
                new OracleParameter(){ ParameterName = Material_Parameter.PATH, Value = model.FilePath },
                new OracleParameter(){ ParameterName = Material_Parameter.DESCRIPTION, Value = model.Description},
                new OracleParameter(){ ParameterName = Material_Parameter.URL, Value = model.FileUrl },
                new OracleParameter(){ ParameterName = Material_Parameter.PLC_ONLY, Value = model.PLCOnly },
            };

            if (isInsert)
            {
                parameters.Add(new OracleParameter(Material_Parameter.MATERIAL_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            }

            return parameters;
        }

        public List<Material> GetMaterialFromDataTable(DataTable dtMaterial)
        {
            if (dtMaterial == null || dtMaterial.Rows.Count == 0)
                return null;

            return (from DataRow drMaterial in dtMaterial.Rows.Cast<DataRow>() select GetMaterialFromDataRow(drMaterial)).ToList();
        }
        private Material GetMaterialFromDataRow(DataRow drMaterial)
        {
            if (drMaterial == null && drMaterial[Material_Column.FILE_ID] != System.DBNull.Value && !string.IsNullOrEmpty(Convert.ToString(drMaterial[Material_Column.FILE_ID])))
                return null;

            return new Material()
            {
                FileId = Convert.ToString(drMaterial[Material_Column.FILE_ID]),
                FileName = Convert.ToString(drMaterial[Material_Column.FILE_NAME]),
                FileType = Convert.ToString(drMaterial[Material_Column.FILE_TYPE]),
                FileSize = Convert.ToInt64(drMaterial[Material_Column.FILE_SIZE]),
                Description = Convert.ToString(drMaterial[Material_Column.DESCRIPTION]),
                //ObjId = Convert.ToString(drValue[Material_Column.OBJ_ID]),
                FilePath = Convert.ToString(drMaterial[Material_Column.FILE_PATH]),
                FileUrl = Convert.ToString(drMaterial[Material_Column.FILE_URL]),
                CreatedBy = Convert.ToString(drMaterial[Material_Column.CREATED_BY]),
                Created = Convert.ToDateTime(drMaterial[Material_Column.CREATED]),
                ModifiedBy = Convert.ToString(drMaterial[Material_Column.MODIFIED_BY]),
                Modified = Convert.ToDateTime(drMaterial[Material_Column.MODIFIED]),
                PLCOnly = drMaterial.Table.Columns.Contains(Material_Column.PLC_ONLY) && drMaterial[Material_Column.PLC_ONLY] != System.DBNull.Value && Convert.ToString(drMaterial[Material_Column.PLC_ONLY]) != string.Empty ? Convert.ToString(drMaterial[Material_Column.PLC_ONLY]) : "N",
            };
        }
        private IQueryable<Material> GetMaterialFilteredResult(IQueryable<Material> result, GetMaterialRequestModel model)
        {
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.SearchKey))
                {
                    var searchKey = model.SearchKey.ToLower();
                    result = result.Where(column => column.FileName != null && column.FileName.ToLower().Contains(searchKey));
                }
            }
            return result;
        }
        private IQueryable<Material> GetMaterialSortedResult(IQueryable<Material> result, string sortColumn, string sortDirection)
        {
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                if (!(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                    sortDirection = DatabaseOrderBy.ASC;

                sortColumn = sortColumn.ToLower();
                sortDirection = sortDirection.ToLower();
                var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

                //result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Name) : result.OrderByDescending(column => column.Name));
            }
            return result;
        }
        #endregion
    }
}
