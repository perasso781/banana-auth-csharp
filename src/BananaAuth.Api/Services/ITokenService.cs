using BananaAuth.Api.Models;

namespace BananaAuth.Api.Services;

/// <summary>
/// Contrato para geração de tokens JWT.
/// Separado do AuthService seguindo o Single Responsibility Principle.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Gera um JWT assinado contendo o ID e email do usuário nas claims.
    /// </summary>
    /// <returns>Tupla com o token e a data de expiração.</returns>
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
