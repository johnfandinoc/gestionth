namespace GestionTH.Application.Dependencias;

/// <summary>
/// Datos de una dependencia para MOSTRAR en listados y detalles (solo lectura).
/// </summary>
public class DependenciaDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Sigla { get; set; }
    public bool Activa { get; set; }
    public int? DependenciaPadreId { get; set; }
    public string? NombrePadre { get; set; }   // Nombre del padre, para mostrarlo en la tabla
}