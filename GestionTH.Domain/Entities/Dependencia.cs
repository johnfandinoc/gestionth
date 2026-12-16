namespace GestionTH.Domain.Entities;

/// <summary>
/// Unidad organizacional de la empresa (Dirección, Subdirección, Grupo...).
/// Es jerárquica: cada dependencia puede tener una dependencia padre.
/// </summary>
public class Dependencia
{
    public int Id { get; set; }                        // Llave primaria (autonumérica)

    public string Codigo { get; set; } = string.Empty; // Código interno único, ej: "DIR-01"
    public string Nombre { get; set; } = string.Empty; // Nombre visible, ej: "Dirección Financiera"
    public string? Sigla { get; set; }                 // Opcional (el ? permite null), ej: "DIFIN"

    public bool Activa { get; set; } = true;           // Borrado lógico: nunca se elimina, se inactiva

    // ===== Jerarquía (auto-referencia) =====
    public int? DependenciaPadreId { get; set; }       // null = dependencia raíz (nivel superior)
    public Dependencia? DependenciaPadre { get; set; } // Navegación al padre
    public ICollection<Dependencia> Hijas { get; set; } = new List<Dependencia>(); // Subdependencias
}