namespace component.common.model.Struct.EPortal.ApiRoute
{
    public struct FormEngineApiRoute
    {
        public struct Name
        {
            public const string Filter = "formengine.filter";
            public const string List = "formengine.list";
            public const string Export = "formengine.export";
            public const string Edit = "formengine.edit";
            public const string Content = "formengine.content";
            public const string Approvers = "formengine.approvers";
            public const string AddApprovers = "formapprover.add";
            public const string AddDetail = "formdetail.add";
            public const string AddContent = "formcontent.add";
        }
        public struct Route
        {
            public const string Global = "api/formengine";
            public const string List = "list";
            public const string Filter = "filter";
            public const string Export = "export";
            public const string Edit = "{id}";
            public const string Content = "content/{id}";
            public const string Approvers = "approvers/{id}";
            public const string AddApprovers = "approvers";
            public const string AddDetail = "formdetail";
            public const string AddContent = "formcontent";
        }
        public struct Error
        {
        }
    }
}
