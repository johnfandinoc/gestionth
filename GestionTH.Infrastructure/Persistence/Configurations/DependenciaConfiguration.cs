using GestionTH.Domain.Entities;               // Trae la entidad Dependencia
using Microsoft.EntityFrameworkCore;            // Trae las herramientas de EF Core
using Microsoft.EntityFrameworkCore.Metadata.Builders; // Trae EntityTypeBuilder

namespace GestionTH.Infrastructure.Persistence.Configurations;

/// <summary>
/// Define cómo se guarda Dependencia en PostgreSQL: tabla, columnas, reglas y relaciones.
/// Así la entidad del Domain queda "limpia", sin detalles de base de datos.
/// </summary>
public class DependenciaConfiguration : IEntityTypeConfiguration<Dependencia>
{
    public void Configure(EntityTypeBuilder<Dependencia> builder)
    {
        // Nombre de la tabla en la base de datos
        builder.ToTable("Dependencias");

        // Llave primaria (Id se autoincrementa)
        builder.HasKey(d => d.Id);

        // Código: obligatorio, máximo 20 caracteres
        builder.Property(d => d.Codigo)
               .IsRequired()
               .HasMaxLength(20);

        // Índice único: no pueden existir dos dependencias con el mismo código
        builder.HasIndex(d => d.Codigo)
               .IsUnique();

        // Nombre: obligatorio, máximo 150 caracteres
        builder.Property(d => d.Nombre)
               .IsRequired()
               .HasMaxLength(150);

        // Sigla: opcional, máximo 20 caracteres
        builder.Property(d => d.Sigla)
               .HasMaxLength(20);

        // Activa: por defecto true (borrado lógico, nunca se borra físicamente)
        builder.Property(d => d.Activa)
               .HasDefaultValue(true);

        // Jerarquía: una dependencia tiene un padre opcional y muchas hijas.
        // Restrict impide borrar un padre que todavía tenga hijas (protege los datos).
        builder.HasOne(d => d.DependenciaPadre)
               .WithMany(d => d.Hijas)
               .HasForeignKey(d => d.DependenciaPadreId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}