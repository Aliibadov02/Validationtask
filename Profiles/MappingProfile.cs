using AuthDemoMVC.Models;
using AuthDemoMVC.ViewModels;
using AutoMapper;
using AuthDemoMVC.Services;

namespace AuthDemoMVC.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<RegisterVm, User>()
            .ForMember(d => d.PasswordHash, opt => opt.MapFrom(s => PasswordHasher.Sha256(s.Password)));
    }
}
