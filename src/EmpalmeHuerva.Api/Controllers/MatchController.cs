using EmpalmeHuerva.Services.DTOs.Matches;
using EmpalmeHuerva.Services.Matches;
using Microsoft.AspNetCore.Mvc;

namespace EmpalmeHuerva.Api.Controllers;

[ApiController]
[Route("api/matches")]
public class MatchController : ControllerBase
{
    private readonly IMatchService _service;

    public MatchController(IMatchService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MatchOutDto>>> GetAllMatches()
    {
        return Ok(await _service.GetAllMatches());
    }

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
