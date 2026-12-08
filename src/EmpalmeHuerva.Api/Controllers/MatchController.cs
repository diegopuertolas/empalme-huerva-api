using EmpalmeHuerva.Services.DTOs.Matches;
using EmpalmeHuerva.Services.DTOs.PlayerMatchStats;
using EmpalmeHuerva.Services.Matches;
using EmpalmeHuerva.Services.PlayerMatchStats;
using Microsoft.AspNetCore.Mvc;

namespace EmpalmeHuerva.Api.Controllers;

[ApiController]
[Route("api/matches")]
public class MatchController : ControllerBase
{
    private readonly IMatchService _service;
    private readonly IPlayerMatchStatService _statService;

    public MatchController(IMatchService service, IPlayerMatchStatService statService)
    {
        _service = service;
        _statService = statService;
    }

    /// <summary>Obtiene los partidos con opción de búsqueda, filtrado y ordenación.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MatchOutDto>>> GetAllMatches(
        [FromQuery] string? search = null,
        [FromQuery] bool? isPlayed = null,
        [FromQuery] bool? isHomeGame = null,
        [FromQuery] int? coachId = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool desc = false)
    {
        try
        {
            return Ok(await _service.GetAllMatches(search, isPlayed, isHomeGame, coachId, orderBy, desc));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Obtiene un partido por su ID.</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<MatchOutDto>> GetMatchById([FromRoute] int id)
    {
        try
        {
            var match = await _service.GetMatchById(id);
            
            if (match is null) return NotFound();

            return Ok(match);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Obtiene las estadísticas de los jugadores en un partido.</summary>
    [HttpGet("{id}/stats")]
    public async Task<ActionResult<IEnumerable<PlayerMatchStatOutDto>>> GetStatsByMatchId([FromRoute] int id)
    {
        try
        {
            return Ok(await _statService.GetStatsByMatchId(id));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>Crea un nuevo partido.</summary>
    [HttpPost]
    public async Task<ActionResult<MatchOutDto>> CreateMatch([FromBody] MatchInDto matchInDto)
    {
        try
        {
            var created = await _service.CreateMatch(matchInDto);
            return CreatedAtAction(nameof(GetMatchById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>Actualiza un partido existente.</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMatch([FromRoute] int id, [FromBody] MatchInDto matchInDto)
    {
        try
        {
            await _service.UpdateMatch(id, matchInDto);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>Elimina un partido por su ID.</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMatch([FromRoute] int id)
    {
        try
        {
            await _service.DeleteMatch(id);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
