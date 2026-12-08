namespace EmpalmeHuerva.Domain.Models;

public class PlayerRanking
{
    public int PlayerId { get; set; }
    public string PlayerFullName { get; set; } = string.Empty;
    public int JerseyNumber { get; set; }
    public string PositionAbbreviation { get; set; } = string.Empty;
    public int MatchesPlayed { get; set; }
    public int TotalMinutes { get; set; }
    public int TotalGoals { get; set; }
    public int TotalAssists { get; set; }
    public int TotalYellowCards { get; set; }
    public decimal AverageRating { get; set; }
}
