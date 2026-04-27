namespace component.common.model.Struct.EPortal.ApiRoute
{
    public struct DepartmentApiRoute
    {
        public struct Name
        {
            public const string Edit = "department.edit";
            public const string List = "department.list";
        }
        public struct Route
        {
            public const string Global = "api/department";
            public const string List = "list";
            public const string Edit = "{id}";
        }
        public struct Error
        {

        }
    }
}
