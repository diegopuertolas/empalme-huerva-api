namespace EmpalmeHuerva.Cli.Models;

public class PlayerRankingModel
{
    public string PlayerFullName { get; set; } = string.Empty;
    public int MatchesPlayed { get; set; }
    public int TotalGoals { get; set; }
    public int TotalAssists { get; set; }
    public decimal AverageRating { get; set; }
}
