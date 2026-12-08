namespace EmpalmeHuerva.Cli.Models;

public class MatchModel
{
    public int Id { get; set; }
    public string Opponent { get; set; } = string.Empty;
    public DateTimeOffset MatchDate { get; set; }
    public int GoalsFor { get; set; }
    public int GoalsAgainst { get; set; }
    public bool IsPlayed { get; set; }
}
