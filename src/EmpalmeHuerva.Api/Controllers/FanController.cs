using EmpalmeHuerva.Services.DTOs.Fans;
using EmpalmeHuerva.Services.Fans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EmpalmeHuerva.Api.Controllers;

[ApiController]
[Route("api/fans")]
public class FanController : ControllerBase
{
    private readonly IFanService _service;

    public FanController(IFanService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FanOutDto>>> GetAllFans()
    {
        return Ok(await _service.GetAllFans());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FanOutDto?>> GetFanById([FromRoute] int id)
    {
        try
        {
            var fan = await _service.GetFanById(id);

            if (fan is null) return NotFound();

            return Ok(fan);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<FanOutDto>> CreateFan([FromBody] FanInDto fanInDto)
    {
        try
        {
            var created = await _service.CreateFan(fanInDto);
            
            return CreatedAtAction(nameof(GetFanById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            return Conflict(new { message = "Ya existe un socio con ese email o número de socio."});
        } 
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateFan([FromRoute] int id, [FromBody] FanInDto fanInDto)
    {
        try
        {
            await _service.UpdateFan(id, fanInDto);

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
            return Conflict(new { message = "Ya existe un socio con ese email o número de socio." });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFan([FromRoute] int id)
    {
        try
        {
            await _service.DeleteFan(id);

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