using System.ComponentModel.DataAnnotations;

namespace BananaAuth.Api.DTOs;

/// <summary>
/// Dados recebidos no endpoint POST /api/auth/login.
/// </summary>
public class LoginRequest
{
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Password { get; set; } = string.Empty;
}
