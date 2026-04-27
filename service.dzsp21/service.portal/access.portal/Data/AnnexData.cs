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

using Annexs_Column = component.common.model.Struct.EPortal.Database.Annexs.DBColumns;
using Annexs_Parameter = component.common.model.Struct.EPortal.Database.Annexs.Parameters;
using Annexs_SP = component.common.model.Struct.EPortal.Database.Annexs.StoredProcedures;

namespace access.portal.Data
{
    public class AnnexData : DatabaseHelper, IAnnexData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        public AnnexData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
            _mapper = mapper;
        }

        public async Task<GetAnnexResponseModel> GetAllAsync(GetAnnexRequestModel model)
        {
            List<Annex> lstAnnexs = new List<Annex>();
            var count = 0;
            var refparameters = new OracleParameter[1];
            refparameters[0] = (new OracleParameter(Annexs_Parameter.ANX_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            DataTable dtUsers = await Task.FromResult(_oracleRepository.GetDataTable(Annexs_SP.GET_ANNEXES, CommandType.StoredProcedure, refparameters));
            if (dtUsers != null && dtUsers.Rows.Count > 0)
            {
                lstAnnexs = GetListFromDataTable(dtUsers);
                count = lstAnnexs.Count;
                if (model != null)
                {
                    var result = GetFilteredResult(lstAnnexs.AsQueryable(), model.SearchKey);
                    if (result != null)
                    {
                        count = result.Count();
                        result = GetSortedResult(result, model.SortColumn, model.SortDirection);
                        result = GetPaginationResult<Annex>(result, model.PageIndex, model.PageSize);
                        lstAnnexs = result.ToList();
                    }
                }
            }

            return new GetAnnexResponseModel()
            {
                Data = _mapper.Map<List<ViewAnnexModel>>(lstAnnexs),
                TotalRecords = count
            };
        }

        #region Helpers
        private List<Annex> GetListFromDataTable(DataTable dtAnnexs)
        {
            if (dtAnnexs == null || dtAnnexs.Rows.Count == 0)
                return null;

            return (from DataRow drAnnex in dtAnnexs.Rows.Cast<DataRow>() select GetAnnexFromDataRow(drAnnex)).ToList();
        }
        private Annex GetAnnexFromDataRow(DataRow drAnnex)
        {
            if (drAnnex == null)
                return null;

            return new Annex()
            {
                AnnexId = Convert.ToString(drAnnex[Annexs_Column.ANX_KEY]),
                AnnexNo = Convert.ToString(drAnnex[Annexs_Column.ANX_NO]),
                AnnexDescription = Convert.ToString(drAnnex[Annexs_Column.ANX_DESCRIPTION]),
                Annexs = Convert.ToString(drAnnex[Annexs_Column.ANNEXS]),
            };
        }
        private IQueryable<Annex> GetFilteredResult(IQueryable<Annex> result, string searchkey)
        {
            if (!string.IsNullOrEmpty(searchkey))
            {
                result = result.Where(column => column.AnnexId.Contains(searchkey) || column.AnnexNo.Contains(searchkey)
                    || column.AnnexDescription.Contains(searchkey) || column.Annexs.Contains(searchkey));
            }
            return result;
        }
        private IQueryable<Annex> GetSortedResult(IQueryable<Annex> result, string sortColumn, string sortDirection)
        {
            if (string.IsNullOrEmpty(sortDirection) || !(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                sortDirection = DatabaseOrderBy.ASC;

            sortDirection = sortDirection.ToLower();
            var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

            //switch (sortColumn)
            //{
            //    case Annexs_Column.ANX_KEY:
            //        result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexId) : result.OrderByDescending(column => column.AnnexId));
            //        break;
            //    case Annexs_Column.ANX_NO:
            //        result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexNo) : result.OrderByDescending(column => column.AnnexNo));
            //        break;
            //    case Annexs_Column.ANX_DESCRIPTION:
            //        result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexDescription) : result.OrderByDescending(column => column.AnnexDescription));
            //        break;
            //    case Annexs_Column.ANNEXS:
            result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Annexs) : result.OrderByDescending(column => column.Annexs));
            //        break;
            //    default:
            //        result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexId) : result.OrderByDescending(column => column.AnnexId));
            //        break;
            //}
            return result;
        }
        #endregion
    }
}
