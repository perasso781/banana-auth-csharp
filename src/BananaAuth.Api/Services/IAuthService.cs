using BananaAuth.Api.DTOs;

namespace BananaAuth.Api.Services;

/// <summary>
/// Contrato dos casos de uso de autenticação.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Cadastra um novo usuário com senha hasheada.
    /// Lança ConflictException se o e-mail já existir.
    /// </summary>
    Task<AuthResponse> RegisterAsync(RegisterRequest request);

    /// <summary>
    /// Autentica e retorna um JWT.
    /// Lança UnauthorizedException com mensagem genérica para credenciais inválidas.
    /// </summary>
    Task<AuthResponse> LoginAsync(LoginRequest request);
}
