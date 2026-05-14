namespace BananaAuth.Api.Exceptions;

/// <summary>
/// Lançada ao tentar cadastrar um e-mail que já existe.
/// O middleware converte para HTTP 409 (Conflict).
/// </summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}
