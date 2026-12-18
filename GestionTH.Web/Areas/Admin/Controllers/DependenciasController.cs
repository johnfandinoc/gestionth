using GestionTH.Application.Dependencias;   // IDependenciaService y DTOs
using GestionTH.Domain.Constants;           // Roles
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;   // SelectList (listas desplegables)

namespace GestionTH.Web.Areas.Admin.Controllers;

/// <summary>
/// Pantallas de administración de Dependencias.
/// [Area]: pertenece al área Admin (URL /Admin/Dependencias).
/// </summary>
[Area("Admin")]
// Solo entran quienes cumplen la política GestionTalentoHumano
// (SuperUsuario, AdministradorFuncional o TalentoHumano).
// Esos roles se definen en Seguridad/PoliticasAutorizacion.cs
[Authorize(Policy = Politicas.GestionTalentoHumano)]
public class DependenciasController : Controller
{
    private readonly IDependenciaService _servicio;

    // El servicio llega por inyección (gracias al AddScoped del Paso 7)
    public DependenciasController(IDependenciaService servicio)
    {
        _servicio = servicio;
    }

    // GET /Admin/Dependencias → listado
    public async Task<IActionResult> Index()
    {
        var lista = await _servicio.ListarAsync();
        return View(lista);
    }

    // GET /Admin/Dependencias/Crear → formulario vacío
    public async Task<IActionResult> Crear()
    {
        await CargarPadresAsync(idExcluir: null, seleccionado: null);
        return View(new DependenciaFormDto());
    }

    // POST /Admin/Dependencias/Crear → guardar
    [HttpPost]
    [ValidateAntiForgeryToken]   // Protege contra CSRF (formularios falsos desde otro sitio)
    public async Task<IActionResult> Crear(DependenciaFormDto datos)
    {
        // 1. Validaciones de formato (las DataAnnotations del DTO)
        if (!ModelState.IsValid)
        {
            await CargarPadresAsync(null, datos.DependenciaPadreId);
            return View(datos);   // Vuelve a mostrar el formulario con los errores
        }

        // 2. Reglas de negocio (en el servicio)
        var resultado = await _servicio.CrearAsync(datos);
        if (!resultado.Exitoso)
        {
            ModelState.AddModelError(string.Empty, resultado.Error!);
            await CargarPadresAsync(null, datos.DependenciaPadreId);
            return View(datos);
        }

        // 3. Éxito: mensaje y volver al listado (patrón PRG: Post-Redirect-Get,
        //    evita que al recargar la página se guarde dos veces)
        TempData["Exito"] = "Dependencia creada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Admin/Dependencias/Editar/5 → formulario con datos
    public async Task<IActionResult> Editar(int id)
    {
        var dep = await _servicio.ObtenerPorIdAsync(id);
        if (dep is null) return NotFound();

        // Pasamos del DTO de lectura al DTO de formulario
        var form = new DependenciaFormDto
        {
            Codigo = dep.Codigo,
            Nombre = dep.Nombre,
            Sigla = dep.Sigla,
            DependenciaPadreId = dep.DependenciaPadreId
        };

        ViewBag.Id = id;
        await CargarPadresAsync(idExcluir: id, seleccionado: dep.DependenciaPadreId);
        return View(form);
    }

    // POST /Admin/Dependencias/Editar/5 → guardar cambios
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, DependenciaFormDto datos)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Id = id;
            await CargarPadresAsync(id, datos.DependenciaPadreId);
            return View(datos);
        }

        var resultado = await _servicio.ActualizarAsync(id, datos);
        if (!resultado.Exitoso)
        {
            ModelState.AddModelError(string.Empty, resultado.Error!);
            ViewBag.Id = id;
            await CargarPadresAsync(id, datos.DependenciaPadreId);
            return View(datos);
        }

        TempData["Exito"] = "Dependencia actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // POST /Admin/Dependencias/Desactivar/5 → borrado lógico
    // Solo POST: un enlace GET nunca debe cambiar datos.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Desactivar(int id)
    {
        var resultado = await _servicio.DesactivarAsync(id);
        if (resultado.Exitoso)
            TempData["Exito"] = "Dependencia desactivada.";
        else
            TempData["Error"] = resultado.Error;

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Llena la lista desplegable "Dependencia superior" solo con dependencias activas.
    /// En edición excluye la propia dependencia (no puede ser su propio padre).
    /// </summary>
    private async Task CargarPadresAsync(int? idExcluir, int? seleccionado)
    {
        var activas = (await _servicio.ListarAsync())
            .Where(d => d.Activa && d.Id != idExcluir)
            .Select(d => new { d.Id, Texto = $"{d.Codigo} - {d.Nombre}" });

        ViewBag.Padres = new SelectList(activas, "Id", "Texto", seleccionado);
    }
}