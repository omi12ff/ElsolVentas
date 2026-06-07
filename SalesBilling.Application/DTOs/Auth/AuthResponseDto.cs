using SalesBilling.Application.DTOs.Usuarios;

namespace SalesBilling.Application.DTOs.Auth;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UsuarioDto Usuario { get; set; } = new();
}
