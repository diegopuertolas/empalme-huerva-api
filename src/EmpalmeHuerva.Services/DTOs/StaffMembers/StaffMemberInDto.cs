using System.ComponentModel.DataAnnotations;

namespace EmpalmeHuerva.Services.DTOs.StaffMembers;

public class StaffMemberInDto
{
    [Required(ErrorMessage = "El nombre completo del miembro del staff es obligatorio")]
    [MaxLength(120, ErrorMessage = "El nombre completo del miembro del staff no puede superar los 120 caracteres.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre del rol del miembro del staff es obligatorio.")]
    [MaxLength(60, ErrorMessage = "El nombre del rol del miembro del staff no puede superar los 60 caracteres.")]
    public string Role { get; set; } = string.Empty;
    public bool IsHeadCoach { get; set; }
    public bool IsActive { get; set; } = true;
}