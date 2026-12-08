namespace EmpalmeHuerva.Domain.Entities;

public class StaffMember : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsHeadCoach { get; set; }
    public bool IsActive { get; set; } = true;
}
