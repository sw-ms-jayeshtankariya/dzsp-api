namespace component.common.model.Struct.EPortal.Database
{
    public struct FormEngines
    {
        public class Parameters
        {
            public const string APP_ID = "appid";
            public const string EMPL_NAME = "employeename";
            public const string MODULE_ID = "moduleid";
            public const string FORM_KEY = "formKey";
            public const string GROUP_APPROVERS = "groupApprovers";

            public const string SEARCH_KEY = "searchkey";
            public const string SORT_COLUMN = "sortcolumn";
            public const string SORT_DIRECTION = "sortdirection";
            public const string PAGE_INDEX = "pageindex";
            public const string PAGE_SIZE = "pagesize";

            public const string TOTAL_RECORD = "totalrecord";
            public const string FORMENGINE_REF_CURSOR = "cvFormData";
            public const string FORMCONTENT_REF_CURSOR = "cvFormContent";
            public const string FORMAPPROVER_REF_CURSOR = "cvFormApprovers";
            public const string MIS_ID = "MIS_Id";
            public const string USER_ID = "userID";

            public const string FORM_NAME = "formName";
            public const string FORM_NUMBER = "formNumber";
            public const string FORM_TYPE = "formType";

            public const string FORM_DATA = "formData";
            public const string NEW_FORM_KEY = "p_return_id";

            public const string GROUP_KEY = "groupKey";
        }
        public class Columns
        {
            public const string FORM_KEY = "FORM_KEY";
            public const string FORM_NAME = "FORM_NAME";
            public const string FORM_NUMBER = "FORM_NUMBER";
            public const string APP_ID = "APP_ID";
            public const string APP_NAME = "APP_NAME";
            public const string FORM_TYPE = "FORM_TYPE";
            public const string MIS_ID = "MIS_ID";
            public const string IS_PUBLIC = "IS_PUBLIC";
            public const string VERSION = "VERSION";
            public const string CREATED_BY = "CREATED_BY";
            public const string CREATED_DATE = "CREATED_DATE";
            public const string MODIFIED_BY = "MODIFIED_BY";
            public const string MODIFIED_DATE = "MODIFIED_DATE";
            public const string PENDING_REQUEST = "PENDING_REQUEST";


            public const string FORM_DATA = "FORM_DATA";
            public const string ID = "ID";

            public const string GRP_KEY = "GRP_KEY";
            public const string GRP_NAME = "GRP_NAME";
        }
        public class Field
        {
            public const string FORM_KEY = "formKey";
            public const string MIS_ID = "misId";
            public const string FORM_NAME = "formName";
            public const string FORM_NUMBER = "formNumber";
            public const string FORM_TYPE = "formType";
            public const string FORM_DATA = "formData";
        }
        public struct StoredProcedures
        {
            public const string GET_FORM_ENGINE = "EPORTAL.FORM_ENGINE_UTILITIES.GET_FORM_ENGINE";
            public const string GET_FORM_ENGINE_DETAIL_BY_ID = "EPORTAL.FORM_ENGINE_UTILITIES.GET_FORM_ENGINE_DETAIL_BY_ID";
            public const string GET_FORM_CONTENT_BY_ID = "EPORTAL.FORM_ENGINE_UTILITIES.GET_FORM_CONTENT_BY_ID";
            public const string GET_FORM_APPROVERS_BY_ID = "EPORTAL.FORM_ENGINE_UTILITIES.GET_FORM_APPROVERS_BY_ID";
            public const string UPSERT_FORM_APPROVERS = "EPORTAL.FORM_ENGINE_UTILITIES.UPSERT_FORM_APPROVERS";
            public const string UPSERT_FORM_DETAILS = "EPORTAL.FORM_ENGINE_UTILITIES.UPSERT_FORM_DETAILS";
            public const string UPSERT_FORM_CONTENT = "EPORTAL.FORM_ENGINE_UTILITIES.UPSERT_FORM_CONTENT";
            public const string CREATE_DUPLICATE_FORM_ENGINE = "EPORTAL.FORM_ENGINE_UTILITIES.CREATE_DUPLICATE_FORM_ENGINE";
            public const string GET_FORM_BY_GROUPKEY = "EPORTAL.FORM_ENGINE_UTILITIES.GET_FORM_BY_GROUPKEY";
        }
    }
}
