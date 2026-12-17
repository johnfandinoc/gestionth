using System.ComponentModel.DataAnnotations;

namespace GestionTH.Web.Models;

/// <summary>
/// Datos que llegan del formulario de inicio de sesión.
/// Las anotaciones validan los campos y muestran los mensajes en español.
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "Escribe tu correo.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [Display(Name = "Correo electrónico")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe tu contraseña.")]
    [DataType(DataType.Password)] // la vista la muestra con puntos ••••
    [Display(Name = "Contraseña")]
    public string Contrasena { get; set; } = string.Empty;

    [Display(Name = "Recordarme en este equipo")]
    public bool Recordarme { get; set; }

    // Página a la que quería ir el usuario antes de que le pidieran iniciar sesión
    public string? ReturnUrl { get; set; }
}