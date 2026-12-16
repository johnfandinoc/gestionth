using GestionTH.Application.Common;

namespace GestionTH.Application.Dependencias;

/// <summary>
/// Contrato (qué se puede hacer con dependencias). La capa Application
/// define QUÉ hace; Infrastructure define CÓMO lo hace con la base de datos.
/// </summary>
public interface IDependenciaService
{
    // Lista todas las dependencias (activas e inactivas) para el administrador
    Task<List<DependenciaDto>> ListarAsync();

    // Busca una dependencia por su Id (null si no existe)
    Task<DependenciaDto?> ObtenerPorIdAsync(int id);

    // Crea una nueva dependencia validando reglas de negocio
    Task<Resultado> CrearAsync(DependenciaFormDto datos);

    // Modifica una dependencia existente
    Task<Resultado> ActualizarAsync(int id, DependenciaFormDto datos);

    // Borrado lógico: Activa = false (nunca se elimina físicamente)
    Task<Resultado> DesactivarAsync(int id);
}