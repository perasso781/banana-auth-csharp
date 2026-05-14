using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BananaAuth.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace BananaAuth.Api.Services;

/// <summary>
/// Gera tokens JWT assinados que serão validados pelo microsserviço Python.
/// A chave secreta vem das variáveis de ambiente e deve ser IDÊNTICA nos dois serviços.
/// </summary>
public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    public (string Token, DateTime ExpiresAt) GenerateToken(User user)
    {
        var secretKey = _config["Jwt:SecretKey"]
            ?? throw new InvalidOperationException("Jwt:SecretKey não configurada.");

        // Falha rápido se a chave for fraca (defesa em profundidade)
        if (secretKey.Length < 32)
            throw new InvalidOperationException("Jwt:SecretKey deve ter no mínimo 32 caracteres.");

        var issuer = _config["Jwt:Issuer"] ?? "BananaAuth";
        var audience = _config["Jwt:Audience"] ?? "BananaApp";
        var expirationMinutes = int.Parse(_config["Jwt:ExpirationMinutes"] ?? "60");

        // Claims do PDF: ID + email do usuário
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return (tokenString, expiresAt);
    }
}
