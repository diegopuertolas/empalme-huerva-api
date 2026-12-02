namespace EmpalmeHuerva.Domain.Entities;

public class Match : BaseEntity
{
    public string Opponent { get; set; } = string.Empty;
    public string Competition { get; set; } = string.Empty;
    public DateTimeOffset MatchDate { get; set; }
    public int? GoalsFor { get; set; }
    public int? GoalsAgainst { get; set; }
    public bool IsHomeGame { get; set; } = true;
    public bool IsPlayed { get; set; }
    public int? CoachId { get; set; }

    public StaffMember? Coach { get; set; }
}
