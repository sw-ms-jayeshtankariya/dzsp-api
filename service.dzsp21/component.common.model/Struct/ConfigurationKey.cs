namespace component.common.model.Struct
{
    public struct ConfigurationKey
    {
        public const string ConnectionStrings = "ConnectionStrings";
        public const string Authentication = "Authentication";

        public const string JWTSettigns = "JWTSettigns";
        public const string JWTSettigns_SigningKey = "JWTSettigns:SigningKey";
        public const string JWTSettigns_HostName = "JWTSettigns:HostName";
        public const string JWTSettigns_TimeOutMin = "JWTSettigns:TimeOutMin";

        public const string CryptoKey = "CryptoKey";

        public const string Cors = "Cors";
        public const string Cors_AllowOrigins = $"{Cors}:AllowOrigins";

        public const string Communications = "Communications";
        public const string MicrosoftGraph = $"{Communications}:MicrosoftGraph";
        public const string CompanyName = $"{Communications}:CompanyName";
        public const string MicrosoftGraph_TenantId = $"{MicrosoftGraph}:TenantId";
        public const string MicrosoftGraph_ClientId = $"{MicrosoftGraph}:ClientId";
        public const string MicrosoftGraph_ClientSecret = $"{MicrosoftGraph}:ClientSecret";
        public const string MicrosoftGraph_UserObjectId = $"{MicrosoftGraph}:UserObjectId";
        public const string MicrosoftGraph_FromEmailId = $"{MicrosoftGraph}:FromEmailId";

        public const string CronJobs = "CronJobs";
        public const string CronJobs_DisableUserAccountExpression = $"{CronJobs}:DisableUserAccountExpression";
        public const string CronJobs_DisableUserAccountFlag = $"{CronJobs}:DisableUserAccountFlag";
        public const string CronJobs_EmailNotificationExpression = $"{CronJobs}:EmailNotificationExpression";
        public const string CronJobs_EnableEmailNotification = $"{CronJobs}:EnableEmailNotification";
        public const string CronJobs_EnableLockedAccountExpression = $"{CronJobs}:EnableLockedAccountExpression";
        public const string CronJobs_EnableLockedAccountFlag = $"{CronJobs}:EnableLockedAccountFlag";
        public const string CronJobs_ProviderScheduleNotificationExpression = $"{CronJobs}:ProviderScheduleNotificationExpression";
        public const string CronJobs_ProviderScheduleNotificationFlag = $"{CronJobs}:ProviderScheduleNotificationFlag";
        public const string CronJobs_TerminateUserAccountExpression = $"{CronJobs}:TerminateUserAccountExpression";
        public const string CronJobs_TerminateUserAccountFlag = $"{CronJobs}:TerminateUserAccountFlag";
    }
}
