namespace component.common.model.Struct.MyTraining.ApiRoute
{
    public struct RosterApiRoute
    {
        public struct Name
        {
            public const string Add = "roster.add";
            public const string Edit = "roster.edit";
            public const string Update = "roster.udpate";
            public const string UpdateStatus = "roster.updatestatus";
            public const string Delete = "roster.delete";
            public const string Filter = "roster.filter";
            public const string List = "roster.list";
            public const string Export = "roster.export";
            public const string Employees = "roster.employees";
            public const string UploadCertificate = "roster.uploadcertificate";
            public const string DeleteCertificate = "roster.deletecertificate";
            public const string DownloadCertificate = "roster.downloadcertificate";
        }
        public struct Route
        {
            public const string Global = "api/roster";
            public const string Filter = "filter";
            public const string List = "list";
            public const string Add = "";
            public const string Edit = "";
            public const string Update = "";
            public const string UpdateStatus = "updatestatus";
            public const string Delete = "delete";
            public const string Employees = "employees";
            public const string Export = "export";
            public const string UploadCertificate = "uploadcertificate";
            public const string DeleteCertificate = "deletecertificate";
            public const string DownloadCertificate = "downloadcertificate";
        }
        public struct Error
        {
            public const string MAX_LIMIT_EXCEEDED = "MaxLimitExceeded";
            public const string NO_AVAILABLE_SEATS = "NoAvailableSeats";
        }
    }
}
