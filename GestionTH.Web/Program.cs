// ===== Usings: importan las clases que vamos a usar =====
using GestionTH.Infrastructure;               // AddInfrastructure (DbContext + PostgreSQL)
using GestionTH.Infrastructure.Identity;      // ApplicationUser (nuestro usuario)
using GestionTH.Infrastructure.Persistence;   // GestionThDbContext
using Microsoft.AspNetCore.Identity;          // IdentityRole y opciones de Identity

// Crea el "constructor" de la aplicación: lee appsettings, secretos de usuario, etc.
var builder = WebApplication.CreateBuilder(args);

// ===== 1. REGISTRO DE SERVICIOS (inyección de dependencias) =====

// Habilita MVC: controladores + vistas Razor.
builder.Services.AddControllersWithViews();


// Las páginas de Identity para crear cuenta quedan bloqueadas para todos.
// Si alguien escribe la URL a mano, recibe "Acceso denegado".
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeAreaPage("Identity", "/Account/Register", "Bloqueado");
    options.Conventions.AuthorizeAreaPage("Identity", "/Account/RegisterConfirmation", "Bloqueado");
    options.Conventions.AuthorizeAreaPage("Identity", "/Account/ExternalLogin", "Bloqueado");
});

// Registra el DbContext con PostgreSQL (definido en la capa Infrastructure).
builder.Services.AddInfrastructure(builder.Configuration);

// Registra Identity: usuarios, contraseñas, login y pantallas por defecto.
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    // No exigir confirmación por correo (no tenemos servidor de correo aún).
    options.SignIn.RequireConfirmedAccount = false;
    // Contraseña mínima de 8 caracteres.
    options.Password.RequiredLength = 8;
})
    .AddRoles<IdentityRole>()                       // Activa roles: Empleado, Jefe, TalentoHumano.
    .AddEntityFrameworkStores<GestionThDbContext>(); // Guarda usuarios y roles en PostgreSQL vía EF.

// Construye la aplicación con todo lo registrado arriba.
var app = builder.Build();

// Siembra roles y usuario administrador si no existen (ver IdentitySeeder).
await IdentitySeeder.SeedAsync(app.Services, app.Configuration);

// ===== 2. PIPELINE HTTP (el orden importa: cada petición pasa por aquí en este orden) =====

// En producción: página de error amigable y HSTS (obliga HTTPS en el navegador).
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();   // Redirige http:// a https://

// ===== Registro público CERRADO =====
// Register trae [AllowAnonymous], que ignora las políticas.
// Por eso la cortamos aquí, antes de que llegue a Identity.
string[] rutasBloqueadas =
{
    "/Identity/Account/Register",
    "/Identity/Account/RegisterConfirmation",
    "/Identity/Account/ExternalLogin"
};

app.Use(async (context, next) =>
{
    // StartsWithSegments no distingue mayúsculas: /REGISTER también queda bloqueada
    if (rutasBloqueadas.Any(r => context.Request.Path.StartsWithSegments(r)))
    {
        // 404 "no existe": no le damos pistas a un atacante (aplica a GET y POST)
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return; // la petición se detiene aquí
    }
    await next(); // las demás rutas siguen normal
});

app.UseRouting();            // Decide qué controlador/página atiende la URL

app.UseAuthentication();     // 1º ¿Quién eres? (lee la cookie de sesión)
app.UseAuthorization();      // 2º ¿Qué puedes hacer? (valida roles y permisos)

app.MapStaticAssets();       // Sirve CSS, JS e imágenes de wwwroot

// Rutas de Areas: /Admin/Dependencias/Index
// Va ANTES de la ruta "default" porque las rutas se evalúan en orden.
app.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Ruta por defecto de MVC: /Controlador/Acción/Id  → por defecto Home/Index
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Publica las Razor Pages de Identity (/Identity/Account/Login, Register, Logout...).
app.MapRazorPages();

// Arranca el servidor web.
app.Run();