namespace component.common.model.Struct.MyTraining.Database
{
    public struct PLCs
    {
        private const string PLC_UTILITIES = "tracking.PLC_UTILITIES";
        public class Parameters
        {
            public const string PLC_COURSE_ID = "pcrKey";
            public const string PLC_ID = "plcKey";
            public const string COURSE_ID = "crsKey";

            public const string PLC_COURSES_REF_CURSOR = "cvPLCCourses";
            public const string PLC_COURSE_FILTERS_REF_CURSOR = "cvPLCCourseFilters";

            public const string JOB_FILE_NAME = "jobName";
            public const string JOB_FILE_SIZE = "jobSize";
            public const string JOB_FILE_TYPE = "jobType";
            public const string JOB_FILE_PATH = "jobPath";
            public const string JOB_FILE_TITLE = "jobTitle";
            public const string JOB_FILE_DESC = "jobDesc";
            public const string JOB_UPLOADED_BY = "jobUploadedBy";
            public const string JON_NEW_JOB_PATH = "newJobPath";

            public const string PLC_JOB_DESC_FILES_REF_CURSOR = "cvPLCJobDescFiles";
        }
        public class Filters
        {
            public const string PLC_COURSE_ID = "pcrKey";
            public const string JOB_FILE_ID = "jobKey";
            public const string PLC_ID = "plcKey";
            public const string COURSE_ID = "crsKey";
            public const string COURSE_CODES = "courseCodes";
            public const string COURSE_NAMES = "courseNames";
            public const string CLASSIFICATION_IDS = "classificationIds";
            public const string FREQUENCY_IDS = "frequencyIds";
        }

        public class Columns
        {
            public const string PLC_COURSE_ID = "PCR_KEY";
            public const string PLC_ID = "PLC_KEY";
            public const string PLC_CODE = "PLC_CODE";
            public const string PLC_NAME = "PLC_DESCRIPTION";
            public const string COURSE_ID = "CRS_KEY";
            public const string COURSE_CODE = "CRS_CODE";
            public const string COURSE_NAME = "CRS_DESCRIPTION";
            public const string FREQUENCY_ID = "CRS_FREQUENCY_KEY";
            public const string FREQUENCY = "CRS_FREQUENCY";
            public const string CLASSIFICATION_ID = "CRS_CLASSIFICATION_KEY";
            public const string CLASSIFICATION = "CRS_CLASSIFICATION";

            public const string FILE_ID = "JOB_KEY";
            public const string FILE_NAME = "JOB_NAME";
            public const string FILE_TYPE = "JOB_TYPE";
            public const string FILE_SIZE = "JOB_SIZE";
            public const string FILE_TITLE = "JOB_TITLE";
            public const string FILE_DESCRIPTION = "JOB_DESCRIPTION";
            public const string FILE_PATH = "JOB_PATH";
            public const string UPLOADED_DATE = "JOB_MODIFIED";
            public const string UPLOADED_BY = "JOB_MODIFIEDBY";
        }
        public class Fields
        {
            public const string PLC_COURSE_ID = "PLCCourseId";
            public const string PLC_ID = "PLCId";
            public const string PLC_Name = "PLCName";
            public const string COURSE_ID = "CourseId";
            public const string COURSE_CODE = "CourseCode";
            public const string COURSE_NAME = "CourseName";
        }
        public struct StoredProcedures
        {
            public const string SP_GET_PLC_COURSE_FILTERS = $"{PLC_UTILITIES}.get_PLCCourse_Filters";
            public const string SP_GET_PLC_COURSES = $"{PLC_UTILITIES}.get_PLCCourses";
            public const string SP_GET_PLC_COURSE_ID = $"{PLC_UTILITIES}.get_PLCCourses";
            public const string SP_INSERT_PLC_COURSE = $"{PLC_UTILITIES}.insert_PLCsToCourse";
            public const string SP_DELETE_PLC_COURSE = $"{PLC_UTILITIES}.delete_PLCsFromCourse";
            public const string SP_GET_UNASSIGNED_PLC_COURSES = $"{PLC_UTILITIES}.get_UnassignedPLCCourses";

            public const string SP_INSERT_JOB_DESCRIPTION = $"{PLC_UTILITIES}.INSERT_JOBDESCRIPTION";
            public const string SP_GET_PLC_JOB_DESC_FILES = $"{PLC_UTILITIES}.get_PLCJobDescFiles";
        }
    }
}
