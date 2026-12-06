using AutoMapper;
using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Services.DTOs.Fans;

namespace EmpalmeHuerva.Services.Mappings;

public class FanProfile : Profile
{
    public FanProfile()
    {
        CreateMap<FanInDto, Fan>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName.Trim()))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Trim().ToLower()));
        
        CreateMap<Fan, FanOutDto>();
    }
}