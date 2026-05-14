using System.Net;
using System.Text.Json;
using BananaAuth.Api.Exceptions;

namespace BananaAuth.Api.Middleware;

/// <summary>
/// Captura todas as exceções não tratadas e devolve resposta JSON padronizada.
/// Evita que stack traces vazem para o cliente.
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // Mapeia exceções customizadas para códigos HTTP apropriados
        var (statusCode, message) = exception switch
        {
            UnauthorizedException => ((int)HttpStatusCode.Unauthorized, exception.Message),
            ConflictException => ((int)HttpStatusCode.Conflict, exception.Message),
            _ => ((int)HttpStatusCode.InternalServerError, "Erro interno do servidor.")
        };

        // Erros 500 vão pro log (com stack trace) mas NÃO pro cliente
        if (statusCode == 500)
        {
            _logger.LogError(exception, "Erro não tratado: {Message}", exception.Message);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = JsonSerializer.Serialize(new
        {
            error = message,
            statusCode
        });

        await context.Response.WriteAsync(response);
    }
}
