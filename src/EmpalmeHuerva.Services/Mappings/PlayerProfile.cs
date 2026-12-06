using AutoMapper;
using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Services.DTOs.Players;

namespace EmpalmeHuerva.Services.Mappings;

public class PlayerProfile : Profile
{
    public PlayerProfile()
    {
        CreateMap<PlayerInDto, Player>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName.Trim()))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName.Trim()))
            .ForMember(dest => dest.Nickname, opt => opt.MapFrom(src =>
                string.IsNullOrWhiteSpace(src.Nickname) ? null : src.Nickname.Trim()));
        
        CreateMap<Player, PlayerOutDto>();
    }
}