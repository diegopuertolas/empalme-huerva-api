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

    /// <summary>Obtiene el resumen general de estadísticas del equipo.</summary>
    [HttpGet("team-summary")]
    public async Task<ActionResult<TeamSummaryOutDto>> GetTeamSummary()
    {
        return Ok(await _service.GetTeamSummary());
    }

    /// <summary>Obtiene el ranking de jugadores ordenado por rendimiento.</summary>
    [HttpGet("players-ranking")]
    public async Task<ActionResult<IEnumerable<PlayerRankingOutDto>>> GetPlayersRanking()
    {
        return Ok(await _service.GetPlayersRanking());
    }
}
