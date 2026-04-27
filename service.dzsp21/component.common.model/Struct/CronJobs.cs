namespace component.common.model.Struct
{
    public struct CronJobs
    {
        public class JobStatusColumns
        {
            public const string ID = "ID";
            public const string JOB_NAME = "JOB_NAME";
            public const string LAST_EXECUTION_DATE = "LAST_EXECUTION_DATE";
            public const string IS_PROCESSING = "IS_PROCESSING";
            public const string ID_IU = "ID_IU";
            public const string JOB_NAME_IU = "JOBNAME";
            public const string LAST_EXECUTION_DATE_IU = "LASTEXECUTIONDATE";
            public const string IS_PROCESSING_IU = "ISPROCESSING";
            public const string RETURNVALUE = "returnvalue";
        }
        public class JobHistoryColumns
        {
            public const string ID = "ID";
            public const string JOB_NAME = "JOB_NAME";
            public const string EXECUTION_DATE = "EXECUTION_DATE";
            public const string JOB_STATUS = "JOB_STATUS";
            public const string ERROR_DESCRIPTION = "ERROR_DESCRIPTION";
        }
        public struct StoredProcedures
        {
            public const string GET_JOBSTATUS_BY_NAME = "EPORTAL.CRONJOB_UTILITIES.GET_JOBSTATUS_BY_NAME";
            public const string ADD_JOBSTATUS = "EPORTAL.CRONJOB_UTILITIES.ADD_JOBSTATUS";
            public const string UPDATE_JOBSTATUS = "EPORTAL.CRONJOB_UTILITIES.UPDATE_JOBSTATUS";
            public const string ADD_JOBHISTORY = "EPORTAL.CRONJOB_UTILITIES.ADD_JOBHISTORY";
        }
        public struct JobName
        {
            public const string SEND_EMAIL_NOTIFICATION_JOB = "SendEmailNotificationJob";
            public const string ENABLE_LOCKED_ACCOUNT_JOB = "EnableLockedAccountJob";
            public const string DISABLE_USER_ACCOUNT_JOB = "DisableUserAccountJob";
            public const string PROVIDER_SCHEDULE_NOTIFICATION_JOB = "ProviderScheduleNotificationJob";
            public const string TERMINATE_USER_ACCOUNT_JOB = "TerminateUserAccountJob";
        }
    }
}
