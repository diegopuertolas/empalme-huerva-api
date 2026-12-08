using EmpalmeHuerva.Services.DTOs.PlayerMatchStats;
using EmpalmeHuerva.Services.PlayerMatchStats;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Api.Controllers;

[ApiController]
[Route("api/player-match-stats")]
public class PlayerMatchStatController : ControllerBase
{
    private readonly IPlayerMatchStatService _service;

    public PlayerMatchStatController(IPlayerMatchStatService service)
    {
        _service = service;
    }

    /// <summary>Obtiene todas las estadísticas individuales por partido.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlayerMatchStatOutDto>>> GetAllPlayerMatchStats()
    {
        return Ok(await _service.GetAllPlayerMatchStats());
    }

    /// <summary>Obtiene una estadística jugador-partido por su ID.</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PlayerMatchStatOutDto>> GetPlayerMatchStatById([FromRoute] int id)
    {
        try
        {
            var stat = await _service.GetPlayerMatchStatById(id);
            
            if (stat is null) return NotFound();

            return Ok(stat);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Registra las estadísticas de un jugador en un partido.</summary>
    [HttpPost]
    public async Task<ActionResult<PlayerMatchStatOutDto>> CreatePlayerMatchStat([FromBody] PlayerMatchStatInDto statInDto)
    {
        try
        {
            var created = await _service.CreatePlayerMatchStat(statInDto);
            return CreatedAtAction(nameof(GetPlayerMatchStatById), new { id = created.Id }, created);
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
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            return Conflict(new { message = "Ya existen estadísticas registradas para este jugador en ese partido." });
        }
    }

    /// <summary>Actualiza las estadísticas de un jugador en un partido.</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePlayerMatchStat([FromRoute] int id, [FromBody] PlayerMatchStatInDto statInDto)
    {
        try
        {
            await _service.UpdatePlayerMatchStat(id, statInDto);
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
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            return Conflict(new { message = "Ya existen estadísticas registradas para este jugador en ese partido." });
        }
    }

    /// <summary>Elimina una estadística jugador-partido por su ID.</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlayerMatchStat([FromRoute] int id)
    {
        try
        {
            await _service.DeletePlayerMatchStat(id);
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