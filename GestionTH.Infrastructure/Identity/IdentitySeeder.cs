using GestionTH.Domain.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GestionTH.Infrastructure.Identity;

/// <summary>
/// Crea los datos iniciales de seguridad al arrancar la aplicación:
/// los roles del sistema y un usuario administrador (Talento Humano).
/// Es idempotente: si algo ya existe, no lo vuelve a crear.
/// </summary>
public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        // Creamos un "scope" porque RoleManager y UserManager viven por petición (scoped),
        // y al arrancar la app todavía no hay ninguna petición en curso.
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // ===== 1. Roles =====
        foreach (var rol in Roles.Todos)
        {
            // Solo crea el rol si no existe (equivale a un INSERT ... WHERE NOT EXISTS).
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));
        }

        // ===== 2. Usuario administrador =====
        // Los datos vienen de Secretos de usuario (nunca escritos en el código).
        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];

        // Si no hay datos configurados, no creamos el admin (y no fallamos).
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        var admin = await userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            // No existe: lo creamos.
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                NombreCompleto = "Administrador del Sistema"
            };

            var resultado = await userManager.CreateAsync(admin, password);
            if (!resultado.Succeeded)
            {
                // Si falla (ej. contraseña débil), mostramos por qué y detenemos el arranque.
                var errores = string.Join("; ", resultado.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"No se pudo crear el admin: {errores}");
            }
        }
        else if (string.IsNullOrWhiteSpace(admin.NombreCompleto))
        {
            // Ya existía (lo registramos a mano antes): completamos su nombre.
            admin.NombreCompleto = "Administrador del Sistema";
            await userManager.UpdateAsync(admin);
        }

        // Asignamos el rol TalentoHumano si aún no lo tiene.
        if (!await userManager.IsInRoleAsync(admin, Roles.TalentoHumano))
            await userManager.AddToRoleAsync(admin, Roles.TalentoHumano);
    }
}