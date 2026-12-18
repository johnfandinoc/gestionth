// ===== Usings: importan las clases que vamos a usar =====
using GestionTH.Infrastructure;               // AddInfrastructure (DbContext + PostgreSQL)
using GestionTH.Infrastructure.Identity;      // ApplicationUser (nuestro usuario)
using GestionTH.Infrastructure.Persistence;   // GestionThDbContext
using Microsoft.AspNetCore.Identity;          // IdentityRole y opciones de Identity
using GestionTH.Web.Seguridad;

// Crea el "constructor" de la aplicación: lee appsettings, secretos de usuario, etc.
var builder = WebApplication.CreateBuilder(args);

// ===== 1. REGISTRO DE SERVICIOS (inyección de dependencias) =====

// Habilita MVC: controladores + vistas Razor.
builder.Services.AddControllersWithViews();

// Políticas de autorización con nombre
builder.Services.AddPoliticasGestionTH();

// Registra el DbContext con PostgreSQL (definido en la capa Infrastructure).
builder.Services.AddInfrastructure(builder.Configuration);

// Registra Identity: usuarios, contraseñas, login y pantallas por defecto.
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    // ===== Inicio de sesión =====
    // Por ahora no exigimos confirmar el correo: los usuarios los crea el administrador.
    options.SignIn.RequireConfirmedAccount = false;

    // ===== Contraseñas fuertes (recomendación OWASP) =====
    options.Password.RequiredLength = 12;          // mínimo 12 caracteres
    options.Password.RequireUppercase = true;      // al menos una MAYÚSCULA
    options.Password.RequireLowercase = true;      // al menos una minúscula
    options.Password.RequireDigit = true;          // al menos un número
    options.Password.RequireNonAlphanumeric = true;// al menos un símbolo (!, #, $...)
    options.Password.RequiredUniqueChars = 5;      // evita cosas como "Aaaaaaaaaa1!"

    // ===== Bloqueo por intentos fallidos =====
    options.Lockout.MaxFailedAccessAttempts = 5;                       // 5 intentos malos...
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15); // ...= 15 min bloqueado
    options.Lockout.AllowedForNewUsers = true;                         // aplica también a usuarios nuevos

    // ===== Usuario =====
    options.User.RequireUniqueEmail = true;        // no puede haber dos cuentas con el mismo correo
})
    .AddRoles<IdentityRole>()                       // Activa roles: Empleado, Jefe, TalentoHumano.
    .AddEntityFrameworkStores<GestionThDbContext>(); // Guarda usuarios y roles en PostgreSQL vía EF.

// ===== Cookie de sesión =====
builder.Services.ConfigureApplicationCookie(options =>
{
    // Nuestras pantallas, en vez de las de Identity
    options.LoginPath = "/Account/IniciarSesion";        // si no ha iniciado sesión
    options.LogoutPath = "/Account/CerrarSesion";
    options.AccessDeniedPath = "/Account/AccesoDenegado"; // si no tiene el rol

    options.Cookie.Name = "GestionTH.Auth";                     // nombre propio, no revela la tecnología
    options.Cookie.HttpOnly = true;                             // JavaScript no puede leerla (protege de XSS)
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;    // solo viaja por HTTPS
    options.Cookie.SameSite = SameSiteMode.Strict;              // no se envía desde otros sitios (CSRF)

    options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // 30 min sin actividad = sesión cerrada
    options.SlidingExpiration = true;                  // cada clic renueva los 30 min
});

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

// ===== Pantallas de Identity CERRADAS =====
// Ya no usamos ninguna página de Identity: login, salida y acceso denegado son nuestros.
// Bloqueamos todo lo que empiece por /Identity (registro, Manage, DeletePersonalData...).
string[] rutasBloqueadas =
{
    "/Identity"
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