namespace component.common.model.Struct.EPortal.Database
{
    public struct Users
    {
        public class Parameters
        {
            public const string EMPLOYEE_ID = "employeeid";
            public const string YEAR_OF_BIRTH = "birthyear";
            public const string PRIMARY_EMAIL = "primaryemail";
            public const string FIRST_NAME = "fname";
            public const string LAST_NAME = "lname";
            public const string PASSWORD = "password";
            public const string EMAIL = "email";
            public const string SECONDARY_EMAIL = "secondemail";
            public const string PHONE_NUMBER = "phonenumber";
            public const string ANNEX_KEY = "annexkey";
            public const string DEP_KEY = "depkey";
            public const string JOB_POSITION = "jobposition";
            public const string SUPERVISOR_ID = "spvrkey";
            public const string SUPERVISOR_NAME = "spvrname";
            public const string SUPERVISOR_EMAIL = "spvremail";
            public const string STATUS = "status";
            public const string FAILED_LOGIN_DT = "failedlogindt";
            public const string LAST_LOGON = "lastlogon";
            public const string FAILED_LOGIN_ATTEMPT = "failedloginattempt";
            public const string FAILED_REGISTRATION_ATTEMPT = "failedregattempt";
            public const string SECONDARY_EMAIL_NOTIFY = "secemailnotify";
            public const string DATE_OF_BIRTH = "birthdt";
            public const string TERMINATION_DATE = "terminatedt";
            public const string REGISTRATION_DATE = "registerdt";
            public const string HIRE_DATE = "hiredt";
            public const string LAST_PASSWORD_CHANGE_DATE = "changepswddt";
            public const string MAX_PASSWORD_HISTORY = "maxpswdhistotymaintain";
            public const string PHONE_NUMBER_TYPE = "phonenumbertype";
            public const string THUMB_PRINT = "thumbprint";
            public const string EXPIRATION_DATE = "expirationdate";
            public const string ISSUER_NAME = "issuername";
            public const string OUT_RESULT = "outresult";
            public const string EROLL_REF_CURSOR = "cvENROLL";
            public const string EMP_REF_CURSOR = "cvEMP";
            public const string PREREG_REF_CURSOR = "cvPREREG";
            public const string FAILED_REGISTRATION_ATTEMPT_DATE = "failedattemptdt";

            public const string REMAINING_REF_CURSOR = "cvREMAININDAYS";

            public const string ROLE_ID = "roleId";

            public const string UNLOCK_TIME = "unlocktime";
            public const string RESETDAY = "resetday";
            public const string INACTIVE_DAYS = "inactivedays";
            public const string ACTIVE_DAYS = "activedays";
            public const string EMP_PSWD_HISTORY_CURSOR = "cvPSWDHISTORY";

            public const string START_DATE = "startdate";
            public const string END_DATE = "enddate";
            public const string CRS_SCHEDULE_REF_CURSOR = "cvCrsSchedule";

            public const string ROLE_PERMISSION_REF_CURSOR = "cvPERMISSIONCURSOR";


            public const string TABLE_KEY = "tableKey";
            public const string USR_SETTING_REF_CURSOR = "cvUSRSETTING";


            public const string ADMIN_USERS_REF_CURSOR = "cvAdminUsers";
            public const string APP_IDs = "appIds";

            public const string SEARCH_KEY = "searchkey";
            public const string SORT_COLUMN = "sortcolumn";
            public const string SORT_DIRECTION = "sortdirection";
            public const string PAGE_INDEX = "pageindex";
            public const string PAGE_SIZE = "pagesize";
            public const string TOTAL_RECORD = "totalrecord";
            public const string EMP_FILTER_REF_CURSOR = "cvEmployeeFilter";
        }
        public class SearchKeys
        {

        }

