using BananaAuth.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BananaAuth.Api.Data;

/// <summary>
/// Contexto do Entity Framework Core.
/// Centraliza a conexão com o PostgreSQL e mapeia as entidades para tabelas.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Email único: previne cadastro duplicado em nível de banco
        // (defesa adicional além da verificação no AuthService)
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .ToTable("users");
    }
}
