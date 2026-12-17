using GestionTH.Infrastructure.Identity;
using GestionTH.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GestionTH.Web.Controllers;

/// <summary>
/// Inicio y cierre de sesión con diseño propio, en español y con bloqueo por intentos.
/// </summary>

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager; // maneja la sesión (cookie)
    private readonly ILogger<AccountController> _logger;            // deja registro en el log

    // Inyección de dependencias: .NET nos entrega estos objetos ya listos
    public AccountController(SignInManager<ApplicationUser> signInManager,
                             ILogger<AccountController> logger)
    {
        _signInManager = signInManager;
        _logger = logger;
    }

    // GET /Account/IniciarSesion → muestra el formulario
    [HttpGet]
    [AllowAnonymous]
    public IActionResult IniciarSesion(string? returnUrl = null)
    {
        // Si ya inició sesión, no tiene sentido mostrarle el login
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    // POST /Account/IniciarSesion → valida correo y contraseña
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken] // evita ataques CSRF (formularios falsos desde otro sitio)
    public async Task<IActionResult> IniciarSesion(LoginViewModel modelo)
    {
        if (!ModelState.IsValid)
            return View(modelo); // faltan datos: vuelve con los mensajes de error

        // lockoutOnFailure: true → cada fallo suma; a los 5 se bloquea 15 min (S5)
        var resultado = await _signInManager.PasswordSignInAsync(
            modelo.Correo, modelo.Contrasena, modelo.Recordarme, lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            _logger.LogInformation("Inicio de sesión exitoso: {Correo}", modelo.Correo);

            // Solo redirige a URLs de NUESTRO sitio (evita "open redirect" a páginas falsas)
            if (Url.IsLocalUrl(modelo.ReturnUrl))
                return LocalRedirect(modelo.ReturnUrl!);

            return RedirectToAction("Index", "Home");
        }

        if (resultado.IsLockedOut)
            _logger.LogWarning("Cuenta bloqueada por intentos fallidos: {Correo}", modelo.Correo);
        else
            _logger.LogWarning("Intento fallido de inicio de sesión: {Correo}", modelo.Correo);

        // Mensaje GENÉRICO a propósito: no revelamos si el correo existe ni si está bloqueado.
        // Así un atacante no puede averiguar qué cuentas son reales (OWASP).
        ModelState.AddModelError(string.Empty,
            "No fue posible iniciar sesión. Verifica tus datos o intenta más tarde.");
        return View(modelo);
    }

    // POST /Account/CerrarSesion → es POST (no GET) para que un enlace malicioso no te saque
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> CerrarSesion()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(IniciarSesion));
    }

    // GET /Account/AccesoDenegado → cuando el usuario no tiene el rol necesario
    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccesoDenegado() => View();
}