using System.ComponentModel.DataAnnotations;

namespace EmpalmeHuerva.Services.DTOs.PlayerMatchStats;

public class PlayerMatchStatInDto
{
    [Range(0, 120, ErrorMessage = "Los minutos jugados deben estar entre 0 y 120.")]
    public int MinutesPlayed { get; set; }

    [Range(0, 20, ErrorMessage = "Los goles deben estar entre 0 y 20.")]
    public int Goals { get; set; }

    [Range(0, 20, ErrorMessage = "Las asistencias deben estar entre 0 y 20.")]
    public int Assists { get; set; }

    [Range(0, 25, ErrorMessage = "Las tarjetas amarillas deben estar entre 0 y 25.")]
    public int YellowCards { get; set; }

    public bool WasStarter { get; set; }

    [Required(ErrorMessage = "La valoración del jugador es obligatoria.")]
    [Range(0, 10, ErrorMessage = "La valoración debe estar entre 0 y 10.")]
    public decimal? Rating { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El ID del jugador debe ser mayor que cero.")]
    public int PlayerId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El ID del partido debe ser mayor que cero.")]
    public int MatchId { get; set; }
}
