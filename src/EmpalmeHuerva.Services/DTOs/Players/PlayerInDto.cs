using System.ComponentModel.DataAnnotations;

namespace EmpalmeHuerva.Services.DTOs.Players;

public class PlayerInDto
{
    [Required(ErrorMessage = "El nombre del jugador es obligatorio.")]
    [MaxLength(80, ErrorMessage = "El nombre del jugador no puede superar los 80 caracteres.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido del jugador es obligatorio.")]
    [MaxLength(80, ErrorMessage = "El apellido del jugador no puede superar los 80 caracteres.")]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(50, ErrorMessage = "El apodo del jugador no puede superar los 50 caracteres.")]
    public string? Nickname { get; set; }

    [Range(1, 99, ErrorMessage = "El dorsal debe estar entre 1 y 99.")]
    public int JerseyNumber { get; set; }

    public bool IsCaptain { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El ID de la posición debe ser mayor que cero.")]
    public int PositionId { get; set; }
}