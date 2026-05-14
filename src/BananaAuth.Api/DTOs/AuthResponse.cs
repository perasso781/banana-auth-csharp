namespace BananaAuth.Api.DTOs;

/// <summary>
/// Dados retornados após autenticação ou cadastro bem-sucedido.
/// IMPORTANTE: nunca contém PasswordHash nem dados sensíveis.
/// </summary>
public record AuthResponse(
    string Token,
    string Email,
    Guid UserId,
    DateTime ExpiresAt
);
