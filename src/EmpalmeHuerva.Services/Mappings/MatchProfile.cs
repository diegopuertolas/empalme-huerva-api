using AutoMapper;
using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Services.DTOs.Matches;

namespace EmpalmeHuerva.Services.Mappings;

public class MatchProfile : Profile
{
    public MatchProfile()
    {
        CreateMap<MatchInDto, Match>()
            .ForMember(dest => dest.Opponent, opt => opt.MapFrom(src => src.Opponent.Trim()))
            .ForMember(dest => dest.Competition, opt => opt.MapFrom(src => src.Competition.Trim()));

        CreateMap<Match, MatchOutDto>();
    }
}
