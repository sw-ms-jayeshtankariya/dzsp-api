using AutoMapper;

using component.common.model;
using component.common.model.EPortal.Entity;
using component.helper;

using db.portal.Entity;

using model.portal;

namespace engine.portal.MapperProfile
{
    public class EngineMapperProfile : Profile
    {
        public EngineMapperProfile()
        {
            CreateMap<User, AddUserRequsetModel>().ReverseMap();
            CreateMap<User, ViewUserModel>()
                .ForMember(dst => dst.Status, opt => opt.MapFrom(src => (int)EnumHelper.GetAccountStatus(src.Status)))
                .ForMember(dst => dst.SecondaryEmailNotify, opt => opt.MapFrom(src => src.SecondaryEmailNotify == "Y"))
                .ReverseMap();
            CreateMap<User, UpdateUserRequestModel>().ReverseMap();
            CreateMap<User, UserModel>().ReverseMap();
            //CreateMap<User, ViewUserModel>().ForMember(s => s.Thumbprint, t => t.Ignore());
            CreateMap<EmailNotification, EmailNotificationModel>().ReverseMap();
            CreateMap<EmailNotification, AddEmailNotificationModel>().ReverseMap();
            CreateMap<EmailNotification, UpdateEmailNotificationModel>().ReverseMap();
            CreateMap<EmailNotification, ViewEmailNotificationModel>().ReverseMap();
            CreateMap<AppSetting, ViewAppSettingModel>().ReverseMap();

            CreateMap<Annex, ViewAnnexModel>().ReverseMap();
            CreateMap<Department, ViewDepartmentModel>().ReverseMap();
            CreateMap<PLC, ViewPLCModel>().ReverseMap();
            CreateMap<AppSetting, ViewAppSettingModel>().ReverseMap();
            CreateMap<GetEmployeeRole, EmployeeRole>().ReverseMap();
            CreateMap<Role, ViewRoleModel>()
                //.ForMember(dst => dst.Status, opt => opt.MapFrom(src => EnumHelper.GetAccountStatus(src.Status)))
                .ReverseMap();
            CreateMap<Role, AddRoleRequestModel>().ReverseMap();
            CreateMap<Role, UpdateRoleRequestModel>().ReverseMap();
            CreateMap<GetApplicationModel, Applications>().ReverseMap();
            CreateMap<RoleModuleMapping, UpsertModuleRoleRequestModel>().ReverseMap();
            CreateMap<RoleModuleMapping, ViewRoleModuleModel>().ReverseMap();

            CreateMap<Applications, ApplicationModel>().ReverseMap();
            CreateMap<Role, RoleModel>().ReverseMap();
            CreateMap<RoleModuleMapping, RoleModuleMappingModel>().ReverseMap();
            CreateMap<EmployeeRoleRequestModel, EmployeeRole>().ReverseMap();
            CreateMap<AuditLog, ViewAuditLogModel>()
                .ForMember(x => x.Activity, opt => opt.MapFrom(src => src.Action))
                .ReverseMap();

            CreateMap<GroupApprover, ViewGroupApproverModel>().ReverseMap();
            CreateMap<GroupApprover, AddGroupApproverRequestModel>().ReverseMap();
            CreateMap<GroupApprover, UpdateGroupApproverRequestModel>().ReverseMap();
            CreateMap<FormEngineModel, ViewFormEngineModel>().ReverseMap();
            CreateMap<FormContentModel, ViewFormContentModel>().ReverseMap();
            CreateMap<FormApproversModel, ViewFormApproversModel>().ReverseMap();
            CreateMap<FormApprovers, FormApproversModel>().ReverseMap();
        }
    }
}
