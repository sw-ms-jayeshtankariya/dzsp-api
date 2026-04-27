namespace component.common.model.Struct.MyTraining.ApiRoute
{
    public struct CourseApiRoute
    {
        public struct Name
        {
            public const string Add = "course.add";
            public const string Edit = "course.edit";
            public const string Update = "course.udpate";
            public const string Delete = "course.delete";
            public const string List = "course.list";
            public const string Filter = "course.filter";
            public const string Providers = "course.providers";
        }
        public struct Route
        {
            public const string Global = "api/course";
            public const string List = "list";
            public const string Providers = "providers";
            public const string Filter = "filter";
            public const string Add = "";
            public const string Edit = "{id}";
            public const string Update = "";
            public const string Delete = "";
        }
        public struct Error
        {

        }
    }
}
