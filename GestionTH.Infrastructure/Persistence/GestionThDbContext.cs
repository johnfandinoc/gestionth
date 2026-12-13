using Microsoft.EntityFrameworkCore;

namespace GestionTH.Infrastructure.Persistence;

public class GestionThDbContext : DbContext
{
    public GestionThDbContext(DbContextOptions<GestionThDbContext> options)
        : base(options) { }

    // Aquí irán las tablas, ej: public DbSet<Empleado> Empleados => Set<Empleado>();
}