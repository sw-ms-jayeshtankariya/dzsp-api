
namespace component.common.model.Struct.MyTraining.Database
{
    public struct Courses
    {
        public class Parameters
        {
            public const string COURSE_ID = "crsKey";
            public const string COURSE_NAME = "crsDesc";
            public const string COURSE_DETAILS = "crsDetails";
            public const string COURSE_FREQUENCY = "crsFrequency";
            public const string COURSE_CLASSIFICATION = "crsClassification";
            public const string COURSE_ARCHIVE = "crsArchive";
            public const string COURSE_DEPARTMENT_ID = "depKey";
            public const string COURSE_PROVIDER_ID = "prvKey";
            public const string COURSE_ATTACHMENTS = "crsAttachments";
            public const string COURSE_TYPE = "crsType";
            public const string COURSE_PREFIX = "crsPrefix";
            public const string COURSE_CODE = "crsCode";
            public const string COURSE_CREATED_BY = "crsCreatedBy";
            public const string COURSE_MODIFIED_BY = "crsModifiedBy";
            public const string COURSE_ACK_FORM_MAT_ID = "ackmatid";

            public const string COURSE_PCR_ID = "pcrKey";
            public const string COURSE_PLC_ID = "plcKey";
            public const string COURSE_ALTERNATE = "CRSRELATED";

            public const string COURSE_CRP_ID = "crpKey";
            public const string COURSE_IS_PRIMARY_PROVIDER = "crpIsPrimaryProvider";

            public const string PROVIDER_IDS = "providerIds";
            public const string FREQUENCY_IDS = "frequencyIds";
            public const string CLASSIFICATION_IDS = "classificationIds";
            public const string STATUS = "status";
            public const string IS_GET_ALL_BASIC_COURSE_DETAILS = "isGetAllBasicCourseDetails";

            public const string COURSES_REF_CURSOR = "cvCourses";
            public const string COURSES_PRV_REF_CURSOR = "cvCrsList";
            public const string COURSES_KEY_REF_CURSOR = "cvCrsKey";
            public const string COURSES_PLC_REF_CURSOR = "cvPLCCourses";
            public const string COURSES_RELATED_REF_CURSOR = "CVRELATEDCRS";
            public const string COURSES_PROVIDERS_REF_CURSOR = "cvCoursesProviders";
            public const string COURSES_FILTERS_REF_CURSOR = "cvCoursesFilter";
        }
        public class SearchKeys
        {
            public const string NAME = "Name";
        }
        public class Columns
        {
            public const string COURSE_ID = "CRS_KEY";
            public const string COURSE_NAME = "CRS_DESCRIPTION";
            public const string COURSE_CODE = "CRS_CODE";
            public const string COURSE_DETAILS = "CRS_DETAILS";
            public const string COURSE_PROVIDER_ID = "PRV_KEY";
            public const string COURSE_PROVIDER = "PRV_CONTACT";
            public const string COURSE_PROVIDER_NAME = "PRV_DESCRIPTION";
            public const string COURSE_PROVIDER_CODE = "PRV_CODE";
            public const string COURSE_FREQUENCY_ID = "VLL_KEY_FREQ";
            public const string COURSE_FREQUENCY_VALUE = "VLL_VALUE_FREQ";
            public const string COURSE_FREQUENCY = "CRS_FREQUENCY";
            public const string COURSE_TYPE_ID = "VLL_KEY_FREQ";
            public const string COURSE_TYPE = "CRS_FREQUENCY";
            public const string COURSE_ATTACHMENT = "CRS_ATTACHMENTS";
            public const string COURSE_CLASSIFICATION_ID = "VLL_KEY_CLASSIFICATION";
            public const string COURSE_CLASSIFICATION = "CRS_CLASSIFICATION";
            public const string COURSE_STATUS = "CRS_ARCHIVE";
            public const string COURSE_ACK_FORM_MATERIAL_ID = "ACK_MATERIAL_ID";

            public const string COURSE_PCR_ID = "PCR_KEY";
            public const string COURSE_PLC_ID = "PLC_KEY";
            public const string COURSE_PLC_CODE = "PLC_CODE";
            public const string COURSE_PLC_NAME = "PLC_DESCRIPTION";
            public const string COURSE_ANNEX_ID = "ANX_KEY";
            public const string COURSE_DEPARTMENT_ID = "DEP_KEY";

            public const string COURSE_IS_PRIMARY_PROVIDER = "CRP_ISPRIMARYPROVIDER";

        }
        public class Fields
        {
            public const string ID = "Id";
            public const string NAME = "Name";
            public const string CODE = "Code";
            public const string TYPE = "Type";
            public const string PROVIDER = "Provider";
            public const string PROVIDERS = "Providers";
            public const string FREQUENCY = "Frequency";
            public const string ATTACHMENT = "Attachment";
            public const string CLASSIFICATION = "Classification";
            public const string DETAILS = "Details";
            public const string DEPARTMENT = "Department";
            public const string JOB_POSITIONS = "JobPositions";
            public const string ALTERNATE_COURSES = "AlternateCourses";
            public const string STATUS = "Status";
        }
        public class Status
        {
            public const string SCHEDULE = "Schedule";
        }
        public struct StoredProcedures
        {
            public const string SP_INSERT_COURSE = "tracking.Course_Utilities.insert_Course";
            public const string SP_UPDATE_COURSE = "tracking.Course_Utilities.update_CourseDetails";
            public const string SP_GET_COURSES = "tracking.Course_Utilities.get_Courses";
            public const string SP_GET_COURSE_BY_ID = "tracking.Course_Utilities.get_Courses_by_id";
            public const string SP_GET_COURSES_PROVIDER_ID = "tracking.Providers_Utilities.get_Courses";

            public const string SP_INSERT_COURSE_PLC = "tracking.PLC_Utilities.insert_PLCsToCourse";
            public const string SP_DELETE_COURSE_PLC = "tracking.PLC_Utilities.delete_PLCsFromCourse";
            public const string SP_GET_COURSE_PLC = "tracking.PLC_Utilities.get_PLCCourses";

            public const string SP_INSERT_COURSE_PROVIDER = "tracking.Course_Utilities.insert_ProviderToCourse";
            public const string SP_DELETE_COURSE_PROVIDER = "tracking.Course_Utilities.delete_ProviderFromCourse";
            public const string SP_GET_COURSE_PROVIDERS = "tracking.Course_Utilities.get_CourseProviders";

            public const string SP_INSERT_COURSE_ALTERNATE = "tracking.Course_Utilities.UPDATE_RELATED_CRS";
            public const string SP_DELETE_COURSE_ALTERNATE = "tracking.Course_Utilities.DELETE_RELATED_CRS";
            public const string SP_GET_COURSE_ALTERNATES = "tracking.Course_Utilities.GET_RELATED_COURSES";

            public const string SP_GET_COURSES_FILTERS = "tracking.Course_Utilities.get_Courses_Filters";
        }
    }
}
