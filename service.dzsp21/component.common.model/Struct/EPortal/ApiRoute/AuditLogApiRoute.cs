namespace component.common.model.Struct.EPortal.ApiRoute
{
    public struct AuditLogApiRoute
    {
        public struct Name
        {
            public const string Filter = "auditlog.filter";
            public const string List = "auditlog.list";
            public const string Export = "auditlog.export";
        }
        public struct Route
        {
            public const string Global = "api/auditlog";
            public const string List = "list";
            public const string Filter = "filter";
            public const string Export = "export";
        }
        public struct Error
        {
        }
    }
}
