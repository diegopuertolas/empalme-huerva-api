namespace EmpalmeHuerva.Cli.Models;

public class PlayerModel
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int JerseyNumber { get; set; }
    public bool IsCaptain { get; set; }
    public string PositionAbbreviation { get; set; } = string.Empty;
}
