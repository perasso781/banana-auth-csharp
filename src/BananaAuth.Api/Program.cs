using BananaAuth.Api.Data;
using BananaAuth.Api.Middleware;
using BananaAuth.Api.Services;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;

// ===== Carrega variáveis do arquivo .env (deve estar na raiz do projeto) =====
Env.Load(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", ".env"));

var builder = WebApplication.CreateBuilder(args);

// ===== Carrega variáveis de ambiente no IConfiguration =====
// Variáveis no .env como "Jwt__SecretKey" viram "Jwt:SecretKey" no IConfiguration
builder.Configuration.AddEnvironmentVariables();

// ===== Validação fail-fast da chave JWT =====
// Se a chave não existir ou for fraca, a aplicação não sobe.
var jwtSecret = builder.Configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException(
        "Jwt:SecretKey não configurada. Verifique o arquivo .env.");

if (jwtSecret.Length < 32)
    throw new InvalidOperationException(
        "Jwt:SecretKey deve ter no mínimo 32 caracteres.");

// ===== Banco de Dados =====
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "ConnectionStrings:DefaultConnection não configurada.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// ===== Injeção de Dependência =====
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// ===== CORS - permite o front-end conversar com a API =====
// IMPORTANTE: em produção, restringir a domínios específicos.
var frontEndUrl = builder.Configuration["FrontEnd:Url"] ?? "http://localhost:5173";
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontEndPolicy", policy =>
    {
        policy.WithOrigins(frontEndUrl)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ===== Controllers + Swagger =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Banana Auth API",
        Version = "v1",
        Description = "Microsserviço de autenticação - Sistema de Reservas Banana Ltda."
    });
});

var app = builder.Build();

// ===== Aplica migrations / cria tabelas automaticamente =====
// Em produção, usar migrations explícitas via CLI.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ===== Pipeline HTTP =====

// Middleware global de erros DEVE ser o primeiro
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Banana Auth API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors("FrontEndPolicy");
app.UseAuthorization();
app.MapControllers();

// Health check simples
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "banana-auth" }));

app.Run();
