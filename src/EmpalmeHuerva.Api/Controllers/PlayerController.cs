using EmpalmeHuerva.Services.DTOs.PlayerMatchStats;
using EmpalmeHuerva.Services.DTOs.Players;
using EmpalmeHuerva.Services.PlayerMatchStats;
using EmpalmeHuerva.Services.Players;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Api.Controllers;

[ApiController]
[Route("api/players")]
public class PlayerController : ControllerBase
{
    private readonly IPlayerService _service;
    private readonly IPlayerMatchStatService _statService;

    public PlayerController(IPlayerService service, IPlayerMatchStatService statService)
    {
        _service = service;
        _statService = statService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlayerOutDto>>> GetAllPlayers(
        [FromQuery] string? search = null,
        [FromQuery] int? positionId = null,
        [FromQuery] bool? isCaptain = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool desc = false)
    {
        try
        {
            return Ok(await _service.GetAllPlayers(search, positionId, isCaptain, orderBy, desc));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PlayerOutDto?>> GetPlayerById([FromRoute] int id)
    {
        try
        {
            var player = await _service.GetPlayerById(id);
            
            if (player is null) return NotFound();

            return Ok(player);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}/stats")]
    public async Task<ActionResult<IEnumerable<PlayerMatchStatOutDto>>> GetStatsByPlayerId([FromRoute] int id)
    {
        try
        {
            return Ok(await _statService.GetStatsByPlayerId(id));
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

    [HttpPost]
    public async Task<ActionResult<PlayerOutDto>> CreatePlayer([FromBody] PlayerInDto playerInDto)
    {
        try
        {
            var created = await _service.CreatePlayer(playerInDto);
            return CreatedAtAction(nameof(GetPlayerById), new { id = created.Id }, created);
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
            return Conflict(new { message = "Ya existe un jugador con ese dorsal." });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePlayer([FromRoute] int id, [FromBody] PlayerInDto playerInDto)
    {
        try
        {
            await _service.UpdatePlayer(id, playerInDto);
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
            return Conflict(new { message = "Ya existe un jugador con ese dorsal." });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlayer([FromRoute] int id)
    {
        try
        {
            await _service.DeletePlayer(id);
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