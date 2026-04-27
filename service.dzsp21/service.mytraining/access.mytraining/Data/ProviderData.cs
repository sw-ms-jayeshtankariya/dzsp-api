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
using Database_Parameter = component.common.model.Struct.DatabaseCommonParam;
using Providers_Column = component.common.model.Struct.MyTraining.Database.Providers.Columns;
using Providers_Field = component.common.model.Struct.MyTraining.Database.Providers.Fields;
using Providers_Filter = component.common.model.Struct.MyTraining.Database.Providers.Filters;
using Providers_Parameters = component.common.model.Struct.MyTraining.Database.Providers.Parameters;
using Providers_SP = component.common.model.Struct.MyTraining.Database.Providers.StoredProcedures;
using ValuesList_ListName = component.common.model.Struct.MyTraining.Database.ValueList.ListNames;

namespace access.portal.Data
{
    public class ProviderData : DatabaseHelper, IProviderData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        private readonly IValueListData _valueListData;
        public ProviderData(IOracleRepository oracleRepository, IMapper mapper, IValueListData valueListData)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.MY_TRAINING_CONNECTION);
            _mapper = mapper;
            _valueListData = valueListData;
        }

        public async Task<int> AddAsync(Provider provider)
        {
            await _oracleRepository.Insert(Providers_SP.SP_CREATE_PROVIDER, CommandType.StoredProcedure, GetParametersFromModel(provider, false, true, false).ToArray(), 0);
            return 1;
        }
        public async Task<int> UpdateAsync(Provider provider)
        {
            await _oracleRepository.Update(Providers_SP.SP_UPDATE_PROVIDER, CommandType.StoredProcedure, GetParametersFromModel(provider, true, false, true).ToArray().ToArray());
            return 1;
        }
        public async Task<int> DeleteAsync(string providerId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Providers_Parameters.ID, Value = providerId },
            };
            await _oracleRepository.Delete(Providers_SP.SP_DELETE_PROVIDER, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }
        public async Task<GetProviderFilterResponseModel> GetFilterAsync()
        {
            var response = new GetProviderFilterResponseModel();
            var parameters = new OracleParameter[1] { new OracleParameter(Providers_Parameters.PROVIDERS_FILTERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) };
            var dtFilters = await Task.FromResult(_oracleRepository.GetDataTable(Providers_SP.SP_GET_PROVIDERS_FILTERS, CommandType.StoredProcedure, parameters));
            if (dtFilters != null && dtFilters.Rows.Count > 0)
            {
                var lstFilters = GetFilterListFromDataTable(dtFilters);
                response.Names = lstFilters.Where(filter => filter.Type == "NAME" && !string.IsNullOrEmpty(filter.Value)).OrderBy(filter => filter.Value).ToList();
                response.Codes = lstFilters.Where(filter => filter.Type == "CODE" && !string.IsNullOrEmpty(filter.Value)).OrderBy(filter => filter.Value).ToList();
                response.Contacts = lstFilters.Where(filter => filter.Type == "CONTACT" && !string.IsNullOrEmpty(filter.Value)).OrderBy(filter => filter.Value).ToList();
                response.Emails = lstFilters.Where(filter => filter.Type == "EMAIL" && !string.IsNullOrEmpty(filter.Value)).OrderBy(filter => filter.Value).ToList();
                response.Phones = lstFilters.Where(filter => filter.Type == "PHONE" && !string.IsNullOrEmpty(filter.Value)).OrderBy(filter => filter.Value).ToList();
                response.Locations = lstFilters.Where(filter => filter.Type == "LOCATION" && !string.IsNullOrEmpty(filter.Value)).OrderBy(filter => filter.Value).ToList();
                response.Types = lstFilters.Where(filter => filter.Type == ValuesList_ListName.TYPE).ToList();
            }
            return response;
        }
        public async Task<GetProviderResponseModel> GetAllAsync(GetProviderRequestModel model)
        {
            List<Provider> lstProviders = new List<Provider>();
            var count = 0;
            var parameters = new OracleParameter[1] { new OracleParameter(Providers_Parameters.PROVIDERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) };
            var dtProviders = await Task.FromResult(_oracleRepository.GetDataTable(Providers_SP.SP_GET_PROVIDERS, CommandType.StoredProcedure, parameters));
            if (dtProviders != null && dtProviders.Rows.Count > 0)
            {
                lstProviders = GetListFromDataTable(dtProviders);
                count = lstProviders.Count;
                if (model != null)
                {
                    var result = GetFilteredResult(lstProviders.AsQueryable(), model);
                    if (result != null)
                    {
                        count = result.Count();
                        result = GetSortedResult(result, model.SortColumn, model.SortDirection);
                        result = GetPaginationResult<Provider>(result, model.PageIndex, model.PageSize);
                        lstProviders = result.ToList();
                    }
                }
            }
            return new GetProviderResponseModel()
            {
                Data = _mapper.Map<List<ViewProviderModel>>(lstProviders),
                TotalRecords = count
            };
        }

        public async Task<GetProviderResponseModel> GetAllProvidersAsync(GetProviderRequestModel model)
        {
            List<Provider> lstProviders = new List<Provider>();
            var totalRecords = 0;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(Providers_Parameters.PROVIDERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter() { ParameterName = Database_Parameter.SEARCH_KEY, Value = Convert.ToString(model.SearchKey) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_COLUMN, Value = GetSortColumn(model.SortColumn, Providers_Field.CODE) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_DIRECTION, Value = GetSortDirection(model.SortDirection, DatabaseOrderBy.ASC) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_INDEX, Value = GetPageIndex(model.PageIndex) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_SIZE, Value = GetPageSize(model.PageSize) },
                new OracleParameter(Database_Parameter.TOTAL_RECORD, OracleDbType.Int32, ParameterDirection.Output)
            };

            if (model.Filters == null)
                model.Filters = new GetProviderFilterRequestModel();

            parameters.Add(new OracleParameter() { ParameterName = Providers_Filter.CODES, Value = GetCommaSeparatedValues(model.Filters.Codes) });
            parameters.Add(new OracleParameter() { ParameterName = Providers_Filter.NAMES, Value = GetCommaSeparatedValues(model.Filters.Names) });
            parameters.Add(new OracleParameter() { ParameterName = Providers_Filter.LOCATIONS, Value = GetCommaSeparatedValues(model.Filters.Locations) });
            parameters.Add(new OracleParameter() { ParameterName = Providers_Filter.CONTACTS, Value = GetCommaSeparatedValues(model.Filters.Contacts) });
            parameters.Add(new OracleParameter() { ParameterName = Providers_Filter.PHONES, Value = GetCommaSeparatedValues(model.Filters.Phones) });
            parameters.Add(new OracleParameter() { ParameterName = Providers_Filter.EMAILS, Value = GetCommaSeparatedValues(model.Filters.Emails) });
            parameters.Add(new OracleParameter() { ParameterName = Providers_Filter.TYPES, Value = GetCommaSeparatedValues(model.Filters.Types) });

            var dtProviders = await Task.FromResult(_oracleRepository.GetDataTable(Providers_SP.SP_GET_PROVIDERS, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtProviders != null && dtProviders.Rows.Count > 0)
            {
                lstProviders = GetListFromDataTable(dtProviders);
                totalRecords = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters.Find(param => param.ParameterName == Database_Parameter.TOTAL_RECORD).Value).Value);
            }
            return new GetProviderResponseModel()
            {
                Data = _mapper.Map<List<ViewProviderModel>>(lstProviders),
                TotalRecords = totalRecords
            };
        }

        public async Task<Provider> GetByIdAsync(string providerId)
        {
            Provider provider = null;
            var parameters = new List<OracleParameter> {
                new OracleParameter(Providers_Parameters.PROVIDERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) ,
                new OracleParameter() { ParameterName = Providers_Parameters.ID, Value = providerId }
            };
            var dtProviders = await Task.FromResult(_oracleRepository.GetDataTable(Providers_SP.SP_GET_PROVIDER_BY_ID, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtProviders != null && dtProviders.Rows.Count == 1)
            {
                provider = GetProviderFromDataRow(dtProviders.Rows[0]);
            }
            return provider;
        }

        public async Task<Provider> GetByCodeAsync(string providerCode)
        {
            Provider provider = null;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(Providers_Parameters.PROVIDERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) ,
                new OracleParameter() { ParameterName = Providers_Parameters.CODE, Value = providerCode }
            };

            var dtProviders = await Task.FromResult(_oracleRepository.GetDataTable(Providers_SP.SP_GET_PROVIDER_BY_CODE, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtProviders != null && dtProviders.Rows.Count == 1)
            {
                provider = GetProviderFromDataRow(dtProviders.Rows[0]);
            }
            return provider;
        }

        public async Task<int> GetCourseCountAsync(string providerId)
        {
            var count = 0;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter() { ParameterName = Providers_Parameters.ID, Value = providerId } ,
                new OracleParameter(Providers_Parameters.COURSES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) ,
            };

            var dtProviderCourses = await Task.FromResult(_oracleRepository.GetDataTable(Providers_SP.SP_GET_PROVIDER_COURSES, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtProviderCourses != null)
            {
                count = dtProviderCourses.Rows.Count;
            }
            return count;
        }

        public async Task<int> GetEmployeeCountAsync(string providerId)
        {
            var count = 0;
            var lstProviderEmployees = await GetAllEmployeeAsync(new GetProviderEmployeeRequestModel() { ParentId = providerId });
            if (lstProviderEmployees != null && lstProviderEmployees.Data != null)
            {
                count = lstProviderEmployees.Data.Count;
            }
            return count;
        }

        #region Employee
        public async Task<GetProviderEmployeeResponseModel> GetAllEmployeeAsync(GetProviderEmployeeRequestModel model)
        {
            List<ProviderEmployee> lstProviderEmployees = new List<ProviderEmployee>();
            var count = 0;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter() { ParameterName = Providers_Parameters.ID, Value = model.ParentId } ,
                new OracleParameter(Providers_Parameters.PROVIDER_EMPLOYEES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) ,
            };
            var dtProviderEmployees = await Task.FromResult(_oracleRepository.GetDataTable(Providers_SP.SP_GET_PROVIDER_EMPLOYEES, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtProviderEmployees != null && dtProviderEmployees.Rows.Count > 0)
            {
                lstProviderEmployees = GetEmployeeListFromDataTable(dtProviderEmployees);
                count = lstProviderEmployees.Count;
                if (model != null)
                {
                    var result = GetFilteredResult(lstProviderEmployees.AsQueryable(), model);
                    if (result != null)
                    {
                        count = result.Count();
                        result = GetSortedResult(result, model.SortColumn, model.SortDirection);
                        result = GetPaginationResult<ProviderEmployee>(result, model.PageIndex, model.PageSize);
                        lstProviderEmployees = result.ToList();
                    }
                }
            }
            return new GetProviderEmployeeResponseModel()
            {
                Data = _mapper.Map<List<ViewProviderEmployeeModel>>(lstProviderEmployees),
                TotalRecords = count
            };
        }
        public async Task<int> AddEmployeeAsync(AddProviderEmployeeRequestModel model, string createdBy)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Providers_Parameters.ID, Value = model.ProviderId },
                new OracleParameter(){ ParameterName = Providers_Parameters.EMPLOYEE_ID, Value = model.EmployeeId },
                new OracleParameter(){ ParameterName = Providers_Parameters.EMPLOYEE_CREATED_BY, Value = createdBy },
                new OracleParameter(){ ParameterName = Providers_Parameters.EMPLOYEE_CREATED, Value = DateTime.Now.Date },
            };
            await _oracleRepository.Insert(Providers_SP.SP_CREATE_PROVIDER_EMPLOYEE, CommandType.StoredProcedure, parameters.ToArray(), 0);
            return 1;
        }
        public async Task<ProviderEmployee> GetEmployeeAsync(string providerId, string employeeId)
        {
            ProviderEmployee providerEmployee = null;
            var parameters = new List<OracleParameter>();
            var spName = Providers_SP.SP_GET_PROVIDER_EMPLOYEES;
            if (!string.IsNullOrEmpty(providerId) && !string.IsNullOrEmpty(employeeId))
            {
                parameters.Add(new OracleParameter() { ParameterName = Providers_Parameters.ID, Value = providerId });
                parameters.Add(new OracleParameter() { ParameterName = Providers_Parameters.EMPLOYEE_ID, Value = employeeId });
            }
            else if (!string.IsNullOrEmpty(employeeId))
            {
                parameters.Add(new OracleParameter() { ParameterName = Providers_Parameters.EMPLOYEE_ID, Value = employeeId });
                spName = Providers_SP.SP_GET_EMPLOYEE_FOR_PROVIDER;
            }
            parameters.Add(new OracleParameter(Providers_Parameters.PROVIDER_EMPLOYEES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));

            var dtProviderEmployees = await Task.FromResult(_oracleRepository.GetDataTable(spName, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtProviderEmployees != null && dtProviderEmployees.Rows.Count > 0)
            {
                var lstProviderEmployees = GetEmployeeListFromDataTable(dtProviderEmployees);
                providerEmployee = lstProviderEmployees[0];
            }
            return providerEmployee;
        }
        public async Task<int> DeleteEmployeeAsync(string providerId, string employeeId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Providers_Parameters.ID, Value = providerId },
            };
            if (!string.IsNullOrEmpty(employeeId))
            {
                parameters.Add(new OracleParameter() { ParameterName = Providers_Parameters.EMPLOYEE_ID, Value = employeeId });
            }
            await _oracleRepository.Delete(Providers_SP.SP_DELETE_PROVIDER_EMPLOYEES, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }
        private List<ProviderEmployee> GetEmployeeListFromDataTable(DataTable dtProviderEmployees)
        {
            if (dtProviderEmployees == null || dtProviderEmployees.Rows.Count == 0)
                return null;

            return (from DataRow drProviderEmployee in dtProviderEmployees.Rows.Cast<DataRow>() select GetProviderEmployeeFromDataRow(drProviderEmployee)).ToList();
        }
        private ProviderEmployee GetProviderEmployeeFromDataRow(DataRow drProviderEmployee)
        {
            if (drProviderEmployee == null)
                return null;

            return new ProviderEmployee()
            {
                ProviderId = Convert.ToString(drProviderEmployee[Providers_Column.PROVIDER_ID]),
                EmployeeId = Convert.ToString(drProviderEmployee[Providers_Column.EMPLOYEE_ID]),
                FirstName = Convert.ToString(drProviderEmployee[Providers_Column.EMPLOYEE_FIRST_NAME]),
                LastName = Convert.ToString(drProviderEmployee[Providers_Column.EMPLOYEE_LAST_NAME]),
                PrimaryEmail = Convert.ToString(drProviderEmployee[Providers_Column.EMPLOYEE_EMAIL]),
                PhoneNumber = Convert.ToString(drProviderEmployee[Providers_Column.EMPLOYEE_PHONE]),
                Annex = Convert.ToString(drProviderEmployee[Providers_Column.EMPLOYEE_ANNEX]),
                AnnexDesc = Convert.ToString(drProviderEmployee[Providers_Column.EMPLOYEE_ANNEX_DESC]),
                Department = Convert.ToString(drProviderEmployee[Providers_Column.EMPLOYEE_DEPARTMENT]),
                JobPosition = Convert.ToString(drProviderEmployee[Providers_Column.EMPLOYEE_PLC]),
                Status = Convert.ToString(drProviderEmployee[Providers_Column.EMPLOYEE_STATUS])
            };
        }
        private IQueryable<ProviderEmployee> GetFilteredResult(IQueryable<ProviderEmployee> result, GetProviderEmployeeRequestModel model)
        {
            if (model != null)
            {

            }
            return result;
        }
        private IQueryable<ProviderEmployee> GetSortedResult(IQueryable<ProviderEmployee> result, string sortColumn, string sortDirection)
        {
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                if (!(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                    sortDirection = DatabaseOrderBy.ASC;

                sortColumn = sortColumn.ToLower();
                sortDirection = sortDirection.ToLower();
                var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

                if (sortColumn == Providers_Field.EMPLOYEE_ID.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.EmployeeId) : result.OrderByDescending(column => column.EmployeeId));
                else if (sortColumn == Providers_Field.LAST_NAME.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.LastName) : result.OrderByDescending(column => column.LastName));
                else
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.FirstName) : result.OrderByDescending(column => column.FirstName));
            }
            return result;
        }
        #endregion

        #region Helpers
        private List<OracleParameter> GetParametersFromModel(Provider provider, bool inlclueProviderId = false, bool includeCreatedBy = false, bool includeModifiedBy = false)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Providers_Parameters.CODE, Value = provider.Code },
                new OracleParameter(){ ParameterName = Providers_Parameters.NAME, Value = provider.Name },
                new OracleParameter(){ ParameterName = Providers_Parameters.CONTACT_ID, Value = provider.ContactId },
                new OracleParameter(){ ParameterName = Providers_Parameters.CONTACT, Value = provider.Contact },
                new OracleParameter(){ ParameterName = Providers_Parameters.PHONE, Value = provider.Phone },
                new OracleParameter(){ ParameterName = Providers_Parameters.EMAIL, Value = provider.Email },
                new OracleParameter(){ ParameterName = Providers_Parameters.TYPE, Value = provider.Type},
                new OracleParameter(){ ParameterName = Providers_Parameters.ADDRESS_LINE_1, Value = provider.AddressLine1 },
                new OracleParameter(){ ParameterName = Providers_Parameters.ADDRESS_LINE_2, Value = provider.AddressLine2 },
                new OracleParameter(){ ParameterName = Providers_Parameters.CITY, Value = provider.City },
                new OracleParameter(){ ParameterName = Providers_Parameters.STATE, Value = provider.State},
                new OracleParameter(){ ParameterName = Providers_Parameters.ZIP_CODE, Value = provider.ZipCode},
                new OracleParameter(){ ParameterName = Providers_Parameters.LOCATION, Value = provider.Location},
                new OracleParameter() { ParameterName = Providers_Parameters.NOTES, Value = provider.Notes },
            };

            if (includeCreatedBy)
                parameters.Add(new OracleParameter() { ParameterName = Providers_Parameters.CREATED_BY, Value = provider.LastModifiedBy });

            if (includeModifiedBy)
                parameters.Add(new OracleParameter() { ParameterName = Providers_Parameters.MODIFIED_BY, Value = provider.LastModifiedBy });

            if (inlclueProviderId)
                parameters.Add(new OracleParameter() { ParameterName = Providers_Parameters.ID, Value = provider.Id });

            return parameters;
        }
        private List<Provider> GetListFromDataTable(DataTable dtProviders)
        {
            if (dtProviders == null || dtProviders.Rows.Count == 0)
                return null;

            return (from DataRow drProvider in dtProviders.Rows.Cast<DataRow>() select GetProviderFromDataRow(drProvider)).ToList();
        }
        private Provider GetProviderFromDataRow(DataRow drProvider)
        {
            if (drProvider == null)
                return null;

            return new Provider()
            {
                Id = Convert.ToString(drProvider[Providers_Column.ID]),
                Code = Convert.ToString(drProvider[Providers_Column.CODE]).Trim(),
                Name = Convert.ToString(drProvider[Providers_Column.NAME]).Trim(),
                ContactId = Convert.ToString(drProvider[Providers_Column.CONTACT_ID]),
                Contact = Convert.ToString(drProvider[Providers_Column.CONTACT]).Trim(),
                Phone = Convert.ToString(drProvider[Providers_Column.PHONE]).Trim(),
                Email = Convert.ToString(drProvider[Providers_Column.EMAIL]).Trim(),
                TypeId = Convert.ToString(drProvider[Providers_Column.TYPE_ID]),
                Type = Convert.ToString(drProvider[Providers_Column.TYPE]),
                AddressLine1 = Convert.ToString(drProvider[Providers_Column.ADDRESS_LINE_1]).Trim(),
                AddressLine2 = Convert.ToString(drProvider[Providers_Column.ADDRESS_LINE_2]).Trim(),
                City = Convert.ToString(drProvider[Providers_Column.CITY]).Trim(),
                State = Convert.ToString(drProvider[Providers_Column.STATE]).Trim(),
                ZipCode = Convert.ToString(drProvider[Providers_Column.ZIP_CODE]).Trim(),
                Location = Convert.ToString(drProvider[Providers_Column.LOCATION]).Trim(),
                Courses = drProvider.Table.Columns.Contains(Providers_Column.COURSES) ? Convert.ToInt32(drProvider[Providers_Column.COURSES]) : 0,
                Employees = drProvider.Table.Columns.Contains(Providers_Column.EMPLOYEES) ? Convert.ToInt32(drProvider[Providers_Column.EMPLOYEES]) : 0,
                LastModifiedBy = Convert.ToString(drProvider[Providers_Column.LAST_MODIFIED_BY]),
                LastModifiedOn = Convert.ToDateTime(drProvider[Providers_Column.LAST_MODIFIED_ON]),
                Notes = Convert.ToString(drProvider[Providers_Column.NOTES]).Trim(),
            };
        }
        private IQueryable<Provider> GetFilteredResult(IQueryable<Provider> result, GetProviderRequestModel model)
        {
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.SearchKey))
                {
                    var searchKey = model.SearchKey.ToLower();
                    result = result.Where(column => (column.Code != null && column.Code.ToLower().Contains(searchKey))
                        || (column.Name != null && column.Name.ToLower().Contains(searchKey))
                        || (column.Location != null && column.Location.ToLower().Contains(searchKey)));
                }
                if (model.Filters != null)
                {
                    if (model.Filters.Codes?.Length > 0)
                    {
                        result = result.Where(column => column.Code != null && model.Filters.Codes.Any(value => value.ToLower() == column.Code.ToLower()));
                    }
                    if (model.Filters.Names?.Length > 0)
                    {
                        result = result.Where(column => column.Name != null && model.Filters.Names.Any(value => value.ToLower() == column.Name.ToLower()));
                    }
                    if (model.Filters.Locations?.Length > 0)
                    {
                        result = result.Where(column => column.Location != null && model.Filters.Locations.Any(value => value.ToLower() == column.Location.ToLower()));
                    }
                    if (model.Filters.Contacts?.Length > 0)
                    {
                        result = result.Where(column => column.Contact != null && model.Filters.Contacts.Any(value => value.ToLower() == column.Contact.ToLower()));
                    }
                    if (model.Filters.Phones?.Length > 0)
                    {
                        result = result.Where(column => column.Phone != null && model.Filters.Phones.Any(value => value.ToLower() == column.Phone.ToLower()));
                    }
                    if (model.Filters.Emails?.Length > 0)
                    {
                        result = result.Where(column => column.Email != null && model.Filters.Emails.Any(value => value.ToLower() == column.Email.ToLower()));
                    }
                    if (model.Filters.Types?.Length > 0)
                    {
                        result = result.Where(column => column.Type != null && model.Filters.Types.Any(value => value.ToLower() == column.Type.ToLower()));
                    }
                }
            }
            return result;
        }
        private IQueryable<Provider> GetSortedResult(IQueryable<Provider> result, string sortColumn, string sortDirection)
        {
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                if (!(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                    sortDirection = DatabaseOrderBy.ASC;

                sortColumn = sortColumn.ToLower();
                sortDirection = sortDirection.ToLower();
                var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

                if (sortColumn == Providers_Field.NAME.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Name) : result.OrderByDescending(column => column.Name));
                else
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Code) : result.OrderByDescending(column => column.Code));
            }
            return result;
        }
        #endregion
    }
}
