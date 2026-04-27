
namespace component.common.model.Struct.MyTraining.Database
{
    public struct CourseEmployees
    {
        public class Parameters
        {
            public const string COURSE_EMPLOYEE_ID = "pecrKey";
            public const string COURSE_ID = "pcrsKey";
            public const string EMPLOYEE_ID = "pempKey";
            public const string LOCATION = "pecrLoc";
            public const string PLC_ID = "pPLC";
            public const string COMPLETE_DATE = "pCompDate";
            public const string FILE_ID = "pfilKey";
            public const string FILE_NAME = "pfilName";
            public const string FILE_SIZE = "pfilSize";
            public const string FILE_TYPE = "pfilType";
            public const string FILE_PATH = "pfilPath";
            public const string NEW_FILE_PATH = "pnewFilPath";
            public const string EXPIRES = "pExpires";
            public const string PROVIDER_ID = "pPRVKEY";
            public const string EXPIRY_DATE = "pExpDate";
            public const string ROSTER_KEY = "pROSKEY";

            public const string COURSES_EMPLOYEES_REF_CURSOR = "pempTrnRecCursor";
        }

        public class Columns
        {
            public const string COURSE_EMPLOYEE_ID = "ECR_KEY";
            public const string COURSE_ID = "CRS_KEY";
            public const string COURSE_NAME = "CRS_DESC";
            public const string EMPLOYEE_ID = "USR_EMPID";
            public const string LOCATION = "CRS_LOCATION";
            public const string COMPLETE_DATE = "CRS_COMPDATE";
            public const string EXPIRY_DATE = "CRS_EXPDATE";
            public const string PLC_CODE = "PLC_CODE";
            public const string ANNEX_NO = "ANX_NO";
            public const string FILE_ID = "FIL_KEY";
            public const string DEPARTMENT_ID = "DEP_KEY";
            public const string DEPARTMENT_NAME = "DEP_DESCIRPTION";
            public const string CLASS = "CLASS";
            public const string PROVIDER_ID = "PRV_KEY";
            public const string PROVIDER_NAME = "PROVIDER";
            public const string FREQUENCY = "FREQUENCY";
        }
        public class Fields
        {
            public const string COURSE_EMPLOYEE_ID = "CourseEmployeeId";
            public const string COURSE_ID = "CourseId";
            public const string EMPLOYEE_ID = "EmployeeId";
            public const string LOCATION = "Location";
            public const string COMPLETE_DATE = "CompleteDate";
            public const string EXPIRY_DATE = "ExpiryDate";
            public const string CLASSIFICATION = "Classification";
        }

        public struct StoredProcedures
        {
            public const string SP_INSERT_COURSE_EMPLOYEE = "tracking.Employee_Utilities.insert_EmpTrnRec";
            public const string SP_UPDATE_COURSE_EMPLOYEE = "tracking.Employee_Utilities.update_EmpTrnRec";
            public const string SP_GET_COURSE_EMPLOYEES = "tracking.Employee_Utilities.get_EmpTrnRec";
            public const string SP_DELETE_COURSE_EMPLOYEE = "tracking.Employee_Utilities.delete_EmpTrnRec";
        }
    }
}
