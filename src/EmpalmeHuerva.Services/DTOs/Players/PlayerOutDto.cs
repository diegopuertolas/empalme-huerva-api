namespace EmpalmeHuerva.Services.DTOs.Players;

public class PlayerOutDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public int JerseyNumber { get; set; }
    public bool IsCaptain { get; set; }
    public int PositionId { get; set; }
    public string PositionName { get; set; } = string.Empty;
    public string PositionAbbreviation { get; set; } = string.Empty;
}