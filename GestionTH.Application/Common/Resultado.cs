namespace GestionTH.Application.Common;

/// <summary>
/// Respuesta estándar de los servicios: indica si la operación salió bien
/// y, si falló, el mensaje para mostrar al usuario. Evita usar excepciones
/// para errores de negocio (por ejemplo, "el código ya existe").
/// </summary>
public class Resultado
{
    public bool Exitoso { get; }          // true si todo salió bien
    public string? Error { get; }         // mensaje de error (null si fue exitoso)

    protected Resultado(bool exitoso, string? error)
    {
        Exitoso = exitoso;
        Error = error;
    }

    // Atajos para crear resultados de forma legible
    public static Resultado Ok() => new(true, null);
    public static Resultado Falla(string error) => new(false, error);
}