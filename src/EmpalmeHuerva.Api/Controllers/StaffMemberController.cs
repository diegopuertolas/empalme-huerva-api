using EmpalmeHuerva.Services.DTOs.StaffMembers;
using EmpalmeHuerva.Services.StaffMembers;
using Microsoft.AspNetCore.Mvc;

namespace EmpalmeHuerva.Api.Controllers;

[ApiController]
[Route("api/staff-members")]
public class StaffMemberController : ControllerBase 
{
    private readonly IStaffMemberService _service;

    public StaffMemberController(IStaffMemberService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StaffMemberOutDto>>> GetAllStaffMembers()
    {
        return Ok(await _service.GetAllStaffMembers());
    }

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

    [HttpPost]
    public async Task<ActionResult<StaffMemberOutDto>> CreateStaffMember([FromBody] StaffMemberInDto createStaffMember)
    {
        var created = await _service.CreateStaffMember(createStaffMember);

        return CreatedAtAction(nameof(GetStaffMemberById), new { id = created.Id }, created);
    }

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