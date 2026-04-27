namespace component.common.model.Struct.MyTraining.Database
{
    public struct Employees
    {
        private const string EMPLOYEE_UTILITIES = "tracking.Employee_Utilities";
        public class Parameters
        {
            public const string EMPLOYEES_FILTERS_REF_CURSOR = "cvEmployeeFilters";
            public const string EMPLOYEES_REF_CURSOR = "cvEmployees";
            public const string EMPLOYEE_ID = "employeeId";

            public const string EMPLOYEES_RECORD_FILTERS_REF_CURSOR = "cvEmployeeRecordFilters";
            public const string EMPLOYEES_ARCHIVED_RECORD_REF_CURSOR = "cvEMPLOYEEARCHIVEDRECORD";
            public const string CURRENT_RECORDS_REF_CURSOR = "cvEMPLOYEECURRENTRECORD";

            public const string EMPLOYEES_CURRENT_ARCHIVED_REF_CURSOR = "cvEMPLOYEECURRENTARCHIVEDRECORD";
            public const string RECORD_ID = "recKey";
            public const string USER_ID = "userId";
        }
        public class Filters
        {
            public const string EMPLOYEE_ID = "employeeid";
            public const string ANNEXES = "annexes";
            public const string DEPARTMENTS = "departments";
            public const string PLCS = "plcs";
            public const string SUPERVISORS = "supervisors";
            public const string CLASSES = "classes";
            public const string STATUS = "status";

            public const string COURSE_CODES = "courseCodes";
            public const string COURSE_NAMES = "courseNames";
            public const string COURSE_CLASSIFICATIONS = "classificationIds";
            public const string PROVIDERS = "providerIds";
            public const string FREQUENCIES = "frequencyIds";
            public const string REQUIRED_TRAININGS = "requiredtrainings";
            public const string COMPLETION_START_DATE = "completionStartDate";
            public const string COMPLETION_END_DATE = "completionEndDate";
            public const string EXPIRATION_START_DATE = "expirationStartDate";
            public const string EXPIRATION_END_DATE = "expirationEndDate";

        }
        public class Columns
        {
            public const string EMPLOYEE_ID = "EMPL_ID";
            public const string EMPLOYEE_NAME = "EMPL_NAME";
            public const string ANNEX_ID = "ANX_KEY";
            public const string ANNEX_NO = "ANX_NO";
            public const string ANNEX_NAME = "ANX_NAME";
            public const string DEPARTMENT_ID = "DEP_KEY";
            public const string DEPARTMENT_NAME = "DEP_NAME";
            public const string DEPARTMENT_DESCRIPTION = "DEP_DESCRIPTION";
            public const string PLC_ID = "PLC_KEY";
            public const string PLC_CODE = "PLC_CODE";
            public const string PLC_NAME = "PLC_NAME";
            public const string SUPERVISOR_ID = "SPVR_KEY";
            public const string SUPERVISOR_NAME = "SPVR_NAME";
            public const string CLASS = "EMPL_CLASS";
            public const string STATUS_ID = "EMPL_STATUS";
            public const string EMAIL = "EMAIL";
            public const string CONTACT = "CONTACT";
            public const string ORIGINAL_HIRE_DATE = "ORIGINAL_HIRE_DATE";
            public const string ORGANIZATION_NAME = "ORG_NAME";
            public const string SECONDARY_EMAIL = "SECONDARY_EMAIL";
            public const string SECONDARY_EMAIL_NOTIFY = "SECONDARY_EMAIL_NOTIFY";

            public const string COURSE_PROVIDER_NAME = "PRV_DESCRIPTION";
            public const string COURSE_PROVIDER_ID = "PRV_KEY";
            public const string COURSE_ID = "CRS_KEY";
            public const string COURSE_NAME = "CRS_DESCRIPTION";
            public const string COURSE_CODE = "CRS_CODE";
            public const string COURSE_CLASSIFICATION_ID = "CRS_CLASSIFICATION_ID";
            public const string COURSE_CLASSIFICATION = "CRS_CLASSIFICATION";
            public const string COURSE_FREQUENCY_ID = "VLL_KEY_FREQ";
            public const string COURSE_FREQUENCY = "FREQUENCY";
            public const string COURSE_LOCATION = "CRS_LOCATION";
            public const string COMPLETION_DATE = "CRS_COMPLETIONDATE";
            public const string EXPIRATION_DATE = "CRS_EXPIRATIONDATE";
            public const string REQUIRED_TRAINING = "REQUIRED_TRAINING";
            public const string COURSE_PROVIDER = "PROVIDER";
            public const string SCHEDULE_DATE = "CSC_DATE";
            public const string REQUIREMENT = "REQUIREMENT";
            public const string MANDATORY = "MANDATORY";
            public const string COURSE_FULL_DESC = "CRS_FULL_DESC";
            public const string CSC_LOCATION = "CSC_LOCATION";
            public const string CRS_FULL_DESC = "CRS_FULL_DESC";
            public const string CRS_DESC = "CRS_DESC";
            public const string ROSTER_ID = "ROS_KEY";
            public const string EMPLOYEE_COURSE_ID = "ECR_KEY";
            public const string CREATED_DATE = "CREATED_DATE";
            public const string SCHEDULE_ID = "CSC_KEY";

            public const string FILE_ID = "FIL_KEY";
            public const string FILE_NAME = "FIL_NAME";
            public const string FILE_TYPE = "FIL_TYPE";
            public const string FILE_SIZE = "FIL_SIZE";
            public const string FILE_PATH = "FIL_PATH";
            public const string COURSE_ATTACHMENT = "CRS_ATTACHMENTS";
            public const string COURSE_FREQUENCY_VALUE = "VLL_VALUE_FREQ";

            public const string EMPLOYEE_FULLNAME = "EMPLOYEE_NAME";
        }
        public class Fields
        {
            public const string EMPLOYEE_NAME = "EmployeeName";
            public const string EMPLOYEE_ID = "EmployeeId";

            public const string COURSE_EMPLOYEE_ID = "CourseEmployeeId";
            public const string COURSE_ID = "CourseId";
            public const string LOCATION = "Location";
            public const string COMPLETE_DATE = "CompleteDate";
            public const string EXPIRY_DATE = "ExpiryDate";
            public const string CLASSIFICATION = "Classification";
        }

        public struct StoredProcedures
        {
            public const string SP_GET_EMPLOYEES_FILTERS = $"{EMPLOYEE_UTILITIES}.get_Employees_Filters";
            public const string SP_GET_EMPLOYEES = $"{EMPLOYEE_UTILITIES}.get_Employees";


            public const string SP_GET_EMPLOYEE_BY_ID = $"{EMPLOYEE_UTILITIES}.get_Employee_By_Id";

            public const string SP_GET_EMPLOYEE_CURRENT_RECORDS = $"{EMPLOYEE_UTILITIES}.GET_EMPLOYEE_CURRENT_RECORD";
            public const string SP_GET_EMPLOYEE_CURRENT_RECORD_FILTER = $"{EMPLOYEE_UTILITIES}.GET_EMPLOYEE_CURRENT_RECORD_FILTER";

            public const string SP_GET_EMPLOYEE_ARCHIVED_RECORDS = $"{EMPLOYEE_UTILITIES}.GET_EMPLOYEE_ARCHIVED_RECORD";
            public const string SP_GET_EMPLOYEE_ARCHIVED_RECORD_FILTER = $"{EMPLOYEE_UTILITIES}.GET_EMPLOYEE_ARCHIVED_RECORD_FILTER";

            public const string SP_GET_EMPLOYEE_SCHEDULE_RECORDS = $"{EMPLOYEE_UTILITIES}.get_Employee_Training_Schedule";

            public const string SP_GET_EMPLOYEE_CURRENT_RECORDS_BYID = $"{EMPLOYEE_UTILITIES}.GET_EMPLOYEE_CURRENT_RECORD_BYID";
            public const string SP_GET_EMPLOYEE_ARCHIVED_RECORDS_BYID = $"{EMPLOYEE_UTILITIES}.GET_EMPLOYEE_ARCHIVED_RECORD_BYID";
            public const string SP_DELETE_EMP_CURRENT_ARCHIVED_RECORD = $"{EMPLOYEE_UTILITIES}.DELETE_EMP_CURRENT_ARCHIVED_RECORD";
        }
    }
}
