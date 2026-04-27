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

using static component.helper.EnumHelper;

using Database_Parameter = component.common.model.Struct.DatabaseCommonParam;
using Employee_Column = component.common.model.Struct.MyTraining.Database.Employees.Columns;
using Employee_Field = component.common.model.Struct.MyTraining.Database.Employees.Fields;
using Employee_Filter = component.common.model.Struct.MyTraining.Database.Employees.Filters;
using Employee_Parameter = component.common.model.Struct.MyTraining.Database.Employees.Parameters;
using Employee_SP = component.common.model.Struct.MyTraining.Database.Employees.StoredProcedures;
using ValuesList_ListName = component.common.model.Struct.MyTraining.Database.ValueList.ListNames;

namespace access.mytraining.Data
{
    public class EmployeeData : DatabaseHelper, IEmployeeData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        public EmployeeData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.MY_TRAINING_CONNECTION);
            _mapper = mapper;
        }

        public async Task<GetEmployeeFilterResponseModel> GetFilterAsync(GetEmployeeFilterModel model)
        {
            var response = new GetEmployeeFilterResponseModel();
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = Database_Parameter.DEPARTMENT_KEYS, Value = Convert.ToString(model.DepartmentKeys) },
                new OracleParameter(Employee_Parameter.EMPLOYEES_FILTERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };
            var dtFilters = await Task.FromResult(_oracleRepository.GetDataTable(Employee_SP.SP_GET_EMPLOYEES_FILTERS, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtFilters != null && dtFilters.Rows.Count > 0)
            {
                var lstFilters = GetFilterListFromDataTable(dtFilters);
                response.Annexes = lstFilters.Where(filter => filter.Type == ValuesList_ListName.ANNEX).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Departments = lstFilters.Where(filter => filter.Type == ValuesList_ListName.DEPARTMENT).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.PLCs = lstFilters.Where(filter => filter.Type == ValuesList_ListName.PLC).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Supervisors = lstFilters.Where(filter => filter.Type == ValuesList_ListName.SUPERVISOR).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Classes = lstFilters.Where(filter => filter.Type == ValuesList_ListName.CLASS).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
            }
            return response;
        }

        public async Task<GetEmployeeResponseModel> GetAllAsync(GetEmployeeRequestModel model)
        {
            List<Employee> lstEmployees = new();
            var totalRecords = 0;
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = Database_Parameter.SEARCH_KEY, Value = Convert.ToString(model.SearchKey) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_COLUMN, Value = GetSortColumn(model.SortColumn, Employee_Field.EMPLOYEE_NAME) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_DIRECTION, Value = GetSortDirection(model.SortDirection, DatabaseOrderBy.ASC) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_INDEX, Value = GetPageIndex(model.PageIndex) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_SIZE, Value = GetPageSize(model.PageSize) },
                new OracleParameter(Database_Parameter.TOTAL_RECORD, OracleDbType.Int32, ParameterDirection.Output),
                new OracleParameter(Employee_Parameter.EMPLOYEES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };
            if (model.Filters == null)
                model.Filters = new GetEmployeeFilterRequestModel();

            if ((model.Filters.Departments == null || model.Filters.Departments?.Length == 0) && model.Filters.CurrentUserDepartments != null)
                model.Filters.Departments = model.Filters.CurrentUserDepartments;

            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.ANNEXES, Value = GetCommaSeparatedValues(model.Filters.Annexes) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.DEPARTMENTS, Value = GetCommaSeparatedValues(model.Filters.Departments) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.PLCS, Value = GetCommaSeparatedValues(model.Filters.PLCs) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.SUPERVISORS, Value = GetCommaSeparatedValues(model.Filters.Supervisors) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.CLASSES, Value = GetCommaSeparatedValues(model.Filters.Classes) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.STATUS, Value = GetCommaSeparatedValues(model.Filters.Status) });


            var dtEmployees = await Task.FromResult(_oracleRepository.GetDataTable(Employee_SP.SP_GET_EMPLOYEES, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtEmployees != null && dtEmployees.Rows.Count > 0)
            {
                lstEmployees = GetEmployeeListFromDataTable(dtEmployees);
                totalRecords = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters.Find(param => param.ParameterName == Database_Parameter.TOTAL_RECORD).Value).Value);
            }
            return new GetEmployeeResponseModel()
            {
                Data = _mapper.Map<List<ViewEmployeeModel>>(lstEmployees),
                TotalRecords = totalRecords
            };
        }

        public async Task<ViewEmployeeModel> GetEmployeeDetailById(string employeeId)
        {
            Employee employee = new();
            List<OracleParameter> parameters = new()
            {
                new OracleParameter() { ParameterName = Employee_Parameter.EMPLOYEE_ID, Value = employeeId},
                new OracleParameter(Employee_Parameter.EMPLOYEES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtEmployee = await Task.FromResult(_oracleRepository.GetDataTable(Employee_SP.SP_GET_EMPLOYEE_BY_ID, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtEmployee != null && dtEmployee.Rows.Count > 0)
            {
                employee = GetEmployeeFromDataRow(dtEmployee.Rows[0]);
            }
            return _mapper.Map<ViewEmployeeModel>(employee);
        }

        #region Current Records
        public async Task<GetEmployeeCourseFilterResponseModel> GetCurrentRecordFilterAsync(string employeeId)
        {
            var response = new GetEmployeeCourseFilterResponseModel();
            List<OracleParameter> parameters = new()
            {
                new OracleParameter() { ParameterName = Employee_Parameter.EMPLOYEE_ID, Value = employeeId},
                new OracleParameter(Employee_Parameter.EMPLOYEES_RECORD_FILTERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtFilters = await Task.FromResult(_oracleRepository.GetDataTable(Employee_SP.SP_GET_EMPLOYEE_CURRENT_RECORD_FILTER, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtFilters != null && dtFilters.Rows.Count > 0)
            {
                var lstFilters = GetFilterListFromDataTable(dtFilters);
                response.CourseCodes = lstFilters.Where(filter => filter.Type == ValuesList_ListName.COURSE && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                response.CourseNames = lstFilters.Where(filter => filter.Type == ValuesList_ListName.COURSE && !string.IsNullOrWhiteSpace(filter.Value2.Trim())).DistinctBy(filter => filter.Value2).OrderBy(filter => filter.Value2).ToList();
                response.CourseClassifications = lstFilters.Where(filter => filter.Type == ValuesList_ListName.CLASSIFICATION && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Frequencies = lstFilters.Where(filter => filter.Type == ValuesList_ListName.FREQUENCY && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.RequiredTrainings = lstFilters.Where(filter => filter.Type == ValuesList_ListName.REQUIREDTRAINING && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Providers = lstFilters.Where(filter => filter.Type == ValuesList_ListName.PROVIDER && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Annexes = lstFilters.Where(filter => filter.Type == ValuesList_ListName.ANNEX && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Departments = lstFilters.Where(filter => filter.Type == ValuesList_ListName.DEPARTMENT && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.PLCs = lstFilters.Where(filter => filter.Type == ValuesList_ListName.PLC && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
            }
            return response;
        }
        public async Task<GetEmployeeCourseResponseModel> GetAllCurrentRecordsAsync(GetEmployeeCourseRequestModel model)
        {
            List<EmployeeCourse> lstCurrentRecords = new();
            int totalRecords = 0;

            List<OracleParameter> parameters = GetParametersFromModel(model, (int)EmployeeRecordEnum.Current);

            DataTable dtCurrentRecords = await Task.FromResult(_oracleRepository.GetDataTable(Employee_SP.SP_GET_EMPLOYEE_CURRENT_RECORDS, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtCurrentRecords != null && dtCurrentRecords.Rows.Count > 0)
            {
                lstCurrentRecords = GetCurrentRecordListFromDataTable(dtCurrentRecords);
                totalRecords = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters.Find(param => param.ParameterName == Database_Parameter.TOTAL_RECORD).Value).Value);
            }
            return new GetEmployeeCourseResponseModel()
            {
                Data = _mapper.Map<List<ViewEmployeeCourseModel>>(lstCurrentRecords),
                TotalRecords = totalRecords
            };
        }

        public async Task<EmployeeCourse> GetByIdAsync(string recordId, int type)
        {
            EmployeeCourse courseRecord = null;
            var parameters = new List<OracleParameter> {
                new OracleParameter(Employee_Parameter.EMPLOYEES_CURRENT_ARCHIVED_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) ,
                new OracleParameter() { ParameterName = Employee_Parameter.RECORD_ID, Value = recordId }
            };

            string SP = string.Empty;
            if ((int)EmployeeRecordEnum.Current == type)
            {
                SP = Employee_SP.SP_GET_EMPLOYEE_CURRENT_RECORDS_BYID;
            }
            else if ((int)EmployeeRecordEnum.Archived == type)
            {
                SP = Employee_SP.SP_GET_EMPLOYEE_ARCHIVED_RECORDS_BYID;
            }

            var dtCourseRecord = await Task.FromResult(_oracleRepository.GetDataTable(SP, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtCourseRecord != null && dtCourseRecord.Rows.Count == 1)
            {
                courseRecord = GetCurrentRecordFromDataRow(dtCourseRecord.Rows[0]);
            }
            return courseRecord;
        }
        public async Task<bool> DeleteAsync(string recordId, string userId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Employee_Parameter.RECORD_ID, Value = recordId },
                new OracleParameter(){ ParameterName = Employee_Parameter.USER_ID, Value = userId },
            };
            await _oracleRepository.Delete(Employee_SP.SP_DELETE_EMP_CURRENT_ARCHIVED_RECORD, CommandType.StoredProcedure, parameters.ToArray());
            return true;
        }
        #endregion

        #region Archived Records
        public async Task<GetEmployeeCourseFilterResponseModel> GetArchivedRecordFilterAsync(string employeeId)
        {
            var response = new GetEmployeeCourseFilterResponseModel();
            List<OracleParameter> parameters = new()
            {
                new OracleParameter() { ParameterName = Employee_Parameter.EMPLOYEE_ID, Value = employeeId},
                new OracleParameter(Employee_Parameter.EMPLOYEES_ARCHIVED_RECORD_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtFilters = await Task.FromResult(_oracleRepository.GetDataTable(Employee_SP.SP_GET_EMPLOYEE_ARCHIVED_RECORD_FILTER, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtFilters != null && dtFilters.Rows.Count > 0)
            {
                var lstFilters = GetFilterListFromDataTable(dtFilters);
                response.CourseCodes = lstFilters.Where(filter => filter.Type == ValuesList_ListName.COURSE && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                response.CourseNames = lstFilters.Where(filter => filter.Type == ValuesList_ListName.COURSE && !string.IsNullOrEmpty(filter.Value2.Trim())).DistinctBy(filter => filter.Value2).OrderBy(filter => filter.Value2).ToList();
                response.CourseClassifications = lstFilters.Where(filter => filter.Type == ValuesList_ListName.CLASSIFICATION && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Frequencies = lstFilters.Where(filter => filter.Type == ValuesList_ListName.FREQUENCY && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.RequiredTrainings = lstFilters.Where(filter => filter.Type == ValuesList_ListName.REQUIREDTRAINING && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Providers = lstFilters.Where(filter => filter.Type == ValuesList_ListName.PROVIDER && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Annexes = lstFilters.Where(filter => filter.Type == ValuesList_ListName.ANNEX && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Departments = lstFilters.Where(filter => filter.Type == ValuesList_ListName.DEPARTMENT && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.PLCs = lstFilters.Where(filter => filter.Type == ValuesList_ListName.PLC && !string.IsNullOrWhiteSpace(filter.Value.Trim())).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
            }
            return response;
        }
        public async Task<GetEmployeeCourseResponseModel> GetAllArchivedRecordsAsync(GetEmployeeCourseRequestModel model)
        {
            List<EmployeeCourse> lstCurrentRecords = new();
            int totalRecords = 0;

            List<OracleParameter> parameters = GetParametersFromModel(model, (int)EmployeeRecordEnum.Archived);

            DataTable dtCurrentRecords = await Task.FromResult(_oracleRepository.GetDataTable(Employee_SP.SP_GET_EMPLOYEE_ARCHIVED_RECORDS, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtCurrentRecords != null && dtCurrentRecords.Rows.Count > 0)
            {
                lstCurrentRecords = GetCurrentRecordListFromDataTable(dtCurrentRecords);
                totalRecords = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters.Find(param => param.ParameterName == Database_Parameter.TOTAL_RECORD).Value).Value);
            }
            return new GetEmployeeCourseResponseModel()
            {
                Data = _mapper.Map<List<ViewEmployeeCourseModel>>(lstCurrentRecords),
                TotalRecords = totalRecords
            };
        }

        #endregion

        #region Training Schedule
        public async Task<GetEmployeeScheduleResponseModel> GetAllScheduleRecordsAsync(GetEmployeeScheduleRequestModel model)
        {
            List<EmployeeSchedule> lstScheduleRecords = new();
            int totalRecords = 0;

            List<OracleParameter> parameters = new()
            {
                new OracleParameter() { ParameterName = Employee_Filter.EMPLOYEE_ID, Value = Convert.ToString(model.ParentId) },
                new OracleParameter() { ParameterName = Database_Parameter.SEARCH_KEY, Value = Convert.ToString(model.SearchKey) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_COLUMN, Value = GetSortColumn(model.SortColumn, Employee_Field.EMPLOYEE_NAME) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_DIRECTION, Value = GetSortDirection(model.SortDirection, DatabaseOrderBy.ASC) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_INDEX, Value = GetPageIndex(model.PageIndex) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_SIZE, Value = GetPageSize(model.PageSize) },
                new OracleParameter(Database_Parameter.TOTAL_RECORD, OracleDbType.Int32, ParameterDirection.Output),
                new OracleParameter(Employee_Parameter.EMPLOYEES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            DataTable dtScheduleRecords = await Task.FromResult(_oracleRepository.GetDataTable(Employee_SP.SP_GET_EMPLOYEE_SCHEDULE_RECORDS, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtScheduleRecords != null && dtScheduleRecords.Rows.Count > 0)
            {
                lstScheduleRecords = GetScheduleRecordListFromDataTable(dtScheduleRecords);
                totalRecords = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters.Find(param => param.ParameterName == Database_Parameter.TOTAL_RECORD).Value).Value);
            }
            return new GetEmployeeScheduleResponseModel()
            {
                Data = _mapper.Map<List<ViewEmployeeScheduleModel>>(lstScheduleRecords),
                TotalRecords = totalRecords
            };
        }

        #endregion

        private List<OracleParameter> GetParametersFromModel(GetEmployeeCourseRequestModel model, int type)
        {
            List<OracleParameter> parameters = new()
            {
                new OracleParameter() { ParameterName = Database_Parameter.SEARCH_KEY, Value = Convert.ToString(model.SearchKey) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_COLUMN, Value = GetSortColumn(model.SortColumn, Employee_Field.EMPLOYEE_NAME) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_DIRECTION, Value = GetSortDirection(model.SortDirection, DatabaseOrderBy.ASC) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_INDEX, Value = GetPageIndex(model.PageIndex) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_SIZE, Value = GetPageSize(model.PageSize) },
                new OracleParameter(Database_Parameter.TOTAL_RECORD, OracleDbType.Int32, ParameterDirection.Output),
            };
            if (type == (int)EmployeeRecordEnum.Current)
                parameters.Add(new OracleParameter(Employee_Parameter.CURRENT_RECORDS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            else if (type == (int)EmployeeRecordEnum.Archived)
                parameters.Add(new OracleParameter(Employee_Parameter.EMPLOYEES_ARCHIVED_RECORD_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));

            model.Filters ??= new GetEmployeeCourseFilterRequestModel();

            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.EMPLOYEE_ID, Value = model.ParentId });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.COURSE_CODES, Value = GetCommaSeparatedValues(model.Filters.CourseCodes) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.COURSE_NAMES, Value = GetCommaSeparatedValues(model.Filters.CourseNames) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.COURSE_CLASSIFICATIONS, Value = GetCommaSeparatedValues(model.Filters.CourseClassifications) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.PROVIDERS, Value = GetCommaSeparatedValues(model.Filters.Providers) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.ANNEXES, Value = GetCommaSeparatedValues(model.Filters.Annexes) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.DEPARTMENTS, Value = GetCommaSeparatedValues(model.Filters.Departments) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.PLCS, Value = GetCommaSeparatedValues(model.Filters.PLCs) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.FREQUENCIES, Value = GetCommaSeparatedValues(model.Filters.Frequencies) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.REQUIRED_TRAININGS, Value = GetCommaSeparatedValues(model.Filters.RequiredTrainings) });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.COMPLETION_START_DATE, Value = model.Filters.CompletionStartDate == null ? DBNull.Value : model.Filters.CompletionStartDate });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.COMPLETION_END_DATE, Value = model.Filters.CompletionEndDate == null ? DBNull.Value : model.Filters.CompletionEndDate });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.EXPIRATION_START_DATE, Value = model.Filters.ExpirationStartDate == null ? DBNull.Value : model.Filters.ExpirationStartDate });
            parameters.Add(new OracleParameter() { ParameterName = Employee_Filter.EXPIRATION_END_DATE, Value = model.Filters.ExpirationEndDate == null ? DBNull.Value : model.Filters.ExpirationEndDate });

            return parameters;
        }
        private List<Employee> GetEmployeeListFromDataTable(DataTable dtEmployees)
        {
            if (dtEmployees == null || dtEmployees.Rows.Count == 0)
                return null;

            return (from DataRow drEmployee in dtEmployees.Rows.Cast<DataRow>() select GetEmployeeFromDataRow(drEmployee)).ToList();
        }
        private Employee GetEmployeeFromDataRow(DataRow drEmployee)
        {
            if (drEmployee == null)
                return null;

            var employee = new Employee()
            {
                EmployeeId = Convert.ToString(drEmployee[Employee_Column.EMPLOYEE_ID]),
                EmployeeName = Convert.ToString(drEmployee[Employee_Column.EMPLOYEE_NAME]),
                AnnexId = Convert.ToString(drEmployee[Employee_Column.ANNEX_ID]),
                AnnexNo = Convert.ToString(drEmployee[Employee_Column.ANNEX_NO]),
                AnnexName = Convert.ToString(drEmployee[Employee_Column.ANNEX_NAME]),
                DepartmentId = Convert.ToString(drEmployee[Employee_Column.DEPARTMENT_ID]),
                DepartmentName = Convert.ToString(drEmployee[Employee_Column.DEPARTMENT_NAME]),
                PLCId = Convert.ToString(drEmployee[Employee_Column.PLC_ID]),
                PLCCode = Convert.ToString(drEmployee[Employee_Column.PLC_CODE]),
                PLCName = Convert.ToString(drEmployee[Employee_Column.PLC_NAME]),
                SupervisorId = Convert.ToString(drEmployee[Employee_Column.SUPERVISOR_ID]),
                SupervisorName = Convert.ToString(drEmployee[Employee_Column.SUPERVISOR_NAME]),
                Class = Convert.ToString(drEmployee[Employee_Column.CLASS]),
                StatusId = Convert.ToString(drEmployee[Employee_Column.STATUS_ID]),
                Email = drEmployee.Table.Columns.Contains(Employee_Column.EMAIL) ? Convert.ToString(drEmployee[Employee_Column.EMAIL]) : null,
                SecondaryEmail = drEmployee.Table.Columns.Contains(Employee_Column.SECONDARY_EMAIL) ? Convert.ToString(drEmployee[Employee_Column.SECONDARY_EMAIL]) : null,
                SecondaryEmailNotify = drEmployee.Table.Columns.Contains(Employee_Column.SECONDARY_EMAIL_NOTIFY) ? Convert.ToString(drEmployee[Employee_Column.SECONDARY_EMAIL_NOTIFY]) : "N",
                Contact = drEmployee.Table.Columns.Contains(Employee_Column.CONTACT) ? Convert.ToString(drEmployee[Employee_Column.CONTACT]) : null,
                OriginalHireDate = drEmployee.Table.Columns.Contains(Employee_Column.ORIGINAL_HIRE_DATE) ? Convert.ToDateTime(drEmployee[Employee_Column.ORIGINAL_HIRE_DATE]) : null,
                Organization = drEmployee.Table.Columns.Contains(Employee_Column.ORGANIZATION_NAME) ? Convert.ToString(drEmployee[Employee_Column.ORGANIZATION_NAME]) : null
            };

            if (employee.SecondaryEmailNotify.ToUpper() == "N")
                employee.SecondaryEmail = string.Empty;
                
            return employee;
        }

        private List<EmployeeCourse> GetCurrentRecordListFromDataTable(DataTable dtCurrentRecord)
        {
            if (dtCurrentRecord == null || dtCurrentRecord.Rows.Count == 0)
                return null;

            return (from DataRow drCurrentRecord in dtCurrentRecord.Rows.Cast<DataRow>() select GetCurrentRecordFromDataRow(drCurrentRecord)).ToList();
        }
        private EmployeeCourse GetCurrentRecordFromDataRow(DataRow drCurrentRecord)
        {
            if (drCurrentRecord == null)
                return null;

            return new EmployeeCourse()
            {
                Id = drCurrentRecord.Table.Columns.Contains(Employee_Column.EMPLOYEE_COURSE_ID) ? Convert.ToString(drCurrentRecord[Employee_Column.EMPLOYEE_COURSE_ID]) : string.Empty,
                CourseId = drCurrentRecord.Table.Columns.Contains(Employee_Column.COURSE_ID) ? Convert.ToString(drCurrentRecord[Employee_Column.COURSE_ID]) : string.Empty,
                AnnexId = drCurrentRecord.Table.Columns.Contains(Employee_Column.ANNEX_ID) ? Convert.ToString(drCurrentRecord[Employee_Column.ANNEX_ID]) : string.Empty,
                AnnexNo = drCurrentRecord.Table.Columns.Contains(Employee_Column.ANNEX_NO) ? Convert.ToString(drCurrentRecord[Employee_Column.ANNEX_NO]) : string.Empty,
                DepartmentId = drCurrentRecord.Table.Columns.Contains(Employee_Column.DEPARTMENT_ID) ? Convert.ToString(drCurrentRecord[Employee_Column.DEPARTMENT_ID]) : string.Empty,
                DepartmentName = drCurrentRecord.Table.Columns.Contains(Employee_Column.DEPARTMENT_DESCRIPTION) ? Convert.ToString(drCurrentRecord[Employee_Column.DEPARTMENT_DESCRIPTION]) : string.Empty,
                PLCCode = drCurrentRecord.Table.Columns.Contains(Employee_Column.PLC_CODE) ? Convert.ToString(drCurrentRecord[Employee_Column.PLC_CODE]) : string.Empty,
                Classification = drCurrentRecord.Table.Columns.Contains(Employee_Column.COURSE_CLASSIFICATION) ? Convert.ToString(drCurrentRecord[Employee_Column.COURSE_CLASSIFICATION]) : string.Empty,
                ClassificationId = drCurrentRecord.Table.Columns.Contains(Employee_Column.COURSE_CLASSIFICATION_ID) ? Convert.ToString(drCurrentRecord[Employee_Column.COURSE_CLASSIFICATION_ID]) : string.Empty,
                Code = drCurrentRecord.Table.Columns.Contains(Employee_Column.COURSE_CODE) ? Convert.ToString(drCurrentRecord[Employee_Column.COURSE_CODE]) : string.Empty,
                Frequency = drCurrentRecord.Table.Columns.Contains(Employee_Column.COURSE_FREQUENCY) ? Convert.ToString(drCurrentRecord[Employee_Column.COURSE_FREQUENCY]) : string.Empty,
                Location = drCurrentRecord.Table.Columns.Contains(Employee_Column.COURSE_LOCATION) ? Convert.ToString(drCurrentRecord[Employee_Column.COURSE_LOCATION]) : string.Empty,
                Name = drCurrentRecord.Table.Columns.Contains(Employee_Column.COURSE_NAME) ? Convert.ToString(drCurrentRecord[Employee_Column.COURSE_NAME]) : string.Empty,
                Provider = drCurrentRecord.Table.Columns.Contains(Employee_Column.COURSE_PROVIDER) ? Convert.ToString(drCurrentRecord[Employee_Column.COURSE_PROVIDER]) : string.Empty,
                ProviderId = drCurrentRecord.Table.Columns.Contains(Employee_Column.COURSE_PROVIDER_ID) ? Convert.ToString(drCurrentRecord[Employee_Column.COURSE_PROVIDER_ID]) : string.Empty,
                RequiredTraining = drCurrentRecord.Table.Columns.Contains(Employee_Column.REQUIRED_TRAINING) ? Convert.ToString(drCurrentRecord[Employee_Column.REQUIRED_TRAINING]) : string.Empty,
                CompletionDate = drCurrentRecord.Table.Columns.Contains(Employee_Column.COMPLETION_DATE) ? (drCurrentRecord[Employee_Column.COMPLETION_DATE] != DBNull.Value ? Convert.ToDateTime(drCurrentRecord[Employee_Column.COMPLETION_DATE]) : null) : null,
                ExpirationDate = drCurrentRecord.Table.Columns.Contains(Employee_Column.EXPIRATION_DATE) ? (drCurrentRecord[Employee_Column.EXPIRATION_DATE] != DBNull.Value ? Convert.ToDateTime(drCurrentRecord[Employee_Column.EXPIRATION_DATE]) : null) : null,
                CreatedDate = drCurrentRecord.Table.Columns.Contains(Employee_Column.CREATED_DATE) ? Convert.ToDateTime(drCurrentRecord[Employee_Column.CREATED_DATE]) : null,
                EmployeeName = drCurrentRecord.Table.Columns.Contains(Employee_Column.EMPLOYEE_FULLNAME) ? Convert.ToString(drCurrentRecord[Employee_Column.EMPLOYEE_FULLNAME]) : string.Empty,
                FileId = drCurrentRecord.Table.Columns.Contains(Employee_Column.FILE_ID) ? Convert.ToString(drCurrentRecord[Employee_Column.FILE_ID]) : string.Empty,
                FileName = drCurrentRecord.Table.Columns.Contains(Employee_Column.FILE_NAME) ? Convert.ToString(drCurrentRecord[Employee_Column.FILE_NAME]) : string.Empty,
                FilePath = drCurrentRecord.Table.Columns.Contains(Employee_Column.FILE_PATH) ? Convert.ToString(drCurrentRecord[Employee_Column.FILE_PATH]) : string.Empty,
                Attachment = drCurrentRecord.Table.Columns.Contains(Employee_Column.COURSE_ATTACHMENT) ? Convert.ToString(drCurrentRecord[Employee_Column.COURSE_ATTACHMENT]) : string.Empty,
                FrequencyValue = drCurrentRecord.Table.Columns.Contains(Employee_Column.COURSE_FREQUENCY_VALUE) ? Convert.ToString(drCurrentRecord[Employee_Column.COURSE_FREQUENCY_VALUE]) : string.Empty,
            };
        }


        private List<EmployeeSchedule> GetScheduleRecordListFromDataTable(DataTable dtScheduleRecord)
        {
            if (dtScheduleRecord == null || dtScheduleRecord.Rows.Count == 0)
                return null;

            return (from DataRow drScheduleRecord in dtScheduleRecord.Rows.Cast<DataRow>() select GetScheduleRecordFromDataRow(drScheduleRecord)).ToList();
        }
        private EmployeeSchedule GetScheduleRecordFromDataRow(DataRow drScheduleRecord)
        {
            if (drScheduleRecord == null)
                return null;

            return new EmployeeSchedule()
            {
                EmployeeId = Convert.ToString(drScheduleRecord[Employee_Column.EMPLOYEE_ID]),
                Classification = Convert.ToString(drScheduleRecord[Employee_Column.COURSE_CLASSIFICATION]),
                ClassificationId = Convert.ToString(drScheduleRecord[Employee_Column.COURSE_CLASSIFICATION_ID]),
                Code = Convert.ToString(drScheduleRecord[Employee_Column.COURSE_CODE]),
                Id = Convert.ToString(drScheduleRecord[Employee_Column.SCHEDULE_ID]),
                CourseId = Convert.ToString(drScheduleRecord[Employee_Column.COURSE_ID]),
                Location = Convert.ToString(drScheduleRecord[Employee_Column.CSC_LOCATION]),
                Name = Convert.ToString(drScheduleRecord[Employee_Column.CRS_FULL_DESC]),
                Requirement = Convert.ToString(drScheduleRecord[Employee_Column.MANDATORY]),
                CourseDescription = Convert.ToString(drScheduleRecord[Employee_Column.CRS_DESC]),
                RosterId = Convert.ToString(drScheduleRecord[Employee_Column.ROSTER_ID]),
                ScheduleDate = Convert.ToString(drScheduleRecord[Employee_Column.SCHEDULE_DATE])
            };
        }

    }
}
