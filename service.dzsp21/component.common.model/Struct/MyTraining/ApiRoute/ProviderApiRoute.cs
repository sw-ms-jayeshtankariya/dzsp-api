namespace component.common.model.Struct.MyTraining.ApiRoute
{
    public struct ProviderApiRoute
    {
        public struct Name
        {
            public const string Add = "provider.add";
            public const string Edit = "provider.edit";
            public const string Update = "provider.update";
            public const string Delete = "provider.delete";
            public const string List = "provider.list";
            public const string Filter = "provider.filter";

            public const string Employees = "provider.employees";
            public const string Employee = "provider.employee";
        }
        public struct Route
        {
            public const string Global = "api/provider";
            public const string List = "list";
            public const string Filter = "filter";
            public const string Add = "";
            public const string Edit = "{id}";
            public const string Update = "";
            public const string Delete = "";

            public const string Employees = "employees";
            public const string Employee = "employee";
        }
        public struct Error
        {

        }
    }
}
