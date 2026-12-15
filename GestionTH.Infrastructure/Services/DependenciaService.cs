using GestionTH.Application.Common;         // Resultado
using GestionTH.Application.Dependencias;   // DTOs e interfaz
using GestionTH.Domain.Entities;            // Entidad Dependencia
using GestionTH.Infrastructure.Persistence; // GestionThDbContext
using Microsoft.EntityFrameworkCore;

namespace GestionTH.Infrastructure.Services;

/// <summary>
/// Implementación de IDependenciaService con EF Core.
/// Aquí viven las reglas de negocio de las dependencias.
/// </summary>
public class DependenciaService : IDependenciaService
{
    private readonly GestionThDbContext _db;

    // El DbContext llega por inyección de dependencias (se registra en 7.2)
    public DependenciaService(GestionThDbContext db)
    {
        _db = db;
    }

    public async Task<List<DependenciaDto>> ListarAsync()
    {
        // AsNoTracking: solo lectura, más rápido (EF no vigila cambios)
        // Select: convierte a DTO dentro de la misma consulta SQL
        return await _db.Dependencias
            .AsNoTracking()
            .OrderBy(d => d.Codigo)
            .Select(d => new DependenciaDto
            {
                Id = d.Id,
                Codigo = d.Codigo,
                Nombre = d.Nombre,
                Sigla = d.Sigla,
                Activa = d.Activa,
                DependenciaPadreId = d.DependenciaPadreId,
                NombrePadre = d.DependenciaPadre != null ? d.DependenciaPadre.Nombre : null
            })
            .ToListAsync();
    }

    public async Task<DependenciaDto?> ObtenerPorIdAsync(int id)
    {
        return await _db.Dependencias
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DependenciaDto
            {
                Id = d.Id,
                Codigo = d.Codigo,
                Nombre = d.Nombre,
                Sigla = d.Sigla,
                Activa = d.Activa,
                DependenciaPadreId = d.DependenciaPadreId,
                NombrePadre = d.DependenciaPadre != null ? d.DependenciaPadre.Nombre : null
            })
            .FirstOrDefaultAsync();   // null si no existe
    }

    public async Task<Resultado> CrearAsync(DependenciaFormDto datos)
    {
        // Normalizamos: sin espacios sobrantes y código en MAYÚSCULAS
        var codigo = datos.Codigo.Trim().ToUpperInvariant();

        // Regla 1: el código no se repite
        if (await _db.Dependencias.AnyAsync(d => d.Codigo == codigo))
            return Resultado.Falla($"Ya existe una dependencia con el código {codigo}.");

        // Regla 2: si tiene padre, debe existir y estar activo
        var errorPadre = await ValidarPadreAsync(datos.DependenciaPadreId, idActual: null);
        if (errorPadre is not null)
            return Resultado.Falla(errorPadre);

        // Solo se copian los campos permitidos (anti-overposting)
        var dependencia = new Dependencia
        {
            Codigo = codigo,
            Nombre = datos.Nombre.Trim(),
            Sigla = string.IsNullOrWhiteSpace(datos.Sigla) ? null : datos.Sigla.Trim().ToUpperInvariant(),
            DependenciaPadreId = datos.DependenciaPadreId,
            Activa = true
        };

        _db.Dependencias.Add(dependencia);
        await _db.SaveChangesAsync();   // Aquí se ejecuta el INSERT (como un COMMIT)
        return Resultado.Ok();
    }

    public async Task<Resultado> ActualizarAsync(int id, DependenciaFormDto datos)
    {
        // Buscamos con seguimiento, porque la vamos a modificar
        var dependencia = await _db.Dependencias.FindAsync(id);
        if (dependencia is null)
            return Resultado.Falla("La dependencia no existe.");

        var codigo = datos.Codigo.Trim().ToUpperInvariant();

        // El código no puede repetirse con OTRA dependencia
        if (await _db.Dependencias.AnyAsync(d => d.Codigo == codigo && d.Id != id))
            return Resultado.Falla($"Ya existe otra dependencia con el código {codigo}.");

        // El padre no puede ser ella misma ni una de sus hijas
        var errorPadre = await ValidarPadreAsync(datos.DependenciaPadreId, idActual: id);
        if (errorPadre is not null)
            return Resultado.Falla(errorPadre);

        // Solo cambian los campos editables
        dependencia.Codigo = codigo;
        dependencia.Nombre = datos.Nombre.Trim();
        dependencia.Sigla = string.IsNullOrWhiteSpace(datos.Sigla) ? null : datos.Sigla.Trim().ToUpperInvariant();
        dependencia.DependenciaPadreId = datos.DependenciaPadreId;

        await _db.SaveChangesAsync();   // Aquí se ejecuta el UPDATE
        return Resultado.Ok();
    }

    public async Task<Resultado> DesactivarAsync(int id)
    {
        var dependencia = await _db.Dependencias.FindAsync(id);
        if (dependencia is null)
            return Resultado.Falla("La dependencia no existe.");

        if (!dependencia.Activa)
            return Resultado.Falla("La dependencia ya está inactiva.");

        // No se desactiva si tiene hijas activas
        if (await _db.Dependencias.AnyAsync(d => d.DependenciaPadreId == id && d.Activa))
            return Resultado.Falla("No se puede desactivar: tiene dependencias hijas activas.");

        // Borrado lógico: el registro se conserva para el historial
        dependencia.Activa = false;
        await _db.SaveChangesAsync();
        return Resultado.Ok();
    }

    /// <summary>
    /// Valida la dependencia padre. Devuelve el mensaje de error, o null si está bien.
    /// </summary>
    private async Task<string?> ValidarPadreAsync(int? padreId, int? idActual)
    {
        if (padreId is null)
            return null;   // Sin padre = dependencia raíz, es válido

        if (idActual is not null && padreId == idActual)
            return "Una dependencia no puede ser su propia dependencia superior.";

        var padre = await _db.Dependencias.AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == padreId);

        if (padre is null)
            return "La dependencia superior seleccionada no existe.";

        if (!padre.Activa)
            return "La dependencia superior está inactiva.";

        // Evita ciclos: subimos por la cadena de padres; si aparece la actual,
        // el nuevo padre es descendiente suyo (como recorrer un CONNECT BY hacia arriba)
        if (idActual is not null)
        {
            var actual = padre;
            while (actual.DependenciaPadreId is not null)
            {
                if (actual.DependenciaPadreId == idActual)
                    return "No puedes asignar como superior a una dependencia que depende de esta.";

                actual = await _db.Dependencias.AsNoTracking()
                    .FirstAsync(d => d.Id == actual.DependenciaPadreId);
            }
        }

        return null;
    }
}