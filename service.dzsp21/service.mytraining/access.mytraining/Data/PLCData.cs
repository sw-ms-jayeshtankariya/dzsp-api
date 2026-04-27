using access.mytraining.Interface;
using AutoMapper;
using component.common.model;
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
using PLC_Column = component.common.model.Struct.MyTraining.Database.PLCs.Columns;
using PLC_Field = component.common.model.Struct.MyTraining.Database.PLCs.Fields;
using PLC_Filter = component.common.model.Struct.MyTraining.Database.PLCs.Filters;
using PLC_Parameter = component.common.model.Struct.MyTraining.Database.PLCs.Parameters;
using PLC_SP = component.common.model.Struct.MyTraining.Database.PLCs.StoredProcedures;
using ValuesList_ListName = component.common.model.Struct.MyTraining.Database.ValueList.ListNames;

namespace access.portal.Data
{
    public class PLCData : DatabaseHelper, IPLCData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        public PLCData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.MY_TRAINING_CONNECTION);
            _mapper = mapper;
        }

        #region Courses
        public async Task<GetPLCCourseFilterResponseModel> GetCourseFilterAsync(string plcId)
        {
            var response = new GetPLCCourseFilterResponseModel();
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = PLC_Filter.PLC_ID, Value = plcId },
                new OracleParameter(PLC_Parameter.PLC_COURSE_FILTERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };
            var dtFilters = await Task.FromResult(_oracleRepository.GetDataTable(PLC_SP.SP_GET_PLC_COURSE_FILTERS, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtFilters != null && dtFilters.Rows.Count > 0)
            {
                var lstFilters = GetFilterListFromDataTable(dtFilters);
                response.CourseCodes = lstFilters.Where(filter => filter.Type == ValuesList_ListName.COURSE && !string.IsNullOrEmpty(filter.Value.Trim())).Select(filter => new FilterValueModel() { Id = filter.Id, Value = filter.Value.Trim() }).DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                response.CourseNames = lstFilters.Where(filter => filter.Type == ValuesList_ListName.COURSE && !string.IsNullOrEmpty(filter.Value2.Trim())).Select(filter => new FilterValueModel() { Id = filter.Id, Value = filter.Value2.Trim() }).DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                response.Classifications = lstFilters.Where(filter => filter.Type == ValuesList_ListName.CLASSIFICATION).OrderBy(filter => filter.Value).ToList();
                response.Frequencies = lstFilters.Where(filter => filter.Type == ValuesList_ListName.FREQUENCY).OrderBy(filter => filter.Value).ToList();
            }
            return response;
        }
        public async Task<CoursePLC> GetPLCCourseByIdAsync(string plcCourseId, string plcId, string courseId)
        {
            CoursePLC plcCourse = null;

            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = PLC_Filter.PLC_COURSE_ID, Value = plcCourseId },
                new OracleParameter() { ParameterName = PLC_Filter.PLC_ID, Value = plcId },
                new OracleParameter() { ParameterName = PLC_Filter.COURSE_ID, Value = courseId },
                new OracleParameter(PLC_Parameter.PLC_COURSES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtPLCCourses = await Task.FromResult(_oracleRepository.GetDataTable(PLC_SP.SP_GET_PLC_COURSE_ID, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtPLCCourses != null && dtPLCCourses.Rows.Count > 0)
            {
                plcCourse = GetCourseFromDataRow(dtPLCCourses.Rows[0]);
            }
            return plcCourse;
        }
        public async Task<GetPLCCourseResponseModel> GetAllPLCCourseAsync(GetPLCCourseRequestModel model)
        {
            List<CoursePLC> lstPLCCourses = new List<CoursePLC>();
            var totalRecords = 0;
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = PLC_Filter.PLC_ID, Value = Convert.ToString(model.ParentId) },
                new OracleParameter() { ParameterName = Database_Parameter.SEARCH_KEY, Value = Convert.ToString(model.SearchKey) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_COLUMN, Value = GetSortColumn(model.SortColumn, PLC_Field.COURSE_CODE) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_DIRECTION, Value = GetSortDirection(model.SortDirection, DatabaseOrderBy.ASC) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_INDEX, Value = GetPageIndex(model.PageIndex) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_SIZE, Value = GetPageSize(model.PageSize) },
                new OracleParameter(Database_Parameter.TOTAL_RECORD, OracleDbType.Int32, ParameterDirection.Output),
                new OracleParameter(PLC_Parameter.PLC_COURSES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };
            if (model.Filters == null)
                model.Filters = new GetPLCCourseFilterRequestModel();

            parameters.Add(new OracleParameter() { ParameterName = PLC_Filter.COURSE_CODES, Value = GetCommaSeparatedValues(model.Filters.CourseCodes) });
            parameters.Add(new OracleParameter() { ParameterName = PLC_Filter.COURSE_NAMES, Value = GetCommaSeparatedValues(model.Filters.CourseNames) });
            parameters.Add(new OracleParameter() { ParameterName = PLC_Filter.CLASSIFICATION_IDS, Value = GetCommaSeparatedValues(model.Filters.ClassificationIds) });
            parameters.Add(new OracleParameter() { ParameterName = PLC_Filter.FREQUENCY_IDS, Value = GetCommaSeparatedValues(model.Filters.FrequencyIds) });

            var dtPLCCourses = await Task.FromResult(_oracleRepository.GetDataTable(PLC_SP.SP_GET_PLC_COURSES, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtPLCCourses != null && dtPLCCourses.Rows.Count > 0)
            {
                lstPLCCourses = GetCourseListFromDataTable(dtPLCCourses);
                totalRecords = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters.Find(param => param.ParameterName == Database_Parameter.TOTAL_RECORD).Value).Value);
            }
            return new GetPLCCourseResponseModel()
            {
                Data = _mapper.Map<List<ViewPLCCourseModel>>(lstPLCCourses),
                TotalRecords = totalRecords
            };
        }
        public async Task<GetPLCCourseResponseModel> GetAllCourseAsync(string plcId)
        {
            List<CoursePLC> lstPLCCourses = new List<CoursePLC>();
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = PLC_Filter.PLC_ID, Value = plcId },
                new OracleParameter(PLC_Parameter.PLC_COURSES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtPLCCourses = await Task.FromResult(_oracleRepository.GetDataTable(PLC_SP.SP_GET_UNASSIGNED_PLC_COURSES, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtPLCCourses != null && dtPLCCourses.Rows.Count > 0)
            {
                lstPLCCourses = GetCourseListFromDataTable(dtPLCCourses);
            }
            return new GetPLCCourseResponseModel()
            {
                Data = _mapper.Map<List<ViewPLCCourseModel>>(lstPLCCourses),
            };
        }
        public async Task<int> AddPLCCourseAsync(string plcId, string courseId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = PLC_Parameter.PLC_ID, Value = plcId },
                new OracleParameter(){ ParameterName = PLC_Parameter.COURSE_ID, Value = courseId },
            };
            await _oracleRepository.Insert(PLC_SP.SP_INSERT_PLC_COURSE, CommandType.StoredProcedure, parameters.ToArray());
            return 1;
        }
        public async Task<bool> DeletePLCCourseAsync(string plcCourseId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = PLC_Parameter.PLC_COURSE_ID, Value = plcCourseId },
            };
            await _oracleRepository.Delete(PLC_SP.SP_DELETE_PLC_COURSE, CommandType.StoredProcedure, parameters.ToArray());
            return true;
        }
        private List<CoursePLC> GetCourseListFromDataTable(DataTable CoursePLC)
        {
            if (CoursePLC == null || CoursePLC.Rows.Count == 0)
                return null;

            return (from DataRow drPLCCourse in CoursePLC.Rows.Cast<DataRow>() select GetCourseFromDataRow(drPLCCourse)).ToList();
        }
        private CoursePLC GetCourseFromDataRow(DataRow drPLCCourse)
        {
            if (drPLCCourse == null)
                return null;

            return new CoursePLC()
            {
                Id = Convert.ToString(drPLCCourse[PLC_Column.PLC_COURSE_ID]),
                PLCId = Convert.ToString(drPLCCourse[PLC_Column.PLC_ID]),
                PLCCode = Convert.ToString(drPLCCourse[PLC_Column.PLC_CODE]),
                PLCName = Convert.ToString(drPLCCourse[PLC_Column.PLC_NAME]),
                CourseId = Convert.ToString(drPLCCourse[PLC_Column.COURSE_ID]),
                CourseName = Convert.ToString(drPLCCourse[PLC_Column.COURSE_NAME]).Trim(),
                CourseCode = Convert.ToString(drPLCCourse[PLC_Column.COURSE_CODE]).Trim(),
                FrequencyId = Convert.ToString(drPLCCourse[PLC_Column.FREQUENCY_ID]),
                Frequency = Convert.ToString(drPLCCourse[PLC_Column.FREQUENCY]),
                ClassificationId = Convert.ToString(drPLCCourse[PLC_Column.CLASSIFICATION_ID]),
                Classification = Convert.ToString(drPLCCourse[PLC_Column.CLASSIFICATION]),
            };
        }

        #endregion

        #region Files        
        public async Task<JobDescription> GetPLCFileByIdAsync(string fileId)
        {
            JobDescription jobDescription = null;

            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = PLC_Filter.JOB_FILE_ID, Value = fileId },
                new OracleParameter(PLC_Parameter.PLC_JOB_DESC_FILES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtJobDescriptions = await Task.FromResult(_oracleRepository.GetDataTable(PLC_SP.SP_GET_PLC_JOB_DESC_FILES, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtJobDescriptions != null && dtJobDescriptions.Rows.Count > 0)
            {
                jobDescription = GetJobDescriptionFromDataRow(dtJobDescriptions.Rows[0]);
            }

            return jobDescription;
        }
        public async Task<GetPLCFileResponseModel> GetAllPLCFileAsync(GetPLCFileRequestModel model)
        {
            List<JobDescription> lstJobDescriptions = new List<JobDescription>();
            var totalRecords = 0;
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = PLC_Filter.PLC_ID, Value = Convert.ToString(model.ParentId) },
                new OracleParameter() { ParameterName = Database_Parameter.SEARCH_KEY, Value = Convert.ToString(model.SearchKey) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_COLUMN, Value = GetSortColumn(model.SortColumn, PLC_Field.COURSE_CODE) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_DIRECTION, Value = GetSortDirection(model.SortDirection, DatabaseOrderBy.ASC) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_INDEX, Value = GetPageIndex(model.PageIndex) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_SIZE, Value = GetPageSize(model.PageSize) },
                new OracleParameter(Database_Parameter.TOTAL_RECORD, OracleDbType.Int32, ParameterDirection.Output),
                new OracleParameter(PLC_Parameter.PLC_JOB_DESC_FILES_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtJobDescriptions = await Task.FromResult(_oracleRepository.GetDataTable(PLC_SP.SP_GET_PLC_JOB_DESC_FILES, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtJobDescriptions != null && dtJobDescriptions.Rows.Count > 0)
            {
                lstJobDescriptions = GetJobDescriptionFromDataTable(dtJobDescriptions);
                totalRecords = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters.Find(param => param.ParameterName == Database_Parameter.TOTAL_RECORD).Value).Value);
            }
            return new GetPLCFileResponseModel()
            {
                Data = _mapper.Map<List<ViewPLCFileModel>>(lstJobDescriptions),
                TotalRecords = totalRecords
            };
        }
        public async Task<PLCFileResponseModel> AddPLCFileAsync(AddPLCFileRequestModel model)
        {

            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = PLC_Parameter.PLC_ID, Value = model.PLCId },
                new OracleParameter(){ ParameterName = PLC_Parameter.JOB_FILE_NAME, Value = model.FileName },
                new OracleParameter(){ ParameterName = PLC_Parameter.JOB_FILE_SIZE, Value = model.FileSize },
                new OracleParameter(){ ParameterName = PLC_Parameter.JOB_FILE_TYPE, Value = model.FileType },
                new OracleParameter(){ ParameterName = PLC_Parameter.JOB_FILE_PATH, Value = model.FilePath },
                new OracleParameter(){ ParameterName = PLC_Parameter.JOB_FILE_TITLE, Value = model.FileTitle },
                new OracleParameter(){ ParameterName = PLC_Parameter.JOB_FILE_DESC, Value = model.Description },
                new OracleParameter(){ ParameterName = PLC_Parameter.JOB_UPLOADED_BY, Value = model.UploadedBy },
                new OracleParameter() { ParameterName = PLC_Parameter.JON_NEW_JOB_PATH, Direction = ParameterDirection.Output, OracleDbType = OracleDbType.Varchar2, Size = 500 }
            };

            await _oracleRepository.Insert(PLC_SP.SP_INSERT_JOB_DESCRIPTION, CommandType.StoredProcedure, parameters.ToArray());

            var filePath = parameters.Single(parameter => parameter.ParameterName == PLC_Parameter.JON_NEW_JOB_PATH).Value;

            return new PLCFileResponseModel() { Success = true, FilePath = filePath };
        }
        public List<JobDescription> GetJobDescriptionFromDataTable(DataTable dtJobDescriptions)
        {
            if (dtJobDescriptions == null || dtJobDescriptions.Rows.Count == 0)
                return null;

            return (from DataRow drJobDescription in dtJobDescriptions.Rows.Cast<DataRow>() select GetJobDescriptionFromDataRow(drJobDescription)).ToList();
        }
        private JobDescription GetJobDescriptionFromDataRow(DataRow drJobDescription)
        {
            if (drJobDescription == null)
                return null;

            return new JobDescription()
            {
                FileId = Convert.ToString(drJobDescription[PLC_Column.FILE_ID]),
                FileName = Convert.ToString(drJobDescription[PLC_Column.FILE_NAME]),
                FileType = Convert.ToString(drJobDescription[PLC_Column.FILE_TYPE]),
                FileSize = Convert.ToInt64(drJobDescription[PLC_Column.FILE_SIZE]),
                FileTitle = Convert.ToString(drJobDescription[PLC_Column.FILE_TITLE]),
                Description = Convert.ToString(drJobDescription[PLC_Column.FILE_DESCRIPTION]),
                FilePath = Convert.ToString(drJobDescription[PLC_Column.FILE_PATH]),
                UploadedBy = Convert.ToString(drJobDescription[PLC_Column.UPLOADED_BY]),
                UploadedDate = Convert.ToDateTime(drJobDescription[PLC_Column.UPLOADED_DATE]),
            };
        }
        #endregion
    }
}
