namespace SalesBilling.Application.Common.Models;

public class JwtTokenResult
{
    public string Token { get; init; } = string.Empty;
    public DateTime ExpiresAt { get; init; }
}
