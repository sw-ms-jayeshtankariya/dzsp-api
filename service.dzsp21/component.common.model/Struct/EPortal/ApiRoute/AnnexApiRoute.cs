namespace component.common.model.Struct.EPortal.ApiRoute
{
    public struct AnnexApiRoute
    {
        public struct Name
        {
            public const string Edit = "annex.edit";
            public const string List = "annex.list";
        }
        public struct Route
        {
            public const string Global = "api/annex";
            public const string List = "list";
            public const string Edit = "{id}";
        }
        public struct Error
        {

        }
    }
}
