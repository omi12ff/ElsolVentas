using System.ComponentModel.DataAnnotations;

namespace SalesBilling.Application.DTOs.Usuarios;

public class UsuarioCreateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(120, ErrorMessage = "El nombre no puede superar 120 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del email no es valido.")]
    [MaxLength(160, ErrorMessage = "El email no puede superar 160 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contrasena es obligatoria.")]
    [MinLength(8, ErrorMessage = "La contrasena debe tener al menos 8 caracteres.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "El rol es obligatorio.")]
    [MaxLength(40, ErrorMessage = "El rol no puede superar 40 caracteres.")]
    public string Rol { get; set; } = "Vendedor";
}
