namespace component.common.model.Struct.EPortal.Database
{
    public struct GroupApprovers
    {
        public class Parameters
        {
            public const string GROUPS_REF_CURSOR = "cvGROUPS";
            public const string GROUP_USERS_CURSOR = "cvUSERS";
            public const string GRP_KEY = "grpkey";
            public const string STATUS = "status";
            public const string CREATED_BY = "createdby";
            public const string CREATED_DATE = "createddate";
            public const string MODIFIED_DATE = "modifydt";
            public const string MODIFIED_BY = "modifiedby";
            public const string GRP_NAME = "groupname";

            public const string GRP_TYPE = "grouptype";
            public const string NEW_GRP_KEY = "p_return_id";
            public const string EMPL_IDS = "empl_ids";
        }
        public class SearchKeys
        {

        }
        public class DBColumns
        {
            public const string GRP_KEY = "GRP_KEY";
            public const string GRP_TYPE = "GRP_TYPE";
            public const string GRP_NAME = "GRP_NAME";
            public const string USERS = "USERS";
            public const string STATUS = "STATUS";
            public const string CREATED_DATE = "CREATED_DATE";
            public const string CREATED_BY = "CREATED_BY";
            public const string MODIFIED_DATE = "MODIFIED_DATE";
            public const string MODIFIED_BY = "MODIFIED_BY";

            public const string EMPL_ID = "EMPL_ID";
            public const string EMPL_NAME = "EMPL_NAME";
            public const string FIRST_NAME = "FIRST_NAME";
            public const string LAST_NAME = "LAST_NAME";
            public const string ANNEX = "ANNEX";
            public const string DEPARTMENT = "DEPARTMENT";
            public const string ANNEX_KEY = "ANNEX_KEY";
            public const string DEP_KEY = "DEP_KEY";

            public const string EMAIL = "EMAIL";
            public const string SECONDARY_EMAIL = "SECONDARY_EMAIL";
            public const string SECONDARY_EMAIL_NOTIFY = "SECONDARY_EMAIL_NOTIFY";
        }

        public class Field
        {
            public const string GRP_KEY = "GRP_KEY";
            public const string GROUP_NAME = "GroupName";
            public const string USERS = "Users";
            public const string CREATEDBY = "CreatedBy";
            public const string CREATEDDATE = "CreatedDate";
            public const string MODIFIEDBY = "ModifiedBy";
            public const string MODIFIEDDATE = "ModifiedDate";
            public const string GROUP_TYPE = "GroupType";
            public const string APPROVERS = "Approvers";
        }

        public struct StoredProcedures
        {
            public const string GET_GROUPS = "EPORTAL.GROUPS_APPROVERS_UTILITIES.GET_GROUPS";
            public const string GET_GROUP_BY_ID = "EPORTAL.GROUPS_APPROVERS_UTILITIES.GET_GROUP_BY_ID";
            public const string UPSERT_GROUP = "EPORTAL.GROUPS_APPROVERS_UTILITIES.UPSERT_GROUP";
            public const string ADD_GROUP_APPROVERS = "EPORTAL.GROUPS_APPROVERS_UTILITIES.ADD_GROUP_APPROVERS";
            public const string DELETE_GROUP_BY_ID = "EPORTAL.GROUPS_APPROVERS_UTILITIES.DELETE_GROUP_BY_ID";
        }
    }
}
