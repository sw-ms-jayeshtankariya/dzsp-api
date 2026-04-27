using access.portal.Interface;

using AutoMapper;

using component.common.model.Struct;
using component.helper;
using component.helper.Interface;
using component.repository;

using db.portal.Entity;

using model.portal;

using Oracle.ManagedDataAccess.Client;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

using Departments_Column = component.common.model.Struct.EPortal.Database.Departments.DBColumns;
using Departments_Parameter = component.common.model.Struct.EPortal.Database.Departments.Parameters;
using Departments_SP = component.common.model.Struct.EPortal.Database.Departments.StoredProcedures;

namespace access.portal.Data
{
    public class DepartmentData : DatabaseHelper, IDepartmentData
    {
        private readonly IOracleRepository _oracleRepository;
        public readonly List<Department> department = new List<Department>();
        private readonly IMapper _mapper;
        private readonly ICryptographyHelper _cryptographyHelper;
        public DepartmentData(IOracleRepository oracleRepository, IMapper mapper, ICryptographyHelper cryptographyHelper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
            _mapper = mapper;
            _cryptographyHelper = cryptographyHelper;
        }

        public async Task<GetDepartmentResponseModel> GetAllAsync(GetDepartmentRequestModel model)
        {
            List<Department> lstDepartments = new List<Department>();
            var count = 0;
            var refparameters = new OracleParameter[1];
            refparameters[0] = (new OracleParameter(Departments_Parameter.ANXDEP_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            DataTable dtDepartments = await Task.FromResult(_oracleRepository.GetDataTable(Departments_SP.GET_DEPARTMENTS, CommandType.StoredProcedure, refparameters));
            if (dtDepartments != null && dtDepartments.Rows.Count > 0)
            {
                lstDepartments = GetListFromDataTable(dtDepartments);
                count = lstDepartments.Count();
                if (model != null)
                {
                    var result = GetFilteredResult(lstDepartments.AsQueryable(), model);
                    if (result != null)
                    {
                        count = result.Count();
                        result = GetSortedResult(result, model.SortColumn, model.SortDirection);
                        result = GetPaginationResult<Department>(result, model.PageIndex, model.PageSize);
                        lstDepartments = result.ToList();
                    }
                }
            }

            return new GetDepartmentResponseModel()
            {
                Data = _mapper.Map<List<ViewDepartmentModel>>(lstDepartments),
                TotalRecords = count
            };
        }

        #region Helpers
        private List<Department> GetListFromDataTable(DataTable dtDepartments)
        {
            if (dtDepartments == null || dtDepartments.Rows.Count == 0)
                return null;

            return (from DataRow drDepartment in dtDepartments.Rows.Cast<DataRow>() select GetDepartmentFromDataRow(drDepartment)).ToList();
        }
        private Department GetDepartmentFromDataRow(DataRow drDepartment)
        {
            if (drDepartment == null)
                return null;

            return new Department()
            {
                AnnexId = Convert.ToString(drDepartment[Departments_Column.ANX_KEY]),
                AnnexNo = Convert.ToString(drDepartment[Departments_Column.ANX_NO]),
                AnnexDescription = Convert.ToString(drDepartment[Departments_Column.ANX_DESCRIPTION]),
                DepartmentId = Convert.ToString(drDepartment[Departments_Column.DEP_KEY]),
                DepartmentDescription = Convert.ToString(drDepartment[Departments_Column.DEP_DESCRIPTION]),
                AnnexDepartment = Convert.ToString(drDepartment[Departments_Column.ANX_DEP]),
                Active = drDepartment.Table.Columns.Contains(Departments_Column.DEP_ACTIVE) ? Convert.ToString(drDepartment[Departments_Column.DEP_ACTIVE]) : "Y",
                DepartmentCRN = drDepartment.Table.Columns.Contains(Departments_Column.DEP_CRN) ? Convert.ToString(drDepartment[Departments_Column.DEP_CRN]) : string.Empty
            };
        }
        private IQueryable<Department> GetFilteredResult(IQueryable<Department> result, GetDepartmentRequestModel model)
        {
            if (!string.IsNullOrEmpty(model.SearchKey))
            {

            }
            if (model.Filters != null)
            {
                if (model.Filters.Annex?.Length > 0)
                {
                    result = result.Where(column => column.AnnexId != null && model.Filters.Annex.Any(value => column.AnnexId.ToLower().Contains(value.ToLower())));
                }
            }
            return result;
        }
        private IQueryable<Department> GetSortedResult(IQueryable<Department> result, string sortColumn, string sortDirection)
        {
            if (string.IsNullOrEmpty(sortDirection) || !(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                sortDirection = DatabaseOrderBy.ASC;

            sortDirection = sortDirection.ToLower();
            var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

            //switch (sortColumn)
            //{
            //    case Departments_Column.ANX_KEY:
            //        result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexId) : result.OrderByDescending(column => column.AnnexId));
            //        break;
            //    case Departments_Column.ANX_NO:
            //        result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexNo) : result.OrderByDescending(column => column.AnnexNo));
            //        break;
            //    case Departments_Column.ANX_DESCRIPTION:
            //        result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexDescription) : result.OrderByDescending(column => column.AnnexDescription));
            //        break;
            //    case Departments_Column.DEP_KEY:
            //        result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.DepartmentId) : result.OrderByDescending(column => column.DepartmentId));
            //        break;
            //    case Departments_Column.DEP_DESCRIPTION:
            result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.DepartmentDescription) : result.OrderByDescending(column => column.DepartmentDescription));
            //        break;
            //    case Departments_Column.ANX_DEP:
            //        result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexDepartment) : result.OrderByDescending(column => column.AnnexDepartment));
            //        break;
            //    default:
            //        result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.DepartmentId) : result.OrderByDescending(column => column.DepartmentId));
            //        break;
            //}
            return result;
        }
        #endregion
    }
}
