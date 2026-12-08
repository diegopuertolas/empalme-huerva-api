namespace EmpalmeHuerva.Domain.Models;

public class PositionSummary
{
    public int PositionId { get; set; }
    public string PositionName { get; set; } = string.Empty;
    public string PositionAbbreviation { get; set; } = string.Empty;
    public int PlayerCount { get; set; }
    public int TotalGoals { get; set; }
    public int TotalAssists { get; set; }
}
