using AutoMapper;
using EmpalmeHuerva.Domain.Models;
using EmpalmeHuerva.Services.DTOs.Stats;

namespace EmpalmeHuerva.Services.Mappings;

public class StatsProfile : Profile
{
    public StatsProfile()
    {
        CreateMap<TeamSummary, TeamSummaryOutDto>();
        CreateMap<PlayerRanking, PlayerRankingOutDto>();
    }
}
