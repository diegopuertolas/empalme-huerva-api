namespace EmpalmeHuerva.Services.DTOs.StaffMembers;

public class StaffMemberOutDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsHeadCoach { get; set; }
    public bool IsActive { get; set; } = true;
}