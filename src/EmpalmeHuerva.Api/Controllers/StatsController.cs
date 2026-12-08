using EmpalmeHuerva.Services.DTOs.Stats;
using EmpalmeHuerva.Services.Stats;
using Microsoft.AspNetCore.Mvc;

namespace EmpalmeHuerva.Api.Controllers;

[ApiController]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    private readonly IStatsService _service;

    public StatsController(IStatsService service)
    {
        _service = service;
    }

    [HttpGet("team-summary")]
    public async Task<ActionResult<TeamSummaryOutDto>> GetTeamSummary()
    {
        return Ok(await _service.GetTeamSummary());
    }

    [HttpGet("players-ranking")]
    public async Task<ActionResult<IEnumerable<PlayerRankingOutDto>>> GetPlayersRanking()
    {
        return Ok(await _service.GetPlayersRanking());
    }
}
