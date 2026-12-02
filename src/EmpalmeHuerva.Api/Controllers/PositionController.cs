using EmpalmeHuerva.Domain.Entities;
using EmpalmeHuerva.Services.DTOs.Positions;
using EmpalmeHuerva.Services.PositionService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Api.Controllers;

[ApiController]
[Route("api/positions")]
public class PositionController : ControllerBase
{
    private readonly IPositionService _service;

    public PositionController(IPositionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Position>>> GetAllPositions()
    {
        return Ok(await _service.GetAllPositions());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Position?>> GetPositionById([FromRoute] int id)
    {
        try
        {
            var position = await _service.GetPositionById(id);

            if (position is null) return NotFound();

            return Ok(position);
        } 
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }    
    }

    [HttpPost]
    public async Task<ActionResult<Position>> CreatePosition([FromBody] PositionDto createPosition)
    {
        try
        {
            var created = await _service.CreatePosition(createPosition);

            return CreatedAtAction(nameof(GetPositionById), new { id = created.Id }, created);
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            return Conflict(new { message = "Ya existe una posición con ese nombre o abreviatura."});
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePosition([FromRoute] int id, [FromBody] PositionDto updatedPosition)
    {
        try
        {
            await _service.UpdatePosition(id, updatedPosition);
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
            return Conflict(new { message = "Ya existe una posición con ese nombre o abreviatura."});
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePosition([FromRoute] int id)
    {
        try
        {
            await _service.DeletePosition(id);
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
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}