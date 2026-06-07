using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.DTOs.Auth;
using SalesBilling.Application.DTOs.Usuarios;

namespace SalesBilling.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        var usuario = await _unitOfWork.Usuarios.FirstOrDefaultAsync(
            item => item.Email == email,
            cancellationToken);

        if (usuario is null || !_passwordHasher.VerifyPassword(request.Password, usuario.PasswordHash))
        {
            throw new UnauthorizedAccessException("Credenciales invalidas.");
        }

        var token = _jwtTokenService.CreateToken(usuario);

        return new AuthResponseDto
        {
            Token = token.Token,
            ExpiresAt = token.ExpiresAt,
            Usuario = new UsuarioDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Rol = usuario.Rol
            }
        };
    }

    private static string NormalizeEmail(string email) =>
        email.Trim().ToLowerInvariant();
}
