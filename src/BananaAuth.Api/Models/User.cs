using System.ComponentModel.DataAnnotations;

namespace BananaAuth.Api.Models;

/// <summary>
/// Entidade que representa um usuário no banco de dados.
/// IMPORTANTE: nunca retornada diretamente em respostas HTTP — sempre via DTO.
/// </summary>
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    // Hash BCrypt da senha. NUNCA exposto via API.
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
