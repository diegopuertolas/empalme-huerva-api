namespace EmpalmeHuerva.Services.DTOs.Matches;

public class MatchOutDto
{
    public int Id { get; set; }
    public string Opponent { get; set; } = string.Empty;
    public string Competition { get; set; } = string.Empty;
    public DateTimeOffset MatchDate { get; set; }
    public int GoalsFor { get; set; }
    public int GoalsAgainst { get; set; }
    public bool IsHomeGame { get; set; }
    public bool IsPlayed { get; set; }
    public int? CoachId { get; set; }
    public string? CoachFullName { get; set; }
}
