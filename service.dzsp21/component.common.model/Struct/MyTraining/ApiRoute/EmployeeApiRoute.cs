namespace component.common.model.Struct.MyTraining.ApiRoute
{
    public struct EmployeeApiRoute
    {
        public struct Name
        {
            public const string List = "employee.list";
            public const string Filter = "employee.filter";

            public const string Edit = "employee.edit";

            public const string CurrentRecords = "employee.currentrecords";
            public const string CurrentRecordFilters = "currentrecord.filter";

            public const string ArchivedRecordFilters = "archivedrecord.filter";
            public const string ArchivedRecords = "employee.archivedrecords";

            public const string ScheduleRecords = "employee.schedulerecords";

            public const string DeleteRecord = "employee.deleterecord";
            public const string DownloadFile = "employee.downloadfile";
            public const string UploadCertificate = "employee.uploadcertificate";
        }
        public struct Route
        {
            public const string Global = "api/employee";
            public const string List = "list";
            public const string Filter = "filter";

            public const string Edit = "{id}";
            public const string CurrentRecords = "currentrecords";
            public const string CurrentRecordFilters = "currentrecord/filter/{id}";

            public const string ArchivedRecordFilters = "archivedrecord/filter/{id}";
            public const string ArchivedRecords = "archivedrecords";

            public const string ScheduleRecords = "schedulerecords";
            public const string DeleteRecord = "deleterecord";
            public const string DownloadFile = "downloadfile";
            public const string UploadCertificate = "uploadcertificate";
        }
        public struct Error
        {

        }
    }
}
