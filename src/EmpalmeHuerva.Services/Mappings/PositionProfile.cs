using AutoMapper;
using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Services.DTOs.Positions;

namespace EmpalmeHuerva.Services.Mappings;

public class PositionProfile : Profile
{
    public PositionProfile()
    {
        CreateMap<PositionDto, Position>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim()))
            .ForMember(dest => dest.Abbreviation, opt => opt.MapFrom(src => src.Abbreviation.Trim().ToUpper()));
        
        CreateMap<Position, PositionResponseDto>();
    }
}