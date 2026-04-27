namespace component.common.model.Struct.EPortal.ApiRoute
{
    public struct GroupApproverApiRoute
    {
        public struct Name
        {
            public const string Add = "groupapprover.add";
            public const string Filter = "groupapprover.filter";
            public const string List = "groupapprover.list";
            public const string Edit = "groupapprover.edit";
            public const string Update = "groupapprover.update";
            public const string Delete = "groupapprover.delete";
        }
        public struct Route
        {
            public const string Global = "api/groupapprover";
            public const string List = "list";
            public const string Edit = "{id}";
            public const string Add = "";
            public const string Update = "";
            public const string Filter = "filter";
            public const string Delete = "{id}";
            public const string Application = "application";
        }
        public struct Error
        {

        }
    }
}
