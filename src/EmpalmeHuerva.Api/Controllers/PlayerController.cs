using EmpalmeHuerva.Services.DTOs.Players;
using EmpalmeHuerva.Services.Players;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Api.Controllers;

[ApiController]
[Route("api/players")]
public class PlayerController : ControllerBase
{
    private readonly IPlayerService _service;

    public PlayerController(IPlayerService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlayerOutDto>>> GetAllPlayers()
    {
        return Ok(await _service.GetAllPlayers());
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