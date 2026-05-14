using System.ComponentModel.DataAnnotations;

namespace BananaAuth.Api.DTOs;

/// <summary>
/// Dados recebidos no endpoint POST /api/auth/register.
/// As Data Annotations garantem validação automática pelo ASP.NET Core.
/// </summary>
public class RegisterRequest
{
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [MinLength(8, ErrorMessage = "A senha deve ter no mínimo 8 caracteres.")]
    [MaxLength(100)]
    public string Password { get; set; } = string.Empty;
}
