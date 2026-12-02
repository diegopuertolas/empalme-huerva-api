namespace EmpalmeHuerva.Domain.Entities;

public class PlayerMatchStat : BaseEntity
{
    public int MinutesPlayed { get; set; }
    public int Goals { get; set; }
    public int Assists { get; set; }
    public int YellowCards { get; set; }
    public bool WasStarter { get; set; }
    public decimal? Rating { get; set; }
    public int PlayerId { get; set; }
    public int MatchId { get; set; }

    public Player? Player { get; set; }
    public Match? Match { get; set; }
}
