using EmpalmeHuerva.Services.DTOs.Matches;
using EmpalmeHuerva.Services.DTOs.StaffMembers;
using EmpalmeHuerva.Services.Matches;
using EmpalmeHuerva.Services.StaffMembers;
using Microsoft.AspNetCore.Mvc;

namespace EmpalmeHuerva.Api.Controllers;

[ApiController]
[Route("api/staff-members")]
public class StaffMemberController : ControllerBase 
{
    private readonly IStaffMemberService _service;
    private readonly IMatchService _matchService;

    public StaffMemberController(IStaffMemberService service, IMatchService matchService)
    {
        _service = service;
        _matchService = matchService;
    }

    /// <summary>Obtiene todos los miembros del cuerpo técnico.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StaffMemberOutDto>>> GetAllStaffMembers()
    {
        return Ok(await _service.GetAllStaffMembers());
    }

    /// <summary>Obtiene un miembro del cuerpo técnico por su ID.</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<StaffMemberOutDto?>> GetStaffMemberById([FromRoute] int id)
    {
        try
        {
            var staffMember = await _service.GetStaffMemberById(id);

            if (staffMember is null) return NotFound();

            return Ok(staffMember);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Obtiene los partidos dirigidos por un entrenador.</summary>
    [HttpGet("{id}/matches")]
    public async Task<ActionResult<IEnumerable<MatchOutDto>>> GetMatchesByCoachId([FromRoute] int id)
    {
        try
        {
            return Ok(await _matchService.GetMatchesByCoachId(id));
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

    /// <summary>Crea un nuevo miembro del cuerpo técnico.</summary>
    [HttpPost]
    public async Task<ActionResult<StaffMemberOutDto>> CreateStaffMember([FromBody] StaffMemberInDto createStaffMember)
    {
        var created = await _service.CreateStaffMember(createStaffMember);

        return CreatedAtAction(nameof(GetStaffMemberById), new { id = created.Id }, created);
    }

    /// <summary>Actualiza un miembro del cuerpo técnico existente.</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStaffMember([FromRoute] int id, [FromBody] StaffMemberInDto updatedStaffMember)
    {
        try
        {
            await _service.UpdateStaffMember(id, updatedStaffMember);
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

    /// <summary>Elimina un miembro del cuerpo técnico por su ID.</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStaffMember([FromRoute] int id)
    {
        try
        {
            await _service.DeleteStaffMember(id);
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