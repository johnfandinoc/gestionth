using System.ComponentModel.DataAnnotations;

namespace GestionTH.Application.Dependencias;

/// <summary>
/// Datos que llegan desde el formulario de CREAR o EDITAR.
/// Solo trae los campos que el usuario puede modificar.
/// Las validaciones se revisan en el servidor (no confiar solo en el navegador).
/// </summary>
public class DependenciaFormDto
{
    [Required(ErrorMessage = "El código es obligatorio.")]
    [StringLength(20, ErrorMessage = "El código no puede superar 20 caracteres.")]
    [RegularExpression(@"^[A-Za-z0-9\-]+$",
        ErrorMessage = "El código solo admite letras, números y guiones.")]

    [Display(Name = "Código")]               // encima de Codigo
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "La sigla no puede superar 20 caracteres.")]
    public string? Sigla { get; set; }

    // Dependencia superior (opcional: null = dependencia raíz)
    [Display(Name = "Dependencia superior")] // encima de DependenciaPadreId
    public int? DependenciaPadreId { get; set; }
}