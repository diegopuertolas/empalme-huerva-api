namespace EmpalmeHuerva.Services.DTOs.PlayerMatchStats;

public class PlayerMatchStatOutDto
{
    public int Id { get; set; }
    public int MinutesPlayed { get; set; }
    public int Goals { get; set; }
    public int Assists { get; set; }
    public int YellowCards { get; set; }
    public bool WasStarter { get; set; }
    public decimal Rating { get; set; }
    public int PlayerId { get; set; }
    public string PlayerFullName { get; set; } = string.Empty;
    public int PlayerJerseyNumber { get; set; }
    public int MatchId { get; set; }
    public string MatchOpponent { get; set; } = string.Empty;
    public DateTimeOffset MatchDate { get; set; }
}
