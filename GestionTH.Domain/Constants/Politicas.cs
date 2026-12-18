namespace GestionTH.Domain.Constants;

/// Nombres de las políticas de autorización (constantes para evitar errores de tipeo).
/// Los roles de cada una se definen en GestionTH.Web/Seguridad/PoliticasAutorizacion.cs
public static class Politicas
{
    public const string SoloSuperUsuario = "SoloSuperUsuario";         // solo el desarrollador
    public const string GestionFuncional = "GestionFuncional";         // usuarios, roles, parámetros
    public const string GestionTalentoHumano = "GestionTalentoHumano"; // dependencias, empleados...
}