namespace component.common.model.Struct.EPortal.ApiRoute
{
    public struct RoleApiRoute
    {
        public struct Name
        {
            public const string Add = "role.add";
            public const string Filter = "role.filter";
            public const string List = "role.list";
            public const string Edit = "role.edit";
            public const string Update = "role.update";
            public const string Delete = "role.delete";
            public const string Application = "application.list";
            public const string VerifyUsers = "role.verifyusers";
            public const string RoleModules = "role.rolemodule";
        }
        public struct Route
        {
            public const string Global = "api/role";
            public const string List = "list";
            public const string Edit = "{id}";
            public const string Add = "";
            public const string Update = "";
            public const string Filter = "filter";
            public const string Delete = "{id}";
            public const string Application = "application";
            public const string RoleId = "verifyusers/{roleId}";
            public const string RoleModules = "rolemodules/{appId}";
        }
        public struct Error
        {

        }
    }
}
