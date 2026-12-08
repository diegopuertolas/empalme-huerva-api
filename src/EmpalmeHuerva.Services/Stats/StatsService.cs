using AutoMapper;
using EmpalmeHuerva.Repositories.Stats;
using EmpalmeHuerva.Services.DTOs.Stats;

namespace EmpalmeHuerva.Services.Stats;

public class StatsService : IStatsService
{
    private readonly IStatsRepository _statsRepository;
    private readonly IMapper _mapper;

    public StatsService(IStatsRepository statsRepository, IMapper mapper)
    {
        _statsRepository = statsRepository;
        _mapper = mapper;
    }

    public async Task<TeamSummaryOutDto> GetTeamSummary()
    {
        var summary = await _statsRepository.GetTeamSummary();
        return _mapper.Map<TeamSummaryOutDto>(summary);
    }

    public async Task<IEnumerable<PlayerRankingOutDto>> GetPlayersRanking()
    {
        var ranking = await _statsRepository.GetPlayersRanking();
        return _mapper.Map<IEnumerable<PlayerRankingOutDto>>(ranking);
    }
}
