namespace component.common.model.Struct.EPortal.Database
{
    public struct EmployeeRoles
    {
        public class Parameters
        {
            public const string EMPROLE_REF_CURSOR = "cvEmpRole";
            public const string ROLE_NAME = "rolename";
            public const string APP_NAME = "applicationame";
            public const string EMPL_ID = "employeeid";
            public const string ROLE_ID = "roleid";
            public const string MODIFIED = "modifeddate";
            public const string MODIFIEDBY = "modificationby";
            public const string ASSIGN_DT = "assigndate";
            public const string EXPIRE_DT = "expiredate";
            public const string EMPLOYEE_ROLE_TABLE_TYPE = "EMPLOYEE_ROLE_TABLE_TYPE";
            public const string EMPLOYEE_ROLE_RECORD = "EMPLOYEE_ROLE_RECORD";
            public const string EMPLOYEE_ROLE_DATA = "roleData";
        }
        public class SearchKeys
        {
        }
        public class DBColumns
        {
            public const string EMPROLE_ID = "EMPROLE_ID";
            public const string EMPL_ID = "EMPL_ID";
            public const string ROLE_ID = "ROLE_ID";
            public const string ROLE_NAME = "ROLE_NAME";
            public const string APP_ID = "APP_ID";
            public const string APP_NAME = "APP_NAME";
            public const string MODIFIED = "MODIFIED";
            public const string MODIFIEDBY = "MODIFIEDBY";
            public const string ASSIGN_DT = "ASSIGN_DT";
            public const string EXPIRE_DT = "EXPIRE_DT";
            public const string DEP_KEYS = "DEP_KEYS";
            public const string STATUS = "STATUS";
        }

        public class Field
        {
        }

        public struct StoredProcedures
        {
            public const string GET_EMPLOYEE_ROLE = "EPORTAL.EMPLOYEE_ROLE_UTILITIES.GET_EMPLOYEE_ROLE";
            public const string INSERT_EMPLOYEE_ROLE = "EPORTAL.EMPLOYEE_ROLE_UTILITIES.INSERT_EMPLOYEE_ROLE";
            public const string GET_EMPLOYEE_ROLE_BY_EMPLID_ROLEID = "EPORTAL.EMPLOYEE_ROLE_UTILITIES.GET_EMPLOYEE_ROLE_BY_EMPLID_ROLEID";
            public const string DELETE_EMPLOYEE_ROLE_BY_ROLEID = "EPORTAL.EMPLOYEE_ROLE_UTILITIES.DELETE_EMPLOYEE_ROLE_BY_ROLEID";

            public const string SP_UPSERT_EMPLOYEE_ROLES_MAPPING = "EPORTAL.EMPLOYEE_ROLE_UTILITIES.UPSERT_EMPLOYEE_ROLES_MAPPING";
        }
    }
}
