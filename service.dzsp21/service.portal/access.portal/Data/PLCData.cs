using access.portal.Interface;

using AutoMapper;

using component.common.model.Struct;
using component.helper;
using component.repository;

using model.portal;

using Oracle.ManagedDataAccess.Client;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

using PLC_Column = component.common.model.Struct.EPortal.Database.PLC.DBColumns;
using PLC_Parameter = component.common.model.Struct.EPortal.Database.PLC.Parameters;
using PLC_SP = component.common.model.Struct.EPortal.Database.PLC.StoredProcedures;

namespace access.portal.Data
{
    public class PLCData : DatabaseHelper, IPLCData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        public PLCData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
            _mapper = mapper;
        }

        public async Task<GetPLCResponseModel> GetAllAsync(GetPLCRequestModel model)
        {
            List<db.portal.Entity.PLC> lstPLCs = new List<db.portal.Entity.PLC>();
            var count = 0;
            var refparameters = new OracleParameter[1];
            refparameters[0] = (new OracleParameter(PLC_Parameter.PLC_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            DataTable dtPLC = await Task.FromResult(_oracleRepository.GetDataTable(PLC_SP.SP_GET_PLCS, CommandType.StoredProcedure, refparameters));
            if (dtPLC != null && dtPLC.Rows.Count > 0)
            {
                lstPLCs = GetListFromDataTable(dtPLC);
                count = lstPLCs.Count();
                if (model != null)
                {
                    var result = GetFilteredResult(lstPLCs.AsQueryable(), model);
                    if (result != null)
                    {
                        count = result.Count();
                        result = GetSortedResult(result, model.SortColumn, model.SortDirection);
                        result = GetPaginationResult<db.portal.Entity.PLC>(result, model.PageIndex, model.PageSize);
                        lstPLCs = result.ToList();
                    }
                }
            }

            return new GetPLCResponseModel()
            {
                Data = _mapper.Map<List<ViewPLCModel>>(lstPLCs),
                TotalRecords = count
            };
        }

        #region Helpers
        private List<db.portal.Entity.PLC> GetListFromDataTable(DataTable dtPLC)
        {
            if (dtPLC == null || dtPLC.Rows.Count == 0)
                return null;

            return (from DataRow drPLC in dtPLC.Rows.Cast<DataRow>() select GetPLCFromDataRow(drPLC)).ToList();
        }
        private db.portal.Entity.PLC GetPLCFromDataRow(DataRow drPLC)
        {
            if (drPLC == null)
                return null;

            return new db.portal.Entity.PLC()
            {
                PLCId = Convert.ToString(drPLC[PLC_Column.ID]),
                PLCCode = Convert.ToString(drPLC[PLC_Column.CODE]),
                PLCName = $"{Convert.ToString(drPLC[PLC_Column.CODE])} - {Convert.ToString(drPLC[PLC_Column.NAME])}",
                //JobDesciption = Convert.ToString(drPLC[PLC_Column.JOB_DESCRIPTION]),
                AnnexId = Convert.ToString(drPLC[PLC_Column.ANNEX_ID]),
                AnnexName = $"{Convert.ToString(drPLC[PLC_Column.ANNEX_NO])} - {Convert.ToString(drPLC[PLC_Column.ANNEX_NAME])}",
                DepartmentId = Convert.ToString(drPLC[PLC_Column.DEPARTMENT_ID]),
                DepartmentName = $"{Convert.ToString(drPLC[PLC_Column.ANNEX_NO])} - {Convert.ToString(drPLC[PLC_Column.DEPARTMENT_NAME])}",
                Archive = Convert.ToString(drPLC[PLC_Column.DEPARTMENT_NAME]),
            };
        }
        private IQueryable<db.portal.Entity.PLC> GetFilteredResult(IQueryable<db.portal.Entity.PLC> result, GetPLCRequestModel model)
        {
            if (!string.IsNullOrEmpty(model.SearchKey))
            {
                var searchKey = model.SearchKey.ToLower();
                result = result.Where(column => column.PLCName != null && column.PLCName.ToLower().Contains(searchKey));
            }
            if (model.Filters != null)
            {
                if (model.Filters.Departments?.Length > 0)
                {
                    result = result.Where(column => column.DepartmentId != null && model.Filters.Departments.Any(value => value.ToLower() == column.DepartmentId.ToLower()));
                }
            }
            return result;
        }
        private IQueryable<db.portal.Entity.PLC> GetSortedResult(IQueryable<db.portal.Entity.PLC> result, string sortColumn, string sortDirection)
        {
            if (string.IsNullOrEmpty(sortDirection) || !(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                sortDirection = DatabaseOrderBy.ASC;

            sortDirection = sortDirection.ToLower();
            var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

            switch (sortColumn)
            {
                default:
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.PLCName) : result.OrderByDescending(column => column.PLCName));
                    break;
            }
            return result;
        }
        #endregion
    }
}
