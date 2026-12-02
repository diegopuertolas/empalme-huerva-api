namespace EmpalmeHuerva.Domain.Entities;

public class Player : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public int JerseyNumber { get; set; }
    public bool IsCaptain { get; set; }
    public int PositionId { get; set; }

    public Position? Position { get; set; }
}
