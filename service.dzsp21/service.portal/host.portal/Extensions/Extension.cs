using access.portal.Data;
using access.portal.Interface;

using AutoMapper;

using component.authentication;
using component.authorization;
using component.caching;
using component.common.configuration;
using component.common.model;
using component.communication;
using component.helper;
using component.logger;
using component.repository;
using component.sessiontoken;
using component.swagger;

using engine.portal;
using engine.portal.Interface;
using engine.portal.MapperProfile;

using host.portal.cronjobs;
using host.portal.CronJobs;
using model.portal;

namespace host.portal.extensions
{
    public static class Extension
    {
        public static WebApplicationBuilder AddServiceCollection(this WebApplicationBuilder webApplicationBuilder)
        {
            var appSettings = AppSettings.build(webApplicationBuilder.Configuration);

            appSettings.ContentRootPath = webApplicationBuilder.Environment.ContentRootPath;

            webApplicationBuilder.Services.AddSingleton<AppSettings>(appSettings);
            webApplicationBuilder.Services.AddCorsMiddleware(appSettings.Cors);
            webApplicationBuilder.Services.AddControllers();
            webApplicationBuilder.Services.AddCustomAuthentication().AddJwtAuthentication(appSettings.JWTSettigns);
            webApplicationBuilder.Services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
            webApplicationBuilder.Services.AddTransient<ISessionTokenHandler, SessionTokenHandler>();
            webApplicationBuilder.Services.AddCustomAuthorization();
            webApplicationBuilder.Services.AddAutoMapper();
            webApplicationBuilder.Services.AddCustomSwagger();
            webApplicationBuilder.Services.AddLogger();
            webApplicationBuilder.Services.AddHelpers();
            webApplicationBuilder.Services.AddCaching();
            webApplicationBuilder.Services.AddCommunicationService();
            webApplicationBuilder.Services.AddAccess();
            webApplicationBuilder.Services.AddEngine();
            webApplicationBuilder.Services.AddCronJobs(appSettings.CronJobs);

            webApplicationBuilder.Services.AddSingleton<UserApplicationAccess>(new UserApplicationAccess());
            webApplicationBuilder.Services.AddSingleton<GetAppSettingResponseModel>(new GetAppSettingResponseModel());

            return webApplicationBuilder;
        }

        public static void AddAutoMapper(this IServiceCollection services)
        {
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new EngineMapperProfile());
            });
            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);
        }

        public static IServiceCollection AddAccess(this IServiceCollection services)
        {
            services.AddTransient<IOracleRepository, OracleRepository>();
            services.AddTransient<IUserData, UserData>();
            services.AddTransient<IAnnexData, AnnexData>();
            services.AddTransient<IDepartmentData, DepartmentData>();
            services.AddTransient<IPLCData, PLCData>();
            services.AddTransient<IEmailNotificationData, EmailNotificationData>();
            services.AddTransient<IJobStatusData, JobStatusData>();
            services.AddTransient<IJobHistoryData, JobHistoryData>();
            services.AddTransient<IEmailTemplateData, EmailTemplateData>();
            services.AddTransient<IAppSettingData, AppSettingData>();
            services.AddTransient<IEmployeeRoleData, EmployeeRoleData>();
            services.AddTransient<IRoleData, RoleData>();
            services.AddTransient<IAuditLogData, AuditLogData>();
            services.AddTransient<IGroupApproverData, GroupApproverData>();
            services.AddTransient<IFormEngineData, FormEngineData>();
            return services;
        }

        public static IServiceCollection AddEngine(this IServiceCollection services)
        {
            services.AddTransient<IUserEngine, UserEngine>();
            services.AddTransient<IAnnexEngine, AnnexEngine>();
            services.AddTransient<IDepartmentEngine, DepartmentEngine>();
            services.AddTransient<IPLCEngine, PLCEngine>();
            services.AddTransient<IEmailNotificationEngine, EmailNotificationEngine>();
            services.AddTransient<IJobStatusEngine, JobStatusEngine>();
            services.AddTransient<IJobHistoryEngine, JobHistoryEngine>();
            services.AddTransient<IRoleEngine, RoleEngine>();
            services.AddTransient<IAuditLogEngine, AuditLogEngine>();
            services.AddTransient<IGroupApproverEngine, GroupApproverEngine>();
            services.AddTransient<IFormEngine, FormEngine>();
            return services;
        }

        public static IServiceCollection AddCronJobs(this IServiceCollection services, component.common.model.CronJobs cronJobs)
        {
            if (cronJobs.EnableEmailNotification)
                services.AddHostedService<SendEmailNotificationJob>();

            if (cronJobs.DisableUserAccountFlag)
                services.AddHostedService<DisableUserAccountJob>();

            if (cronJobs.EnableLockedAccountFlag)
                services.AddHostedService<EnableLockedAccountJob>();

            if (cronJobs.ProviderScheduleNotificationFlag)
                services.AddHostedService<ProviderScheduleNotificationJob>();

            if (cronJobs.TerminateUserAccountFlag)
                services.AddHostedService<TerminateUserAccountJob>();

            return services;
        }
    }
}
