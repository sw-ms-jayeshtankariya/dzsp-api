using access.mytraining.Interface;
using AutoMapper;
using component.common.model;
using component.common.model.Struct;
using component.helper;
using component.repository;
using db.mytraining.Entity;
using model.mytraining;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Course_Column = component.common.model.Struct.MyTraining.Database.Courses.Columns;
using Course_Employee_Column = component.common.model.Struct.MyTraining.Database.CourseEmployees.Columns;
using Course_Employee_Parameter = component.common.model.Struct.MyTraining.Database.CourseEmployees.Parameters;
using Course_Employee_SP = component.common.model.Struct.MyTraining.Database.CourseEmployees.StoredProcedures;
using Course_Field = component.common.model.Struct.MyTraining.Database.Courses.Fields;
using Course_Parameter = component.common.model.Struct.MyTraining.Database.Courses.Parameters;
using Course_SP = component.common.model.Struct.MyTraining.Database.Courses.StoredProcedures;
using Database_Parameter = component.common.model.Struct.DatabaseCommonParam;
using ValuesList_ListName = component.common.model.Struct.MyTraining.Database.ValueList.ListNames;

namespace access.mytraining.Data
{
    public class CourseData : DatabaseHelper, ICourseData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        private readonly IProviderData _providerData;
        private readonly IScheduleData _scheduleData;
        public CourseData(IOracleRepository oracleRepository, IMapper mapper, IProviderData providerData, IScheduleData scheduleData)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.MY_TRAINING_CONNECTION);
            _mapper = mapper;
            _providerData = providerData;
            _scheduleData = scheduleData;
        }

        #region Course

        public async Task<object> AddAsync(AddUpdateCourseRequestModel model, string createdBy, string archive)
        {
            var result = await _oracleRepository.GetScalarValue(Course_SP.SP_INSERT_COURSE, CommandType.StoredProcedure, GetParameters(model, true, createdBy, archive).ToArray());
            if (result != null && !string.IsNullOrEmpty(Convert.ToString(result)))
            {
                var courseId = Convert.ToString(result);

                await AddMultipleAlternate(courseId, model.AlternateCourses);
                await AddMultiplePLC(courseId, model.JobPositions);
                await AddMultipleProviders(courseId, model.Providers, model.Provider);
            }
            return result;
        }
        public async Task<int> UpdateAsync(AddUpdateCourseRequestModel model, string lastModifiedBy, string archive, bool fullUpdate, Course oldCourse)
        {
            await _oracleRepository.Update(Course_SP.SP_UPDATE_COURSE, CommandType.StoredProcedure, GetParameters(model, false, lastModifiedBy, archive).ToArray());

            if (fullUpdate)
            {
                var courseId = model.Id;

                var dbJobPositions = oldCourse.JobPositions != null ? oldCourse.JobPositions : new string[0];
                var deletedJobPositions = dbJobPositions.Except(model.JobPositions).ToArray();

                if (deletedJobPositions != null && deletedJobPositions.Length > 0)
                    await DeletePLCAsync(string.Join(",", deletedJobPositions), courseId);

                var newJobPositions = model.JobPositions.Except(dbJobPositions).ToArray();
                await AddMultiplePLC(courseId, newJobPositions);


                var dbAlternateCourses = oldCourse.AlternateCourses != null ? oldCourse.AlternateCourses : new string[0];
                var deletedAlternateCourses = dbAlternateCourses.Except(model.AlternateCourses).ToArray();

                if (deletedAlternateCourses != null && deletedAlternateCourses.Length > 0)
                    await DeleteAlternateAsync(string.Join(",", deletedAlternateCourses), courseId);

                var newAlternateCourses = model.AlternateCourses.Except(dbAlternateCourses).ToArray();
                await AddMultipleAlternate(courseId, newAlternateCourses);

                var dbCourseProviders = oldCourse.Providers != null ? oldCourse.Providers : new string[0];
                var deletedProviders = dbCourseProviders.Except(model.Providers).ToArray();

                if (deletedProviders != null && deletedProviders.Length > 0)
                    await DeleteProviderAsync(string.Join(",", deletedProviders), courseId);

                var newProviders = model.Providers.Except(dbCourseProviders).ToArray();
                await AddMultipleProviders(courseId, newProviders, model.Provider);
            }

            return 1;
        }
        public async Task<GetCourseFilterResponseModel> GetFilterAsync()
        {
            var response = new GetCourseFilterResponseModel();
            var parameters = new OracleParameter[1] { new OracleParameter(Course_Parameter.COURSES_FILTERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) };
            var dtFilters = await Task.FromResult(_oracleRepository.GetDataTable(Course_SP.SP_GET_COURSES_FILTERS, CommandType.StoredProcedure, parameters));
            if (dtFilters != null && dtFilters.Rows.Count > 0)
            {
                var lstFilters = GetFilterListFromDataTable(dtFilters);
                response.Providers = lstFilters.Where(filter => filter.Type == ValuesList_ListName.PROVIDER && !string.IsNullOrEmpty(filter.Value.Trim())).Select(filter => new FilterValueModel() { Id = filter.Id, Value = filter.Value.Trim() }).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Classifications = lstFilters.Where(filter => filter.Type == ValuesList_ListName.CLASSIFICATION).OrderBy(filter => filter.Value).ToList();
                response.Frequencies = lstFilters.Where(filter => filter.Type == ValuesList_ListName.FREQUENCY).OrderBy(filter => filter.Value).ToList();
            }
            response.Status = new List<FilterValueModel>() { new FilterValueModel() { Id = "N", Value = ACTIVE }, new FilterValueModel() { Id = "Y", Value = ARCHIVED } };
            return response;
        }

        public async Task<GetCourseResponseModel> GetAllCoursesAsync(GetCourseRequestModel model)
        {
            List<Course> lstCourses = new List<Course>();
            var totalRecords = 0;
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = Database_Parameter.SEARCH_KEY, Value = Convert.ToString(model.SearchKey) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_COLUMN, Value = GetSortColumn(model.SortColumn, Course_Field.CODE) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_DIRECTION, Value = GetSortDirection(model.SortDirection, DatabaseOrderBy.ASC) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_INDEX, Value = GetPageIndex(model.PageIndex) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_SIZE, Value = GetPageSize(model.PageSize) },
                new OracleParameter(Database_Parameter.TOTAL_RECORD, OracleDbType.Int32, ParameterDirection.Output),
                new OracleParameter(Course_Parameter.COURSES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };
            if (model.Filters == null)
                model.Filters = new GetCourseFilterRequestModel();

            parameters.Add(new OracleParameter() { ParameterName = Course_Parameter.PROVIDER_IDS, Value = GetCommaSeparatedValues(model.Filters.Providers) });
            parameters.Add(new OracleParameter() { ParameterName = Course_Parameter.FREQUENCY_IDS, Value = GetCommaSeparatedValues(model.Filters.Frequencies) });
            parameters.Add(new OracleParameter() { ParameterName = Course_Parameter.CLASSIFICATION_IDS, Value = GetCommaSeparatedValues(model.Filters.Classifications) });
            parameters.Add(new OracleParameter() { ParameterName = Course_Parameter.STATUS, Value = GetCommaSeparatedValues(model.Filters.Status) });
            parameters.Add(new OracleParameter() { ParameterName = Course_Parameter.IS_GET_ALL_BASIC_COURSE_DETAILS, Value = !string.IsNullOrEmpty(model.Filters.IsGetAllBasicCourseDetails) ? model.Filters.IsGetAllBasicCourseDetails : "N" });

            var dtCourses = await Task.FromResult(_oracleRepository.GetDataTable(Course_SP.SP_GET_COURSES, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtCourses != null && dtCourses.Rows.Count > 0)
            {
                lstCourses = GetCourseListFromDataTable(dtCourses);
                totalRecords = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters.Find(param => param.ParameterName == Database_Parameter.TOTAL_RECORD).Value).Value);
            }
            return new GetCourseResponseModel()
            {
                Data = _mapper.Map<List<ViewCourseModel>>(lstCourses),
                TotalRecords = totalRecords
            };
        }
        public async Task<GetCourseResponseModel> GetAllCoursesByProviderAsync(GetCourseRequestModel model)
        {
            List<Course> lstCourses = new List<Course>();
            var count = 0;
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = Course_Parameter.COURSE_PROVIDER_ID, Value = model.ProviderId },
                new OracleParameter(Course_Parameter.COURSES_PRV_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtCourses = await Task.FromResult(_oracleRepository.GetDataTable(Course_SP.SP_GET_COURSES_PROVIDER_ID, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtCourses != null && dtCourses.Rows.Count > 0)
            {
                lstCourses = GetCourseListFromDataTable(dtCourses);
                var result = GetCourseFilteredResult(lstCourses.AsQueryable(), model);
                if (result != null)
                {
                    count = result.Count();
                    result = GetCourseSortedResult(result, model.SortColumn, model.SortDirection);
                    result = GetPaginationResult<Course>(result, model.PageIndex, model.PageSize);
                    lstCourses = result.ToList();
                }
            }
            return new GetCourseResponseModel()
            {
                Data = _mapper.Map<List<ViewCourseModel>>(lstCourses),
                TotalRecords = count
            };
        }
        public async Task<Course> GetByIdAsync(string courseId, bool includeProviderIfNotExist)
        {
            Course course = null;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter() { ParameterName = Course_Parameter.COURSE_ID, Value = courseId },
                new OracleParameter(Course_Parameter.COURSES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter(Course_Parameter.COURSES_PLC_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter(Course_Parameter.COURSES_RELATED_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter(Course_Parameter.COURSES_PROVIDERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            DataSet dsCourse = await Task.FromResult(_oracleRepository.GetDataSet(Course_SP.SP_GET_COURSE_BY_ID, CommandType.StoredProcedure, parameters.ToArray()));

            if (dsCourse != null && dsCourse.Tables.Count > 0)
            {
                var dtCourse = dsCourse.Tables[0];
                if (dtCourse != null && dtCourse.Rows.Count == 1)
                {
                    course = GetCourseFromDataRow(dtCourse.Rows[0], true);
                    if (course != null)
                    {
                        var coursePLC = GetCoursePLCListFromDataTable(dsCourse.Tables[1]);
                        if (coursePLC != null && coursePLC.Count > 0)
                        {
                            course.AnnexIds = coursePLC.Select(plc => plc.AnnexId).Distinct().ToArray();
                            course.DepartmentIds = coursePLC.Select(plc => plc.DepartmentId).Distinct().ToArray();
                            course.JobPositions = coursePLC.Select(plc => plc.PLCId).Distinct().ToArray();
                        }

                        var alternateCourses = GetCourseAlternateListFromDataTable(dsCourse.Tables[2]);
                        if (alternateCourses != null)
                            course.AlternateCourses = alternateCourses.Select(data => data.Id).Distinct().ToArray();

                        var courseProviders = GetCourseProviderListFromDataTable(dsCourse.Tables[3]);
                        if (courseProviders != null)
                            course.Providers = courseProviders.Select(data => data.ProviderId).Distinct().ToArray();

                        if (includeProviderIfNotExist && (course.Providers == null || course.Providers.Length == 0))
                            course.Providers = new string[1] { course.ProviderId };


                        var scheduleResponse = await _scheduleData.GetAllScheduleAsync(new GetScheduleRequestModel() { ParentId = courseId });
                        if (scheduleResponse != null && scheduleResponse.HasData)
                        {
                            course.ScheduleStatusCount = scheduleResponse.Data.GroupBy(schedule => schedule.Status).Select(group => new KeyValuePair<string, int>(group.Key, group.Count())).ToList();
                        }
                    }
                }
            }
            return course;
        }

        private List<OracleParameter> GetParameters(AddUpdateCourseRequestModel model, bool isInsert, string lastModifiedBy, string archive)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_NAME, Value = model.Name },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_DETAILS, Value = model.Details },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_FREQUENCY, Value = model.Frequency },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_CLASSIFICATION, Value = model.Classification },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_DEPARTMENT_ID, Value = model.Department },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_PROVIDER_ID, Value = model.Provider },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_ATTACHMENTS, Value = model.Attachment },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_CODE, Value = model.Code },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_TYPE, Value = model.Type },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_ACK_FORM_MAT_ID, Value = (model.AcknowledgementForm != null ? model.AcknowledgementForm.FileId : string.Empty) }
            };

            if (isInsert)
            {
                parameters.Add(new OracleParameter() { ParameterName = Course_Parameter.COURSE_CREATED_BY, Value = lastModifiedBy });
                parameters.Add(new OracleParameter() { ParameterName = Course_Parameter.COURSE_ARCHIVE, Value = archive });
                parameters.Add(new OracleParameter(Course_Parameter.COURSES_KEY_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            }
            else
            {
                parameters.Add(new OracleParameter() { ParameterName = Course_Parameter.COURSE_MODIFIED_BY, Value = lastModifiedBy });
                parameters.Add(new OracleParameter() { ParameterName = Course_Parameter.COURSE_ARCHIVE, Value = archive });
                parameters.Add(new OracleParameter() { ParameterName = Course_Parameter.COURSE_ID, Value = model.Id });
            }

            return parameters;
        }
        private List<Course> GetCourseListFromDataTable(DataTable dtCourse)
        {
            if (dtCourse == null || dtCourse.Rows.Count == 0)
                return null;

            return (from DataRow drCourse in dtCourse.Rows.Cast<DataRow>() select GetCourseFromDataRow(drCourse)).ToList();
        }
        private Course GetCourseFromDataRow(DataRow drCourse, bool fillAllDetails = false)
        {
            if (drCourse == null)
                return null;

            Course course = new Course()
            {
                Id = Convert.ToString(drCourse[Course_Column.COURSE_ID]),
                Name = Convert.ToString(drCourse[Course_Column.COURSE_NAME]).Trim(),
                Code = Convert.ToString(drCourse[Course_Column.COURSE_CODE]).Trim(),
                ProviderId = Convert.ToString(drCourse[Course_Column.COURSE_PROVIDER_ID]),
                Provider = Convert.ToString(drCourse[Course_Column.COURSE_PROVIDER_NAME]).Trim(),
                FrequencyId = Convert.ToString(drCourse[Course_Column.COURSE_FREQUENCY_ID]),
                FrequencyValue = Convert.ToString(drCourse[Course_Column.COURSE_FREQUENCY_VALUE]),
                Frequency = Convert.ToString(drCourse[Course_Column.COURSE_FREQUENCY]),
                Attachment = Convert.ToString(drCourse[Course_Column.COURSE_ATTACHMENT]),
                ClassificationId = Convert.ToString(drCourse[Course_Column.COURSE_CLASSIFICATION_ID]),
                Classification = Convert.ToString(drCourse[Course_Column.COURSE_CLASSIFICATION]),
                AcknowledgementFormId = Convert.ToString(drCourse[Course_Column.COURSE_ACK_FORM_MATERIAL_ID]),
                Status = Convert.ToString(drCourse[Course_Column.COURSE_STATUS]),
                DepartmentId = Convert.ToString(drCourse[Course_Column.COURSE_DEPARTMENT_ID]),
            };
            if (fillAllDetails)
            {
                course.Details = Convert.ToString(drCourse[Course_Column.COURSE_DETAILS]);
            }
            return course;
        }
        private IQueryable<Course> GetCourseFilteredResult(IQueryable<Course> result, GetCourseRequestModel model)
        {
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.SearchKey))
                {
                    var searchKey = model.SearchKey.ToLower();
                    result = result.Where(column => (column.Code != null && column.Code.ToLower().Contains(searchKey))
                        || (column.Name != null && column.Name.ToLower().Contains(searchKey)));
                }
                if (model.Filters != null)
                {
                    if (model.Filters.Providers?.Length > 0)
                    {
                        result = result.Where(column => column.ProviderId != null && model.Filters.Providers.Any(value => value.ToLower() == column.ProviderId.ToLower()));
                    }
                    if (model.Filters.Frequencies?.Length > 0)
                    {
                        result = result.Where(column => column.FrequencyId != null && model.Filters.Frequencies.Any(value => value.ToLower() == column.FrequencyId.ToLower()));
                    }
                    if (model.Filters.Classifications?.Length > 0)
                    {
                        result = result.Where(column => column.ClassificationId != null && model.Filters.Classifications.Any(value => value.ToLower() == column.ClassificationId.ToLower()));
                    }
                    if (model.Filters.Status?.Length > 0)
                    {
                        result = result.Where(column => column.Status != null && model.Filters.Status.Any(value => value.ToLower() == column.Status.ToLower()));
                    }
                }
            }
            return result;
        }
        private IQueryable<Course> GetCourseSortedResult(IQueryable<Course> result, string sortColumn, string sortDirection)
        {
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                if (!(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                    sortDirection = DatabaseOrderBy.ASC;

                sortColumn = sortColumn.ToLower();
                sortDirection = sortDirection.ToLower();
                var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

                if (sortColumn == Course_Field.NAME.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Name) : result.OrderByDescending(column => column.Name));
                else if (sortColumn == Course_Field.PROVIDER.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Provider) : result.OrderByDescending(column => column.Provider));
                else
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Code) : result.OrderByDescending(column => column.Code));
            }
            return result;
        }
        #endregion

        #region PLC
        public async Task<GetCoursePLCResponseModel> GetAllPLCAsync(GetCoursePLCRequestModel model)
        {
            List<CoursePLC> lstCoursePLC = new List<CoursePLC>();
            var count = 0;
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = Course_Parameter.COURSE_ID, Value = model.CourseId },
                new OracleParameter(Course_Parameter.COURSES_PLC_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };
            DataTable dtCoursePLC = await Task.FromResult(_oracleRepository.GetDataTable(Course_SP.SP_GET_COURSE_PLC, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtCoursePLC != null && dtCoursePLC.Rows.Count > 0)
            {
                lstCoursePLC = GetCoursePLCListFromDataTable(dtCoursePLC);
                count = lstCoursePLC.Count();
                if (model != null)
                {
                    var result = GetCoursePLCFilteredResult(lstCoursePLC.AsQueryable(), model);
                    if (result != null)
                    {
                        count = result.Count();
                        result = GetCoursePLCSortedResult(result, model.SortColumn, model.SortDirection);
                        result = GetPaginationResult<CoursePLC>(result, model.PageIndex, model.PageSize);
                        lstCoursePLC = result.ToList();
                    }
                }
            }

            return new GetCoursePLCResponseModel()
            {
                Data = _mapper.Map<List<ViewCoursePLCModel>>(lstCoursePLC),
                TotalRecords = count
            };
        }
        public async Task<int> AddPLCAsync(AddCoursePLCRequestModel model)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_PLC_ID, Value = model.PLCId },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_ID, Value = model.CourseId },
            };
            await _oracleRepository.Insert(Course_SP.SP_INSERT_COURSE_PLC, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }
        public async Task<bool> DeletePLCAsync(string jobPositionIds, string courseId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_PLC_ID, Value = jobPositionIds },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_ID, Value = courseId },
            };
            await _oracleRepository.Delete(Course_SP.SP_DELETE_COURSE_PLC, CommandType.StoredProcedure, parameters.ToArray());
            return true;
        }

        private async Task<bool> AddMultiplePLC(string courseId, string[] jobPositions)
        {
            if (jobPositions != null && jobPositions.Length > 0)
            {
                var addCoursePLCRequest = new AddCoursePLCRequestModel() { CourseId = courseId };
                for (int iPLC = 0; iPLC < jobPositions.Length; iPLC++)
                {
                    addCoursePLCRequest.PLCId = jobPositions[iPLC];
                    await AddPLCAsync(addCoursePLCRequest);
                }
            }
            return true;
        }
        private async Task<List<ViewCoursePLCModel>> GetMultiplePLC(string courseId)
        {
            List<ViewCoursePLCModel> jobPositions = null;
            var coursePLCRequest = new GetCoursePLCRequestModel() { CourseId = courseId };
            var coursePLCResponse = await GetAllPLCAsync(coursePLCRequest);
            if (coursePLCResponse != null && coursePLCResponse.Data != null && coursePLCResponse.Data.Any())
            {
                jobPositions = coursePLCResponse.Data;
            }
            return jobPositions;
        }

        private List<CoursePLC> GetCoursePLCListFromDataTable(DataTable dtCoursePLC)
        {
            if (dtCoursePLC == null || dtCoursePLC.Rows.Count == 0)
                return null;

            return (from DataRow drCoursePLC in dtCoursePLC.Rows.Cast<DataRow>() select GetCoursePLCFromDataRow(drCoursePLC)).ToList();
        }
        private CoursePLC GetCoursePLCFromDataRow(DataRow drCoursePLC)
        {
            if (drCoursePLC == null)
                return null;

            return new CoursePLC()
            {
                Id = Convert.ToString(drCoursePLC[Course_Column.COURSE_PCR_ID]),
                PLCId = Convert.ToString(drCoursePLC[Course_Column.COURSE_PLC_ID]),
                PLCCode = Convert.ToString(drCoursePLC[Course_Column.COURSE_PLC_CODE]),
                PLCName = Convert.ToString(drCoursePLC[Course_Column.COURSE_PLC_NAME]),
                DepartmentId = Convert.ToString(drCoursePLC[Course_Column.COURSE_DEPARTMENT_ID]),
                AnnexId = Convert.ToString(drCoursePLC[Course_Column.COURSE_ANNEX_ID])
            };
        }
        private IQueryable<CoursePLC> GetCoursePLCFilteredResult(IQueryable<CoursePLC> result, GetCoursePLCRequestModel model)
        {
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.SearchKey))
                {
                    var searchKey = model.SearchKey.ToLower();
                }
            }
            return result;
        }
        private IQueryable<CoursePLC> GetCoursePLCSortedResult(IQueryable<CoursePLC> result, string sortColumn, string sortDirection)
        {
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                if (!(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                    sortDirection = DatabaseOrderBy.ASC;

                sortColumn = sortColumn.ToLower();
                sortDirection = sortDirection.ToLower();
                var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

                result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.PLCName) : result.OrderByDescending(column => column.PLCName));
            }
            return result;
        }
        #endregion

        #region Alternate
        public async Task<GetCourseAlternateResponseModel> GetAllAlternateAsync(GetCourseAlternateRequestModel model)
        {
            List<CourseAlternate> lstCourseAlternate = new List<CourseAlternate>();
            var count = 0;
            var refParameters = new OracleParameter[2];
            refParameters[0] = (new OracleParameter() { ParameterName = Course_Parameter.COURSE_ID, Value = model.CourseId });
            refParameters[1] = (new OracleParameter(Course_Parameter.COURSES_RELATED_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            DataTable dtCourseAlternate = await Task.FromResult(_oracleRepository.GetDataTable(Course_SP.SP_GET_COURSE_ALTERNATES, CommandType.StoredProcedure, refParameters));
            if (dtCourseAlternate != null && dtCourseAlternate.Rows.Count > 0)
            {
                lstCourseAlternate = GetCourseAlternateListFromDataTable(dtCourseAlternate);
                count = lstCourseAlternate.Count();
                if (model != null)
                {
                    var result = GetCourseAlternateFilteredResult(lstCourseAlternate.AsQueryable(), model);
                    if (result != null)
                    {
                        count = result.Count();
                        result = GetCourseAlternateSortedResult(result, model.SortColumn, model.SortDirection);
                        result = GetPaginationResult<CourseAlternate>(result, model.PageIndex, model.PageSize);
                        lstCourseAlternate = result.ToList();
                    }
                }
            }

            return new GetCourseAlternateResponseModel()
            {
                Data = _mapper.Map<List<ViewCourseAlternateModel>>(lstCourseAlternate),
                TotalRecords = count
            };
        }
        public async Task<int> AddAlternateAsync(AddCourseAlternateRequestModel model)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_ID, Value = model.CourseId },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_ALTERNATE, Value = model.AlternateId },
            };
            await _oracleRepository.Insert(Course_SP.SP_INSERT_COURSE_ALTERNATE, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }
        public async Task<bool> DeleteAlternateAsync(string alternateIds, string courseId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_ID, Value = courseId },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_ALTERNATE, Value = alternateIds },
            };
            await _oracleRepository.Delete(Course_SP.SP_DELETE_COURSE_ALTERNATE, CommandType.StoredProcedure, parameters.ToArray());
            return true;
        }

        private async Task<bool> AddMultipleAlternate(string courseId, string[] alternateCourses)
        {
            if (alternateCourses != null && alternateCourses.Length > 0)
            {
                var addCourseAlternateRequest = new AddCourseAlternateRequestModel() { CourseId = courseId };
                for (int iAlternate = 0; iAlternate < alternateCourses.Length; iAlternate++)
                {
                    addCourseAlternateRequest.AlternateId = alternateCourses[iAlternate];
                    await AddAlternateAsync(addCourseAlternateRequest);
                }
            }
            return true;
        }
        private async Task<string[]> GetMultipleAlternate(string courseId)
        {
            string[] alternateCourses = null;
            var courseAlternateRequest = new GetCourseAlternateRequestModel() { CourseId = courseId };
            var courseAlternateResponse = await GetAllAlternateAsync(courseAlternateRequest);
            if (courseAlternateResponse != null && courseAlternateResponse.Data != null && courseAlternateResponse.Data.Any())
            {
                alternateCourses = courseAlternateResponse.Data.Select(data => data.Id).ToArray();
            }
            return alternateCourses;
        }

        private List<CourseAlternate> GetCourseAlternateListFromDataTable(DataTable dtCourseAlternate)
        {
            if (dtCourseAlternate == null || dtCourseAlternate.Rows.Count == 0)
                return null;

            return (from DataRow drCourseAlternate in dtCourseAlternate.Rows.Cast<DataRow>() select GetCourseAlternateFromDataRow(drCourseAlternate)).ToList();
        }
        private CourseAlternate GetCourseAlternateFromDataRow(DataRow drCourseAlternate)
        {
            if (drCourseAlternate == null)
                return null;

            return new CourseAlternate()
            {
                Id = Convert.ToString(drCourseAlternate[Course_Column.COURSE_ID]),
                Code = Convert.ToString(drCourseAlternate[Course_Column.COURSE_CODE]),
                Name = Convert.ToString(drCourseAlternate[Course_Column.COURSE_NAME])
            };
        }
        private IQueryable<CourseAlternate> GetCourseAlternateFilteredResult(IQueryable<CourseAlternate> result, GetCourseAlternateRequestModel model)
        {
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.SearchKey))
                {
                    var searchKey = model.SearchKey.ToLower();
                }
            }
            return result;
        }
        private IQueryable<CourseAlternate> GetCourseAlternateSortedResult(IQueryable<CourseAlternate> result, string sortColumn, string sortDirection)
        {
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                if (!(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                    sortDirection = DatabaseOrderBy.ASC;

                sortColumn = sortColumn.ToLower();
                sortDirection = sortDirection.ToLower();
                var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

                result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Name) : result.OrderByDescending(column => column.Name));
            }
            return result;
        }
        #endregion

        #region Provider
        public async Task<GetCourseProviderResponseModel> GetAllProviderAsync(GetCourseProviderRequestModel model)
        {
            List<CourseProvider> lstCourseProvider = new List<CourseProvider>();
            var count = 0;
            var refParameters = new OracleParameter[2];
            refParameters[0] = (new OracleParameter() { ParameterName = Course_Parameter.COURSE_ID, Value = model.CourseId });
            refParameters[1] = (new OracleParameter(Course_Parameter.COURSES_PROVIDERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output));
            DataTable dtCourseProvider = await Task.FromResult(_oracleRepository.GetDataTable(Course_SP.SP_GET_COURSE_PROVIDERS, CommandType.StoredProcedure, refParameters));
            if (dtCourseProvider != null && dtCourseProvider.Rows.Count > 0)
            {
                lstCourseProvider = GetCourseProviderListFromDataTable(dtCourseProvider);
                count = lstCourseProvider.Count();
                if (model != null)
                {
                    var result = GetCourseProviderFilteredResult(lstCourseProvider.AsQueryable(), model);
                    if (result != null)
                    {
                        count = result.Count();
                        result = GetCourseProviderSortedResult(result, model.SortColumn, model.SortDirection);
                        result = GetPaginationResult<CourseProvider>(result, model.PageIndex, model.PageSize);
                        lstCourseProvider = result.ToList();
                    }
                }
            }
            else
            {
                var course = await GetByIdAsync(model.CourseId, false);
                if (course != null && !string.IsNullOrEmpty(course.ProviderId))
                {
                    var provider = await _providerData.GetByIdAsync(course.ProviderId);
                    if (provider != null)
                    {
                        lstCourseProvider.Add(new CourseProvider()
                        {
                            Id = "",
                            ProviderId = provider.Id,
                            ProviderName = provider.Name,
                            ProviderCode = provider.Code,
                            ProviderFullName = $"{provider.Code} - {provider.Name}",
                            IsPrimary = "Y"
                        });
                    }
                }
            }
            return new GetCourseProviderResponseModel()
            {
                Data = _mapper.Map<List<ViewCourseProviderModel>>(lstCourseProvider),
                TotalRecords = count
            };
        }
        public async Task<int> AddProviderAsync(AddCourseProviderRequestModel model)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_ID, Value = model.CourseId },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_PROVIDER_ID, Value = model.ProviderId },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_IS_PRIMARY_PROVIDER, Value = (model.IsPrimary ? "Y" : "N") },

            };
            await _oracleRepository.Insert(Course_SP.SP_INSERT_COURSE_PROVIDER, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }
        public async Task<bool> DeleteProviderAsync(string courseProviderId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_CRP_ID, Value = courseProviderId },
            };
            await _oracleRepository.Delete(Course_SP.SP_DELETE_COURSE_PROVIDER, CommandType.StoredProcedure, parameters.ToArray());
            return true;
        }
        public async Task<bool> DeleteProviderAsync(string providerIds, string courseId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_PROVIDER_ID, Value = providerIds },
                new OracleParameter(){ ParameterName = Course_Parameter.COURSE_ID, Value = courseId },
            };
            await _oracleRepository.Delete(Course_SP.SP_DELETE_COURSE_PROVIDER, CommandType.StoredProcedure, parameters.ToArray());
            return true;
        }


        private async Task<bool> AddMultipleProviders(string courseId, string[] providers, string primaryPovider)
        {
            if (providers != null && providers.Length > 0)
            {
                var addCourseProviderRequest = new AddCourseProviderRequestModel() { CourseId = courseId, IsPrimary = false };
                for (int iProvider = 0; iProvider < providers.Length; iProvider++)
                {
                    addCourseProviderRequest.ProviderId = providers[iProvider];
                    addCourseProviderRequest.IsPrimary = providers[iProvider] == primaryPovider;
                    await AddProviderAsync(addCourseProviderRequest);
                }
            }
            return true;
        }
        private async Task<string[]> GetMultipleProviders(string courseId)
        {
            string[] providers = null;
            var courseProviderRequest = new GetCourseProviderRequestModel() { CourseId = courseId };
            var courseProviderResponse = await GetAllProviderAsync(courseProviderRequest);
            if (courseProviderResponse != null && courseProviderResponse.Data != null && courseProviderResponse.Data.Any())
            {
                providers = courseProviderResponse.Data.Select(data => data.ProviderId).ToArray();
            }
            return providers;
        }
        private List<CourseProvider> GetCourseProviderListFromDataTable(DataTable dtCourseProvider)
        {
            if (dtCourseProvider == null || dtCourseProvider.Rows.Count == 0)
                return null;

            return (from DataRow drCourseProvider in dtCourseProvider.Rows.Cast<DataRow>() select GetCourseProviderFromDataRow(drCourseProvider)).ToList();
        }
        private CourseProvider GetCourseProviderFromDataRow(DataRow drCourseProvider)
        {
            if (drCourseProvider == null)
                return null;

            return new CourseProvider()
            {
                Id = Convert.ToString(drCourseProvider[Course_Column.COURSE_ID]),
                ProviderId = Convert.ToString(drCourseProvider[Course_Column.COURSE_PROVIDER_ID]),
                ProviderCode = Convert.ToString(drCourseProvider[Course_Column.COURSE_PROVIDER_CODE]),
                ProviderName = Convert.ToString(drCourseProvider[Course_Column.COURSE_PROVIDER_NAME]),
                ProviderFullName = $"{Convert.ToString(drCourseProvider[Course_Column.COURSE_PROVIDER_CODE])} - {Convert.ToString(drCourseProvider[Course_Column.COURSE_PROVIDER_NAME])}",
                IsPrimary = Convert.ToString(drCourseProvider[Course_Column.COURSE_IS_PRIMARY_PROVIDER]),
            };
        }
        private IQueryable<CourseProvider> GetCourseProviderFilteredResult(IQueryable<CourseProvider> result, GetCourseProviderRequestModel model)
        {
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.SearchKey))
                {
                    var searchKey = model.SearchKey.ToLower();
                }
            }
            return result;
        }
        private IQueryable<CourseProvider> GetCourseProviderSortedResult(IQueryable<CourseProvider> result, string sortColumn, string sortDirection)
        {
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                if (!(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                    sortDirection = DatabaseOrderBy.ASC;

                sortColumn = sortColumn.ToLower();
                sortDirection = sortDirection.ToLower();
                var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

                result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.ProviderFullName) : result.OrderByDescending(column => column.ProviderFullName));
            }
            return result;
        }

        #endregion

        #region Employee

        public async Task<GetCourseEmployeeResponseModel> GetAllCourseEmployeeAsync(GetCourseEmployeeRequestModel model)
        {
            List<CourseEmployee> lstCourseEmployees = new List<CourseEmployee>();
            var count = 0;
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = Course_Employee_Parameter.COURSE_ID, Value = model.ParentId },
                new OracleParameter(Course_Employee_Parameter.COURSES_EMPLOYEES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtCourseEmployees = await Task.FromResult(_oracleRepository.GetDataTable(Course_Employee_SP.SP_GET_COURSE_EMPLOYEES, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtCourseEmployees != null && dtCourseEmployees.Rows.Count > 0)
            {
                lstCourseEmployees = GetCourseEmployeeListFromDataTable(dtCourseEmployees);
                //var result = GetCourseFilteredResult(lstCourses.AsQueryable(), model);
                //if (result != null)
                //{
                //    count = result.Count();
                //    result = GetCourseSortedResult(result, model.SortColumn, model.SortDirection);
                //    result = GetPaginationResult<Course>(result, model.PageIndex, model.PageSize);
                //    lstCourses = result.ToList();
                //}
            }
            return new GetCourseEmployeeResponseModel()
            {
                Data = _mapper.Map<List<ViewCourseEmployeeModel>>(lstCourseEmployees),
                TotalRecords = count
            };
        }
        public async Task<CourseEmployee> GetByCourseEmployeeIdAsync(string courseId, string employeeId, DateTime scheduleDate, string courseEmployeeId)
        {
            CourseEmployee courseEmployee = null;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter() { ParameterName = Course_Employee_Parameter.COURSE_ID, Value = courseId },
                new OracleParameter() { ParameterName = Course_Employee_Parameter.EMPLOYEE_ID, Value = employeeId },
                new OracleParameter() { ParameterName = Course_Employee_Parameter.COMPLETE_DATE, Value = scheduleDate.Date },
                new OracleParameter() { ParameterName = Course_Employee_Parameter.COURSE_EMPLOYEE_ID, Value = courseEmployeeId },
                new OracleParameter(Course_Employee_Parameter.COURSES_EMPLOYEES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
            };

            var dtCourseEmployees = await Task.FromResult(_oracleRepository.GetDataTable(Course_Employee_SP.SP_GET_COURSE_EMPLOYEES, CommandType.StoredProcedure, parameters.ToArray()));

            if (dtCourseEmployees != null && dtCourseEmployees.Rows.Count == 1)
            {
                courseEmployee = GetCourseEmployeeFromDataRow(dtCourseEmployees.Rows[0]);
            }
            return courseEmployee;
        }
        public async Task<AddUpdateCourseEmployeeResponseModel> AddCourseEmployeeAsync(AddUpdateCourseEmployeeRequestModel model)
        {
            var parameters = GetParameters(model, true).ToArray();

            await _oracleRepository.Insert(Course_Employee_SP.SP_INSERT_COURSE_EMPLOYEE, CommandType.StoredProcedure, parameters);

            var filePath = parameters.Single(parameter => parameter.ParameterName == Course_Employee_Parameter.NEW_FILE_PATH).Value;

            return new AddUpdateCourseEmployeeResponseModel() { Success = true, FilePath = !((OracleString)filePath).IsNull ? filePath : null };
        }
        public async Task<AddUpdateCourseEmployeeResponseModel> UpdateCourseEmployeeAsync(AddUpdateCourseEmployeeRequestModel model)
        {
            var parameters = GetParameters(model, false).ToArray();

            await _oracleRepository.Update(Course_Employee_SP.SP_UPDATE_COURSE_EMPLOYEE, CommandType.StoredProcedure, parameters);

            var filePath = parameters.Single(parameter => parameter.ParameterName == Course_Employee_Parameter.NEW_FILE_PATH).Value;

            return new AddUpdateCourseEmployeeResponseModel() { Success = true, FilePath = !((OracleString)filePath).IsNull ? filePath : null };
        }
        private List<OracleParameter> GetParameters(AddUpdateCourseEmployeeRequestModel model, bool isInsert)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Course_Employee_Parameter.COURSE_ID, Value = model.CourseId },
                new OracleParameter(){ ParameterName = Course_Employee_Parameter.LOCATION, Value = model.Location },
                new OracleParameter(){ ParameterName = Course_Employee_Parameter.PLC_ID, Value = "COURSES" },
                new OracleParameter(){ ParameterName = Course_Employee_Parameter.COMPLETE_DATE, Value = model.ScheduleDate.Value.Date.Format() },
                new OracleParameter(){ ParameterName = Course_Employee_Parameter.PROVIDER_ID, Value = !string.IsNullOrEmpty(model.ProviderId) ? model.ProviderId : string.Empty }
            };
            if (model.Certificate != null)
            {
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.FILE_NAME, Value = model.Certificate.FileName });
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.FILE_SIZE, Value = model.Certificate.FileSize });
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.FILE_TYPE, Value = model.Certificate.FileType });
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.FILE_PATH, Value = model.Certificate.FilePath });
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.NEW_FILE_PATH, Direction = ParameterDirection.Output, OracleDbType = OracleDbType.Varchar2, Size = 500 });
            }
            else
            {
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.FILE_NAME, Value = string.Empty });
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.FILE_SIZE, Value = string.Empty });
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.FILE_TYPE, Value = string.Empty });
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.FILE_PATH, Value = string.Empty });
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.NEW_FILE_PATH, Direction = ParameterDirection.Output, OracleDbType = OracleDbType.Varchar2, Size = 500 });
            }
            if (isInsert)
            {
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.EMPLOYEE_ID, Value = model.EmployeeId });
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.EXPIRES, Value = model.ExpiryDate.HasValue ? model.ExpiryDate.Value.Format() : string.Empty });
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.ROSTER_KEY, Value = string.Empty });
            }
            else
            {
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.COURSE_EMPLOYEE_ID, Value = model.CourseEmployeeId });
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.EXPIRY_DATE, Value = model.ExpiryDate.HasValue ? model.ExpiryDate.Value.Format() : string.Empty });
                parameters.Add(new OracleParameter() { ParameterName = Course_Employee_Parameter.FILE_ID, Value = model.Certificate != null && !string.IsNullOrEmpty(model.Certificate.FileId) ? model.Certificate.FileId : string.Empty });
            }

            return parameters;
        }

        private List<CourseEmployee> GetCourseEmployeeListFromDataTable(DataTable dtCourseEmployees)
        {
            if (dtCourseEmployees == null || dtCourseEmployees.Rows.Count == 0)
                return null;

            return (from DataRow drCourseEmployee in dtCourseEmployees.Rows.Cast<DataRow>() select GetCourseEmployeeFromDataRow(drCourseEmployee)).ToList();
        }
        private CourseEmployee GetCourseEmployeeFromDataRow(DataRow drCourseEmployee)
        {
            if (drCourseEmployee == null)
                return null;

            return new CourseEmployee()
            {
                EmployeeCourseId = Convert.ToString(drCourseEmployee[Course_Employee_Column.COURSE_EMPLOYEE_ID]),
                EmployeeId = Convert.ToString(drCourseEmployee[Course_Employee_Column.EMPLOYEE_ID]),
                CourseId = Convert.ToString(drCourseEmployee[Course_Employee_Column.COURSE_ID]),
                CourseName = Convert.ToString(drCourseEmployee[Course_Employee_Column.COURSE_NAME]),
                Location = Convert.ToString(drCourseEmployee[Course_Employee_Column.LOCATION]),
                ScheduleDate = drCourseEmployee[Course_Employee_Column.COMPLETE_DATE] != System.DBNull.Value ? Convert.ToDateTime(drCourseEmployee[Course_Employee_Column.COMPLETE_DATE]) : null,
                CompleteDate = drCourseEmployee[Course_Employee_Column.COMPLETE_DATE] != System.DBNull.Value ? Convert.ToDateTime(drCourseEmployee[Course_Employee_Column.COMPLETE_DATE]) : null,
                ExpiryDate = drCourseEmployee[Course_Employee_Column.EXPIRY_DATE] != System.DBNull.Value ? Convert.ToDateTime(drCourseEmployee[Course_Employee_Column.EXPIRY_DATE]) : null,
                PLCCode = Convert.ToString(drCourseEmployee[Course_Employee_Column.PLC_CODE]),
                AnnexNo = Convert.ToString(drCourseEmployee[Course_Employee_Column.ANNEX_NO]),
                FileId = Convert.ToString(drCourseEmployee[Course_Employee_Column.FILE_ID]),
                DepartmentId = Convert.ToString(drCourseEmployee[Course_Employee_Column.DEPARTMENT_ID]),
                //DepartmentName = Convert.ToString(drCourseEmployee[Course_Employee_Column.DEPARTMENT_NAME]),
                Class = Convert.ToString(drCourseEmployee[Course_Employee_Column.CLASS]),
                ProviderId = Convert.ToString(drCourseEmployee[Course_Employee_Column.PROVIDER_ID]),
                Frequency = Convert.ToString(drCourseEmployee[Course_Employee_Column.FREQUENCY]),
            };
        }

        #endregion
    }
}
