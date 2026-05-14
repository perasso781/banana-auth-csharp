using BananaAuth.Api.DTOs;
using BananaAuth.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BananaAuth.Api.Controllers;

/// <summary>
/// Endpoints de autenticação: cadastro e login.
/// As respostas seguem o padrão REST e retornam DTOs (nunca entidades).
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Cadastra um novo usuário e já retorna um JWT válido.
    /// </summary>
    /// <response code="201">Usuário cadastrado com sucesso.</response>
    /// <response code="400">Dados inválidos (validação automática).</response>
    /// <response code="409">E-mail já cadastrado.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var response = await _authService.RegisterAsync(request);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    /// <summary>
    /// Autentica um usuário com e-mail e senha. Retorna um JWT válido.
    /// </summary>
    /// <response code="200">Autenticação bem-sucedida.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">Credenciais inválidas.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var response = await _authService.LoginAsync(request);
        return Ok(response);
    }
}
