namespace component.common.model.Struct
{
    public struct DatabaseProvider
    {
        public const string E_PORTAL_CONNECTION = "EPortalConnection";
        public const string MY_TRAINING_CONNECTION = "MyTrainingConnection";
    }

    public struct DatabaseOrderBy
    {
        public const string ASC = "Asc";
        public const string DESC = "Desc";
    }
    public struct DatabaseCommonParam
    {
        public const string SEARCH_KEY = "SearchKey";
        public const string SORT_COLUMN = "SortColumn";
        public const string SORT_DIRECTION = "SortDirection";
        public const string PAGE_INDEX = "PageIndex";
        public const string PAGE_SIZE = "PageSize";
        public const string TOTAL_RECORD = "TotalRecord";
        public const string DEPARTMENT_KEYS = "DepartmentKeys";
    }
    public struct FilterCommonParam
    {
        public const string ID = "Id";
        public const string VALUE = "Value";
        public const string VALUE_2 = "Value2";
        public const string PARENT_ID = "ParentId";
        public const string TYPE = "Type";
    }
}
