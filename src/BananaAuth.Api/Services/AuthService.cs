using BananaAuth.Api.Data;
using BananaAuth.Api.DTOs;
using BananaAuth.Api.Exceptions;
using BananaAuth.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BananaAuth.Api.Services;

/// <summary>
/// Implementa a lógica de cadastro e login.
/// Usa BCrypt para hash de senhas e delega a criação do JWT ao TokenService.
/// </summary>
public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly ITokenService _tokenService;

    // BCrypt work factor 12 = ~250ms por hash. Lento o suficiente
    // para inviabilizar brute force, rápido o suficiente para UX.
    private const int BCryptWorkFactor = 12;

    public AuthService(AppDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Normalizar e-mail evita duplicatas por diferença de caixa
        var email = request.Email.Trim().ToLowerInvariant();

        var emailExists = await _context.Users
            .AnyAsync(u => u.Email == email);

        if (emailExists)
            throw new ConflictException("Já existe um usuário cadastrado com este e-mail.");

        var user = new User
        {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, BCryptWorkFactor)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var (token, expiresAt) = _tokenService.GenerateToken(user);

        return new AuthResponse(
            Token: token,
            Email: user.Email,
            UserId: user.Id,
            ExpiresAt: expiresAt
        );
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        // IMPORTANTE: mensagem genérica de propósito.
        // Diferenciar "email não existe" de "senha errada" permite
        // que um atacante descubra quais emails estão cadastrados.
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Credenciais inválidas.");

        var (token, expiresAt) = _tokenService.GenerateToken(user);

        return new AuthResponse(
            Token: token,
            Email: user.Email,
            UserId: user.Id,
            ExpiresAt: expiresAt
        );
    }
}
