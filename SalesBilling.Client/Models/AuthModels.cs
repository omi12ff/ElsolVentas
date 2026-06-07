using System.ComponentModel.DataAnnotations;

namespace SalesBilling.Client.Models;

public class LoginRequest
{
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del email no es valido.")]
    public string Email { get; set; } = "admin@salesbilling.local";

    [Required(ErrorMessage = "La contrasena es obligatoria.")]
    public string Password { get; set; } = "Admin123*";
}

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserSession Usuario { get; set; } = new();
}

public class UserSession
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}
