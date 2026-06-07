using SalesBilling.Application.Common.Interfaces;
using SalesBilling.Application.DTOs.Usuarios;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public UsuarioService(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<IReadOnlyList<UsuarioDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var usuarios = await _unitOfWork.Usuarios.GetAllAsync(cancellationToken);

        return usuarios
            .OrderBy(usuario => usuario.Nombre)
            .Select(MapToDto)
            .ToList();
    }

    public async Task<UsuarioDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        return MapToDto(usuario);
    }

    public async Task<UsuarioDto> CreateAsync(UsuarioCreateDto request, CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        await EnsureEmailIsAvailableAsync(email, null, cancellationToken);

        var usuario = new Usuario
        {
            Nombre = request.Nombre.Trim(),
            Email = email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            Rol = request.Rol.Trim()
        };

        await _unitOfWork.Usuarios.AddAsync(usuario, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(usuario);
    }

    public async Task<UsuarioDto> UpdateAsync(int id, UsuarioUpdateDto request, CancellationToken cancellationToken = default)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        var email = NormalizeEmail(request.Email);
        await EnsureEmailIsAvailableAsync(email, id, cancellationToken);

        usuario.Nombre = request.Nombre.Trim();
        usuario.Email = email;
        usuario.Rol = request.Rol.Trim();

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            usuario.PasswordHash = _passwordHasher.HashPassword(request.Password);
        }

        _unitOfWork.Usuarios.Update(usuario);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(usuario);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        _unitOfWork.Usuarios.Remove(usuario);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureEmailIsAvailableAsync(string email, int? currentUserId, CancellationToken cancellationToken)
    {
        var emailExists = currentUserId is null
            ? await _unitOfWork.Usuarios.AnyAsync(usuario => usuario.Email == email, cancellationToken)
            : await _unitOfWork.Usuarios.AnyAsync(usuario => usuario.Email == email && usuario.Id != currentUserId, cancellationToken);

        if (emailExists)
        {
            throw new ArgumentException("Ya existe un usuario con ese email.");
        }
    }

    private static UsuarioDto MapToDto(Usuario usuario) =>
        new()
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Email = usuario.Email,
            Rol = usuario.Rol
        };

    private static string NormalizeEmail(string email) =>
        email.Trim().ToLowerInvariant();
}
