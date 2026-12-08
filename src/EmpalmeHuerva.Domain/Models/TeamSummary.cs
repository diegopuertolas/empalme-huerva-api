namespace EmpalmeHuerva.Domain.Models;

public class TeamSummary
{
    public int MatchesPlayed { get; set; }
    public int Wins { get; set; }
    public int Draws { get; set; }
    public int Losses { get; set; }
    public int GoalsFor { get; set; }
    public int GoalsAgainst { get; set; }
    public int GoalDifference => GoalsFor - GoalsAgainst;
    public int TotalFans { get; set; }
    public decimal TotalMembershipFees { get; set; }
    public decimal AverageMembershipFee { get; set; }
}
