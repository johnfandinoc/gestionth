namespace GestionTH.Domain.Constants;

/// <summary>
/// Nombres de los roles del sistema. Usar siempre estas constantes
/// en lugar de escribir el texto a mano (evita errores de digitación).
/// </summary>
public static class Roles
{
    public const string Empleado = "Empleado";            // Consulta su información y radica solicitudes
    public const string Jefe = "Jefe";                    // Además aprueba solicitudes de su equipo
    public const string TalentoHumano = "TalentoHumano";  // Administrador: gestiona empleados, cargos, etc.

    /// <summary>Lista con todos los roles, útil para recorrerlos en el seed.</summary>
    public static readonly string[] Todos = { Empleado, Jefe, TalentoHumano };
}