        public class Columns
        {
            public const string EMPLOYEE_ID = "EMPL_ID";
            public const string PASSWORD = "PASSWORD";
            public const string FIRST_NAME = "FIRST_NAME";
            public const string LAST_NAME = "LAST_NAME";
            public const string PRIMARY_EMAIL = "EMAIL";
            public const string SECONDARY_EMAIL = "SECONDARY_EMAIL";
            public const string PHONE_NUMBER = "PHONE_NUMBER";
            public const string PHONE_NUMBER_TYPE = "PHONE_NUMBER_TYPE";
            public const string ANNEX = "ANNEX";
            public const string ANNEX_DESC = "ANNEXDESC";
            public const string DEPARTMENT = "DEPARTMENT";
            public const string JOB_POSITION = "JOB_POSITION";
            public const string SUPERVISOR_NAME = "SPVR_NAME";
            public const string SUPERVISOR_EMAIL = "SPVR_EMAIL";
            public const string STATUS = "STATUS";
            public const string HIRE_DATE = "ORIG_HIRE_DT";
            public const string REGISTRATION_DATE = "REGISTRATION_DT";
            public const string TERMINATION_DATE = "TERMINATION_DT";
            public const string DATE_OF_BIRTH = "BIRTH_DT";
            public const string ANNEX_KEY = "ANNEX_KEY";
            public const string DEP_KEY = "DEP_KEY";
            public const string SECONDARY_EMAIL_NOTIFY = "SECONDARY_EMAIL_NOTIFY";
            public const string FAILED_REGISTRATION_ATTEMPT = "FAILED_REGISTRATION_ATTEMPT";
            public const string FAILED_REGISTRATION_ATTEMPT_DT = "FAILED_REGISTRATION_ATTEMPT_DT";

            public const string FAILED_LOGIN_ATTEMPT = "FAILED_LOGIN_ATTEMPT";
            public const string LAST_LOGON = "LAST_LOGON";
            public const string FAILED_LOGIN_DT = "FAILED_LOGIN_DT";
            public const string LASTPSWD_CHANGE_DT = "LASTPSWD_CHANGE_DT";
            public const string THUMB_PRINT = "THUMB_PRINT";
            public const string EXPIRATION_DATE = "EXPIRATION_DATE";
            public const string ISSUER_NAME = "ISSUER_NAME";

            public const string USR_KEY = "USR_KEY";
            public const string USR_PASSWORD = "USR_PASSWORD";
            public const string USR_FIRST_NAME = "USR_FIRST_NAME";
            public const string USR_LAST_NAME = "USR_LAST_NAME";
            public const string USR_EMAIL = "USR_EMAIL";
            public const string USR_PRIMARY_PHONE = "USR_PRIMARY_PHONE";
            public const string USR_STATUS = "USR_STATUS";
            public const string USR_ANNEX = "ANNEX";
            public const string USR_ANNEX_DESC = "ANNEXDESC";
            public const string USR_DEPARTMENT = "DEPARTMENT";
            public const string USR_JOB_POSITION = "JOB_POSITION";
            public const string USR_SUPERVISOR_ID = "SPVR_KEY";
            public const string USR_SUPERVISOR_NAME = "SPVR_NAME";
            public const string USR_SUPERVISOR_EMAIL = "SPVR_EMAIL";
            public const string USR_HIRE_DATE = "HIRE_DATE";
            public const string USR_BIRTH_DATE = "BIRTH_DATE";

            public const string USR_EMP_ID = "USR_EMP_ID";

            public const string ROLE_ID = "ROLE_ID";
            public const string MODULE_ID = "MODULE_ID";
            public const string MODULE_NAME = "MODULE_NAME";
            public const string ROLE_NAME = "ROLE_NAME";
            public const string APPID = "APP_ID";
            public const string APP_NAME = "APP_NAME";
            public const string IS_VIEW = "IS_VIEW";
            public const string IS_ADD = "IS_ADD";
            public const string IS_EDIT = "IS_EDIT";
            public const string IS_DELETE = "IS_DELETE";
            public const string IS_DEFAULT = "IS_DEFAULT";
            public const string IS_DEPARTMENT_BASE = "IS_DEPARTMENT_BASE";
            public const string DEP_KEYS = "DEP_KEYS";

            public const string USER_ID = "USER_ID";
            public const string TABLE_KEY = "TABLE_KEY";
            public const string SETTINGS = "SETTINGS";
        }

        public class Field
        {
            public const string EMPLOYEE_ID = "EmployeeId";
            public const string EMAIL = "Email";
            public const string PHONE_NUMBER = "PhoneNumber";
            public const string PASSWORD = "Password";
            public const string YEAR_OF_BIRTH = "YearofBirth";
            public const string LAST_NAME = "LastName";

            public const string CURRENT_PASSWORD = "CurrentPassword";
            public const string NEW_PASSWORD = "NewPassword";
            public const string CONFIMR_PASSWORD = "ConfirmPassword";
            public const string FIRST_NAME = "FirstName";
            public const string ANNEX = "Annex";
            public const string DEPARTMENT = "Department";
            public const string JOB_POSITION = "JobPosition";
            public const string STATUS = "Status";
            public const string ASSIGN_DATE = "AssignDate";
            public const string EXPIRY_DATE = "ExpiryDate";
            public const string EMPLOYEE_NAME = "EmployeeName";
            public const string PHONE_NUMBER_TYPE = "PhoneNumberType";
        }

