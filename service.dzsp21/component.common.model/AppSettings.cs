using component.common.model.Struct;

using Microsoft.Extensions.Configuration;

namespace component.common.model
{
    public class AppSettings
    {
        public ConnectionStrings ConnectionStrings { get; set; }
        public string Authentication { get; set; }
        public JWTSettigns JWTSettigns { get; set; }
        public string CryptoKey { get; set; }
        public Cors Cors { get; set; }
        public Communications Communications { get; set; }
        public CronJobs CronJobs { get; set; }
        //public AccountPolicy AccountPolicy { get; set; }
        //public FileStorage FileStorage { get; set; }
        public string ContentRootPath { get; set; }
        public static AppSettings build(IConfiguration configuration)
        {
            return new AppSettings()
            {
                ConnectionStrings = new ConnectionStrings()
                {
                    EPortalConnection = configuration.GetSection($"{ConfigurationKey.ConnectionStrings}:{DatabaseProvider.E_PORTAL_CONNECTION}").Value,
                    MyTrainingConnection = configuration.GetSection($"{ConfigurationKey.ConnectionStrings}:{DatabaseProvider.MY_TRAINING_CONNECTION}").Value,
                },
                Authentication = configuration.GetSection(ConfigurationKey.Authentication).Value,
                JWTSettigns = new JWTSettigns()
                {
                    SigningKey = configuration.GetSection(ConfigurationKey.JWTSettigns_SigningKey).Value,
                    HostName = configuration.GetSection(ConfigurationKey.JWTSettigns_HostName).Value,
                    TimeOutMin = int.TryParse(configuration.GetSection(ConfigurationKey.JWTSettigns_TimeOutMin).Value, out int timeOutMin) ? timeOutMin : 30,
                },
                Cors = new Cors()
                {
                    AllowOrigins = configuration.GetSection(ConfigurationKey.Cors_AllowOrigins).Value,
                },
                CryptoKey = configuration.GetSection(ConfigurationKey.CryptoKey).Value,
                Communications = new Communications()
                {
                    MicrosoftGraph = new MicrosoftGraph()
                    {
                        TenantId = configuration.GetSection(ConfigurationKey.MicrosoftGraph_TenantId).Value,
                        ClientId = configuration.GetSection(ConfigurationKey.MicrosoftGraph_ClientId).Value,
                        ClientSecret = configuration.GetSection(ConfigurationKey.MicrosoftGraph_ClientSecret).Value,
                        UserObjectId = configuration.GetSection(ConfigurationKey.MicrosoftGraph_UserObjectId).Value,
                        FromEmailId = configuration.GetSection(ConfigurationKey.MicrosoftGraph_FromEmailId).Value
                    },
                    CompanyName = configuration.GetSection(ConfigurationKey.CompanyName).Value != null ? configuration.GetSection(ConfigurationKey.CompanyName).Value : "DZSP21"
                },
                CronJobs = new CronJobs()
                {
                    DisableUserAccountExpression = configuration.GetSection(ConfigurationKey.CronJobs_DisableUserAccountExpression).Value,
                    DisableUserAccountFlag = bool.TryParse(configuration.GetSection(ConfigurationKey.CronJobs_DisableUserAccountFlag).Value, out bool disableUserAccountFlag) ? disableUserAccountFlag : false,
                    EmailNotificationExpression = configuration.GetSection(ConfigurationKey.CronJobs_EmailNotificationExpression).Value,
                    EnableEmailNotification = bool.TryParse(configuration.GetSection(ConfigurationKey.CronJobs_EnableEmailNotification).Value, out bool enableEmailNotification) ? enableEmailNotification : false,
                    EnableLockedAccountExpression = configuration.GetSection(ConfigurationKey.CronJobs_EnableLockedAccountExpression).Value,
                    EnableLockedAccountFlag = bool.TryParse(configuration.GetSection(ConfigurationKey.CronJobs_EnableLockedAccountFlag).Value, out bool enableLockedAccountFlag) ? enableLockedAccountFlag : false,
                    ProviderScheduleNotificationExpression = configuration.GetSection(ConfigurationKey.CronJobs_ProviderScheduleNotificationExpression).Value,
                    ProviderScheduleNotificationFlag = bool.TryParse(configuration.GetSection(ConfigurationKey.CronJobs_ProviderScheduleNotificationFlag).Value, out bool providerScheduleNotificationFlag) ? providerScheduleNotificationFlag : false,
                    TerminateUserAccountExpression = configuration.GetSection(ConfigurationKey.CronJobs_TerminateUserAccountExpression).Value,
                    TerminateUserAccountFlag = bool.TryParse(configuration.GetSection(ConfigurationKey.CronJobs_TerminateUserAccountFlag).Value, out bool terminateUserAccountFlag) ? terminateUserAccountFlag : false,
                }
            };
        }
    }
    public class JWTSettigns
    {
        public int TimeOutMin { get; set; }
        public string HostName { get; set; }
        public string SigningKey { get; set; }
    }
    public class ConnectionStrings
    {
        public string EPortalConnection { get; set; }
        public string MyTrainingConnection { get; set; }
    }
    public class Cors
    {
        public string AllowOrigins { get; set; }
    }
    public class Communications
    {
        public MicrosoftGraph MicrosoftGraph { get; set; }
        public string CompanyName { get; set; }
    }
    public class MicrosoftGraph
    {
        public string TenantId { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string UserObjectId { get; set; }
        public string FromEmailId { get; set; }
    }
    public class CronJobs
    {
        public string DisableUserAccountExpression { get; set; }
        public bool DisableUserAccountFlag { get; set; }
        public string EmailNotificationExpression { get; set; }
        public bool EnableEmailNotification { get; set; }
        public string EnableLockedAccountExpression { get; set; }
        public bool EnableLockedAccountFlag { get; set; }
        public string ProviderScheduleNotificationExpression { get; set; }
        public bool ProviderScheduleNotificationFlag { get; set; }
        public string TerminateUserAccountExpression { get; set; }
        public bool TerminateUserAccountFlag { get; set; }
    }
}
