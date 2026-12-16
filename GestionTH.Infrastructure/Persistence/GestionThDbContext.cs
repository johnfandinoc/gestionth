using GestionTH.Domain.Entities;               // Entidades del dominio
using GestionTH.Infrastructure.Identity;       // ApplicationUser
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // IdentityDbContext
using Microsoft.EntityFrameworkCore;

namespace GestionTH.Infrastructure.Persistence;

/// <summary>
/// Puente entre el código y PostgreSQL. Hereda las tablas de Identity
/// y agrega las del negocio.
/// </summary>
public class GestionThDbContext : IdentityDbContext<ApplicationUser>
{
    public GestionThDbContext(DbContextOptions<GestionThDbContext> options)
        : base(options)
    {
    }

    // Tabla Dependencias (cada DbSet es una tabla)
    public DbSet<Dependencia> Dependencias => Set<Dependencia>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // OBLIGATORIO primero: configura las tablas de Identity (AspNetUsers, etc.)
        base.OnModelCreating(builder);

        // Aplica automáticamente todas las clases IEntityTypeConfiguration
        // de este proyecto (por ejemplo, DependenciaConfiguration)
        builder.ApplyConfigurationsFromAssembly(typeof(GestionThDbContext).Assembly);
    }
}