        public struct StoredProcedures
        {
            public const string SP_CREATE_USER = "EPORTAL.EMPLOYEE_UTILITIES.INSERT_EMPLOYEE";
            public const string SP_UPDATE_USER = "EPORTAL.EMPLOYEE_UTILITIES.UPDATE_EMPLOYEE";
            public const string SP_UPDATE_PROFILE = "EPORTAL.EMPLOYEE_UTILITIES.UPDATE_PROFILE";
            public const string SP_GET_USER_FOR_ENROLLMENT = "EPORTAL.EMPLOYEE_UTILITIES.GET_ENROLLMENT";
            public const string SP_GET_USERS = "EPORTAL.EMPLOYEE_UTILITIES.GET_EMPLOYEES";
            public const string SP_GET_USER_BY_ID = "EPORTAL.EMPLOYEE_UTILITIES.GET_EMPLOYEE_BY_ID";
            public const string SP_UPDATE_REGESTRATION_USER = "EPORTAL.EMPLOYEE_UTILITIES.UPDATE_REGESTRATION";
            public const string SP_UPSERT_PREREGESTRATION_USER = "EPORTAL.EMPLOYEE_UTILITIES.UPSERT_PREREGISTRATION";
            public const string SP_GET_PREREGESTRATION_BY_ID = "EPORTAL.EMPLOYEE_UTILITIES.GET_PREREGISTRATION";
            public const string SP_DELETE_PREREGESTRATION_BY_ID = "EPORTAL.EMPLOYEE_UTILITIES.DELETE_PREREGISTRATION";


            public const string SP_UPDATE_LOGIN_ACTIVITY = "EPORTAL.EMPLOYEE_UTILITIES.UPDATE_LOGIN_ACTIVITY";
            public const string SP_UNLOCK_ACCOUNT = "EPORTAL.EMPLOYEE_UTILITIES.UNLOCK_ACCOUNT";
            public const string SP_GET_REMAINING_DAYS_TO_DISABLE_ACCOUNT = "EPORTAL.EMPLOYEE_UTILITIES.GET_REMAINING_DAYS_TO_DISABLE_ACCOUNT";
            public const string SP_UPDATE_PASSWORD_USER = "EPORTAL.EMPLOYEE_UTILITIES.UPDATE_EMPLOYEE_PASSWORD";

            public const string SP_GET_TRAINING_SCHEDULE_NOTIFICATION = "EPORTAL.EMAILNOTIFICATION_UTILITIES.GET_TRAINING_SCHEDULE_NOTIFICATION";

            public const string SP_GET_EMPLOYEE_PERMISSIONS = "EPORTAL.EMPLOYEE_UTILITIES.GET_EMPLOYEE_PERMISSIONS";
            public const string SP_GET_PASSWORD_HISTORY = "EPORTAL.EMPLOYEE_UTILITIES.GET_PASSWORD_HISTORY";
            public const string SP_GET_EMPLOYEES_BY_ROLE_ID = "EPORTAL.EMPLOYEE_UTILITIES.GET_EMPLOYEES_BY_ROLE_ID";


            public const string GET_USER_SETTING_BY_TABLE_KEY = "EPORTAL.USERSETTING_UTILITIES.GET_USERSETTING_BY_TABLE_KEY";

            public const string GET_ADMIN_USERS_BY_APPIDS = "EPORTAL.EMPLOYEE_ROLE_UTILITIES.GET_ADMIN_USERS_BY_APPIDS";
            public const string TERMINATE_EMPLOYEES = "EPORTAL.EMPLOYEE_UTILITIES.TERMINATE_EMPLOYEES";

            public const string SP_GET_ALL_USER = "EPORTAL.EMPLOYEE_UTILITIES.GET_EMPLOYEES";
            public const string SP_GET_EMPLOYEE_FILTER = "EPORTAL.EMPLOYEE_UTILITIES.GET_EMPLOYEE_FILTER";

            public const string SP_UPDATE_PKI_DETAIL = "EPORTAL.EMPLOYEE_UTILITIES.UPDATE_PKI_DETAIL";
            public const string SP_GET_USER_BY_THUMB_PRINT = "EPORTAL.EMPLOYEE_UTILITIES.GET_USER_BY_THUMB_PRINT";

        }
    }
}
