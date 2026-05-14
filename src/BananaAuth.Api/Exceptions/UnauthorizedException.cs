namespace BananaAuth.Api.Exceptions;

/// <summary>
/// Lançada quando credenciais são inválidas no login.
/// O middleware converte para HTTP 401.
/// </summary>
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message) { }
}
