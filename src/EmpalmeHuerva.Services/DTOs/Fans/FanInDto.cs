using System.ComponentModel.DataAnnotations;

namespace EmpalmeHuerva.Services.DTOs.Fans;

public class FanInDto
{
    [Required(ErrorMessage = "El nombre completo del socio es obligatorio.")]
    [MaxLength(120, ErrorMessage = "El nombre completo del socio no puede superar los 120 caracteres.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email del socio es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
    [MaxLength(150, ErrorMessage = "El email del socio no puede superar los 150 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "El número de socio debe ser mayor que cero.")]
    public int MemberNumber { get; set; }

    [Range(0, 999.99, ErrorMessage = "La cuota de socio debe estar entre 0 y 999.99.")]
    public decimal MembershipFee { get; set; } = 20.00m;
}