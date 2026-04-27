using access.mytraining.Data;
using access.mytraining.Interface;
using access.portal.Data;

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

using engine.mytraining;
using engine.mytraining.Interface;
using engine.portal;
using engine.portal.MapperProfile;
using model.mytraining;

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
            webApplicationBuilder.Services.AddAccess();
            webApplicationBuilder.Services.AddEngine();
            webApplicationBuilder.Services.AddAutoMapper();
            webApplicationBuilder.Services.AddCustomSwagger();
            webApplicationBuilder.Services.AddLogger();
            webApplicationBuilder.Services.AddHelpers();
            webApplicationBuilder.Services.AddCaching();
            webApplicationBuilder.Services.AddCommunicationService();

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
            services.AddTransient<ICourseData, CourseData>();
            services.AddTransient<IProviderData, ProviderData>();
            services.AddTransient<IValueListData, ValueListData>();
            services.AddTransient<IFileData, FileData>();
            services.AddTransient<IMaterialData, MaterialData>();
            services.AddTransient<IScheduleData, ScheduleData>();
            services.AddTransient<IRosterData, RosterData>();
            services.AddTransient<IAppSettingData, AppSettingData>();
            services.AddTransient<IAuditLogData, AuditLogData>();
            services.AddTransient<IUserData, UserData>();
            services.AddTransient<IEmailNotificationData, EmailNotificationData>();
            services.AddTransient<IPLCData, PLCData>();
            services.AddTransient<IEmployeeData, EmployeeData>();
            return services;
        }

        public static IServiceCollection AddEngine(this IServiceCollection services)
        {
            services.AddTransient<ICourseEngine, CourseEngine>();
            services.AddTransient<IProviderEngine, ProviderEngine>();
            services.AddTransient<IValueListEngine, ValueListEngine>();
            services.AddTransient<IMaterialEngine, MaterialEngine>();
            services.AddTransient<IScheduleEngine, ScheduleEngine>();
            services.AddTransient<IRosterEngine, RosterEngine>();
            services.AddTransient<IUserEngine, UserEngine>();
            services.AddTransient<IPLCEngine, PLCEngine>();
            services.AddTransient<IEmployeeEngine, EmployeeEngine>();
            return services;
        }
    }
}
