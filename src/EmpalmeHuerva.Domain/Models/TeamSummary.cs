namespace EmpalmeHuerva.Domain.Models;

public class TeamSummary
{
    public int MatchesPlayed { get; set; }
    public int Wins { get; set; }
    public int Draws { get; set; }
    public int Losses { get; set; }
    public int TotalGoalsFor { get; set; }
    public int TotalGoalsAgainst { get; set; }
    public decimal AverageGoalsFor { get; set; }
}
