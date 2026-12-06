using System.ComponentModel.DataAnnotations;

namespace EmpalmeHuerva.Services.DTOs.Matches;

public class MatchInDto
{
    [Required(ErrorMessage = "El nombre del rival es obligatorio.")]
    [MaxLength(100, ErrorMessage = "El nombre del rival no puede superar los 100 caracteres.")]
    public string Opponent { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de la competición es obligatoria.")]
    [MaxLength(80, ErrorMessage = "El nombre de la competición no puede superar los 80 caracteres.")]
    public string Competition { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha del partido es obligatoria.")]
    public DateTimeOffset? MatchDate { get; set; }

    [Range(0, 99, ErrorMessage = "Los goles a favor deben estar entre 0 y 99.")]
    public int GoalsFor { get; set; }

    [Range(0, 99, ErrorMessage = "Los goles en contra deben estar entre 0 y 99.")]
    public int GoalsAgainst { get; set; }

    public bool IsHomeGame { get; set; } = true;

    public bool IsPlayed { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El ID del entrenador debe ser mayor que cero.")]
    public int CoachId { get; set; }
}
