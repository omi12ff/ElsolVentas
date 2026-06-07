using SalesBilling.Application.Common.Models;
using SalesBilling.Domain.Entities;

namespace SalesBilling.Application.Common.Interfaces;

public interface IJwtTokenService
{
    JwtTokenResult CreateToken(Usuario usuario);
}
