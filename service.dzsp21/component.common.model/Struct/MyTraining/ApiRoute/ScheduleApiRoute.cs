namespace component.common.model.Struct.MyTraining.ApiRoute
{
    public struct ScheduleApiRoute
    {
        public struct Name
        {
            public const string Add = "schedule.add";
            public const string Edit = "schedule.edit";
            public const string Update = "schedule.udpate";
            public const string Delete = "schedule.delete";
            public const string Filter = "schedule.filter";
            public const string List = "schedule.list";
            public const string DownloadFile = "schedule.downloadfile";
            public const string GenerateCertificate = "schedule.generatecertificate";
        }
        public struct Route
        {
            public const string Global = "api/schedule";
            public const string Filter = "filter";
            public const string List = "list";
            public const string Add = "";
            public const string Edit = "";
            public const string Update = "";
            public const string Delete = "";
            public const string DownloadFile = "downloadfile";
            public const string GenerateCertificate = "generatecertificate";
        }
        public struct Error
        {
            public const string InvalidCapacity = "InvalidCapacity";
            public const string InvalidScheduleStatus = "InvalidScheduleStatus";
            public const string RostersNotFound = "RostersNotFound";
            public const string InvalidRosterStatus = "InvalidRosterStatus";
            public const string NO_ROSTER_AVAILABLE = "NoRosterAvailable";
            public const string ROSTER_ATTENDANCE = "RosterAttendance";
            public const string ROSTER_COPY_REQUIRED = "RosterCopyRequired";
        }
    }
}
