namespace component.common.model.Struct.EPortal.Database
{
    public struct Roles
    {
        public class Parameters
        {
            public const string ROLES_REF_CURSOR = "cvRole";
            public const string APPLICATION_REF_CURSOR = "cvAPP";
            public const string ROLE_NAME = "rolename";
            public const string APP_ID = "appid";
            public const string ROLE_ID = "roleid";
            public const string ROLE_DESCRIPTION = "roledesc";
            public const string STATUS = "status";
            public const string IS_DELETED = "isdelete";
            public const string CREATED_BY = "creatby";
            public const string CREATED_DATE = "createddate";
            public const string MODIFIED_DATE = "modifydt";
            public const string MODIFIED_BY = "modifyby";
            public const string APP_IDs = "appIds";
            public const string ROLE_MODULE_TABLE_TYPE = "ROLE_MODULE_TABLE_TYPE";
            public const string ROLE_MODULE_RECORD = "ROLE_MODULE_RECORD";


            public const string ROLE_MODULE_DATA = "mappingData";
            public const string ROLE_MODULE_REF_CURSOR = "cvMAPPING";
        }
        public class SearchKeys
        {

        }
        public class DBColumns
        {
            public const string ROLE_ID = "ROLE_ID";
            public const string ROLE_NAME = "ROLE_NAME";
            public const string APPID = "APP_ID";
            public const string ROLE_DESCRIPTION = "ROLE_DESCRIPTION";
            public const string STATUS = "STATUS";
            public const string IS_DELETED = "IS_DELETED";
            public const string CREATED_DATE = "CREATED_DATE";
            public const string CREATED_BY = "CREATED_BY";
            public const string MODIFIED_DATE = "MODIFIED_DATE";
            public const string MODIFIED_BY = "MODIFIED_BY";
            public const string APP_NAME = "APP_NAME";
            public const string IS_DEFAULT = "IS_DEFAULT";
            public const string IS_DEPARTMENT_BASE = "IS_DEPARTMENT_BASE";
            public const string IS_ADMIN = "IS_ADMIN";
            public const string IS_AUTO_ASSIGN = "IS_AUTO_ASSIGN";
        }

        public class Field
        {
            public const string ROLEID = "RoleId";
            public const string ROLENAME = "RoleName";
            public const string APPID = "AppId";
            public const string STATUS = "Status";
        }

        public struct StoredProcedures
        {
            public const string GET_ROLES = "EPORTAL.ROLE_UTILITIES.GET_ROLE";
            public const string SP_CREATE_ROLE = "EPORTAL.ROLE_UTILITIES.INSERT_ROLE";
            public const string SP_UPDATE_ROLE = "EPORTAL.ROLE_UTILITIES.UPDATE_ROLE";
            public const string GET_APPLICATIONS = "EPORTAL.ROLE_UTILITIES.GET_APPLICATION";

            public const string GET_ROLE_MODULE_MAPPING = "EPORTAL.ROLE_MODULE_MAPPING_UTILITIES.GET_ROLE_MODULE_MAPPING";
            public const string UPSERT_ROLE_MODULE_MAPPING = "EPORTAL.ROLE_MODULE_MAPPING_UTILITIES.UPSERT_ROLE_MODULE_MAPPING";
        }

        public class RoleModuleDBColumns
        {
            public const string ID = "ID";
            public const string ROLE_ID = "ROLE_ID";
            public const string MODULE_ID = "MODULE_ID";
            public const string MODULE_NAME = "MODULE_NAME";
            public const string APPID = "APP_ID";
            public const string APP_NAME = "APP_NAME";
            public const string IS_VIEW = "IS_VIEW";
            public const string IS_ADD = "IS_ADD";
            public const string IS_EDIT = "IS_EDIT";
            public const string IS_DELETE = "IS_DELETE";
            public const string CREATED_DATE = "CREATED_DATE";
            public const string CREATED_BY = "CREATED_BY";
            public const string MODIFIED_DATE = "MODIFIED_DATE";
            public const string MODIFIED_BY = "MODIFIED_BY";
            public const string IS_EDITABLE = "IS_EDITABLE";
            public const string ADD_DISABLED = "ADD_DISABLED";
            public const string EDIT_DISABLED = "EDIT_DISABLED";
            public const string VIEW_DISABLED = "VIEW_DISABLED";
            public const string DELETE_DISABLED = "DELETE_DISABLED";
        }
    }
}
