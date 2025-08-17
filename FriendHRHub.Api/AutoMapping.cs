
using AutoMapper;
using FriendHRHub.Api.ViewModel;
using FriendHRHub.Infrastructure.Models;
using System.Diagnostics.Metrics;
using System.Reflection.Metadata;


namespace Academy.web
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {


            CreateMap<ModuleModel, Module>().IgnoreAllSourcePropertiesWithAnInaccessibleSetter();
            CreateMap<Module, ModuleModel>();

     

            CreateMap<RoleModel, Role>().IgnoreAllSourcePropertiesWithAnInaccessibleSetter();
            CreateMap<Role, RoleModel>();

            CreateMap<RoleSubModuleItemModel, RoleSubModuleItem>().IgnoreAllSourcePropertiesWithAnInaccessibleSetter();
            CreateMap<RoleSubModuleItem, RoleSubModuleItemModel>();

            CreateMap<SubModuleModel, SubModule>().IgnoreAllSourcePropertiesWithAnInaccessibleSetter();
            CreateMap<SubModule, SubModuleModel>()
                .ForMember(dest => dest.ModuleName, act => act.MapFrom(src => src.Module.Name));

            CreateMap<SubModuleItemModel, SubModuleItem>().IgnoreAllSourcePropertiesWithAnInaccessibleSetter();
            CreateMap<SubModuleItem, SubModuleItemModel>()
                .ForMember(dest => dest.SubModuleName, act => act.MapFrom(src => src.SubModule.Name))
                .ForMember(dest => dest.ModuleName, act => act.MapFrom(src => src.SubModule.Module.Name))
                .ForMember(dest => dest.ModuleId, act => act.MapFrom(src => src.SubModule.ModuleId));


     

            CreateMap<UserModel, UserProfile>().IgnoreAllSourcePropertiesWithAnInaccessibleSetter();
            CreateMap<UserBaseModel, UserProfile>().IgnoreAllSourcePropertiesWithAnInaccessibleSetter();
            CreateMap<LoginModel, UserProfile>().IgnoreAllSourcePropertiesWithAnInaccessibleSetter();
            CreateMap<UserProfile, UserModel>();
            CreateMap<UserProfile, UserBaseModel>()
                .ForMember(dest => dest.DefaultRoleName, act => act.MapFrom(src => src.DefaultRole.Name));
            CreateMap<UserProfile, LoginModel>();
            CreateMap<UserProfile, UserLoginResponseModel>();

            CreateMap<MyProfileModel, UserProfile>().IgnoreAllSourcePropertiesWithAnInaccessibleSetter();
            CreateMap<UserProfile, MyProfileModel>()
                .ForMember(dest => dest.DefaultRoleName, act => act.MapFrom(src => src.DefaultRole.Name));


        }
    }
}
