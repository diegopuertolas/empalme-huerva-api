using System.ComponentModel.DataAnnotations;

namespace EmpalmeHuerva.Services.DTOs.Positions;

public class PositionInDto
{
    [Required(ErrorMessage = "El nombre de la posición es obligatorio.")]
    [MaxLength(30, ErrorMessage = "El nombre de la posición no puede superar los 30 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La abreviatura de la posición es obligatoria.")]
    [StringLength(5, MinimumLength = 2, ErrorMessage = "La abreviatura de la posición debe tener entre 2 y 5 caracteres.")]
    public string Abbreviation { get; set; } = string.Empty;
}