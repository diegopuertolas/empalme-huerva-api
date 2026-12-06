using AutoMapper;
using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Services.DTOs.PlayerMatchStats;

namespace EmpalmeHuerva.Services.Mappings;

public class PlayerMatchStatProfile : Profile
{
    public PlayerMatchStatProfile()
    {
        CreateMap<PlayerMatchStatInDto, PlayerMatchStat>();

        CreateMap<PlayerMatchStat, PlayerMatchStatOutDto>()
            .ForMember(dest => dest.PlayerFullName, opt => opt.MapFrom(src =>
                src.Player != null ? $"{src.Player.FirstName} {src.Player.LastName}" : string.Empty))
            .ForMember(dest => dest.MatchDate, opt => opt.MapFrom(src =>
                src.Match != null ? src.Match.MatchDate : default));
    }
}
