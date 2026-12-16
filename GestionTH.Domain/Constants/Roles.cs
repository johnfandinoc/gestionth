namespace GestionTH.Domain.Constants;

/// <summary>
/// Roles del sistema, en orden jerárquico (de mayor a menor).
/// Son constantes para no escribir el texto a mano: un error de tipeo
/// rompería la seguridad sin avisar.
/// </summary>
public static class Roles
{
    // Solo el desarrollador: soporte técnico y emergencias. Siempre auditado.
    public const string SuperUsuario = "SuperUsuario";

    // Administrador del sistema en la empresa: usuarios, roles, permisos y parámetros.
    public const string AdministradorFuncional = "AdministradorFuncional";

    // Gestiona dependencias, empleados y novedades de personal.
    public const string TalentoHumano = "TalentoHumano";

    // Consulta y aprueba lo de su equipo.
    public const string Jefe = "Jefe";

    // Usa el Portal del Empleado (solo sus propios datos).
    public const string Empleado = "Empleado";

    // Todos los roles: el seed los recorre para crearlos en la base de datos.
    public static readonly string[] Todos =
        { SuperUsuario, AdministradorFuncional, TalentoHumano, Jefe, Empleado };

    // Para [Authorize(Roles = ...)]: separados por coma significa "cualquiera de estos".
    // Administración de usuarios y roles:
    public const string Administradores = SuperUsuario + "," + AdministradorFuncional;

    // Módulos de Talento Humano (dependencias, empleados...):
    public const string AdminTH = SuperUsuario + "," + AdministradorFuncional + "," + TalentoHumano;
}