using AutoMapper;

using component.common.model;
using component.common.model.EPortal.Entity;
using component.helper;

using db.mytraining.Entity;

using model.mytraining;

using System.IO;

namespace engine.portal.MapperProfile
{
    public class EngineMapperProfile : Profile
    {
        public EngineMapperProfile()
        {
            CreateMap<Course, AddUpdateCourseRequestModel>().ReverseMap();
            CreateMap<Course, ViewCourseModel>().ReverseMap();

            CreateMap<CoursePLC, AddCoursePLCRequestModel>().ReverseMap();
            CreateMap<CoursePLC, ViewCoursePLCModel>().ReverseMap();
            CreateMap<CoursePLC, ViewPLCCourseModel>().ReverseMap();

            CreateMap<JobDescription, ViewPLCFileModel>().ReverseMap();

            CreateMap<CourseProvider, AddCourseProviderRequestModel>().ReverseMap();
            CreateMap<CourseProvider, ViewCourseProviderModel>()
                .ForMember(dst => dst.IsPrimary, opt => opt.MapFrom(src => src.IsPrimary == "Y"))
            .ReverseMap();

            CreateMap<CourseAlternate, AddCourseAlternateRequestModel>().ReverseMap();
            CreateMap<CourseAlternate, ViewCourseAlternateModel>().ReverseMap();

            CreateMap<Provider, AddUpdateProviderRequestModel>().ReverseMap();
            CreateMap<Provider, ViewProviderModel>().ReverseMap();

            CreateMap<ValueList, ViewValueListModel>().ReverseMap();

            CreateMap<AppSetting, ViewAppSettingModel>().ReverseMap();

            CreateMap<Material, ViewMaterialModel>()
                .ForMember(dst => dst.FilePath, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.FilePath) ? Path.GetFileName(src.FilePath) : string.Empty))
            .ReverseMap();

            CreateMap<Schedule, ViewScheduleModel>().ReverseMap();
            CreateMap<Schedule, AddUpdateScheduleRequestModel>().ReverseMap();

            CreateMap<Roster, ViewRosterModel>().ReverseMap();
            CreateMap<Roster, AddUpdateRosterRequestModel>().ReverseMap();

            CreateMap<ProviderEmployee, ViewProviderEmployeeModel>()
                  .ForMember(dst => dst.ProviderEmployeeId, opt => opt.MapFrom(src => $"{src.ProviderId}_{src.EmployeeId}"))
            .ReverseMap();

            CreateMap<User, UserModel>().ReverseMap();

            CreateMap<User, ViewUserModel>()
               .ForMember(dst => dst.Status, opt => opt.MapFrom(src => (int)EnumHelper.GetAccountStatus(src.Status)))
               .ForMember(dst => dst.SecondaryEmailNotify, opt => opt.MapFrom(src => src.SecondaryEmailNotify == "Y"))
               .ReverseMap();
            CreateMap<GetEmployeeRole, EmployeeRole>().ReverseMap();

            CreateMap<Employee, ViewEmployeeModel>().ReverseMap();
            CreateMap<EmployeeCourse, ViewEmployeeCourseModel>().ReverseMap();
            CreateMap<EmployeeSchedule, ViewEmployeeScheduleModel>().ReverseMap();
        }
    }
}
