using GestionTH.Domain.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GestionTH.Infrastructure.Identity;

/// <summary>
/// Crea los datos iniciales de seguridad al arrancar la aplicación:
/// 1) todos los roles del sistema (Roles.Todos);
/// 2) el usuario del desarrollador con rol SuperUsuario (y SOLO ese rol).
/// Es idempotente: se puede ejecutar muchas veces sin duplicar nada.
/// </summary>
public static class IdentitySeeder
{
    // Nombre visible del usuario del desarrollador
    private const string NombreAdmin = "Administrador del Sistema";

    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        // RoleManager y UserManager son "scoped" (viven por petición).
        // Al arrancar no hay petición, así que creamos un scope a mano.
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // ===== 1. Roles =====
        // Recorre los 5 roles de Roles.Todos y crea los que falten.
        foreach (var rol in Roles.Todos)
        {
            if (!await roleManager.RoleExistsAsync(rol))
                Verificar(await roleManager.CreateAsync(new IdentityRole(rol)), $"crear el rol {rol}");
        }

        // ===== 2. Usuario del desarrollador (SuperUsuario) =====
        // Correo y clave vienen de la configuración (user-secrets en desarrollo,
        // variables de entorno en producción). NUNCA escritos en el código.
        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];

        // Sin datos configurados no se crea el usuario (la app arranca igual).
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        var admin = await userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            // No existe: lo creamos. Identity guarda la clave como hash, nunca en texto plano.
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                NombreCompleto = NombreAdmin
            };
            Verificar(await userManager.CreateAsync(admin, password), "crear el usuario administrador");
        }
        else if (string.IsNullOrWhiteSpace(admin.NombreCompleto))
        {
            // Ya existía sin nombre: lo completamos.
            admin.NombreCompleto = NombreAdmin;
            Verificar(await userManager.UpdateAsync(admin), "actualizar el nombre del administrador");
        }

        // ===== 3. Roles del administrador: SOLO SuperUsuario =====
        // a) Quitamos cualquier otro rol que tenga (por ejemplo TalentoHumano del seed anterior).
        //    Segregación de funciones: el desarrollador no opera como Talento Humano.
        var rolesActuales = await userManager.GetRolesAsync(admin);
        var rolesSobrantes = rolesActuales.Where(r => r != Roles.SuperUsuario).ToList();
        if (rolesSobrantes.Count > 0)
            Verificar(await userManager.RemoveFromRolesAsync(admin, rolesSobrantes),
                      "quitar roles sobrantes al administrador");

        // b) Le asignamos SuperUsuario si aún no lo tiene.
        if (!rolesActuales.Contains(Roles.SuperUsuario))
            Verificar(await userManager.AddToRoleAsync(admin, Roles.SuperUsuario),
                      "asignar el rol SuperUsuario");
    }

    /// <summary>
    /// Si una operación de Identity falla, detiene el arranque y explica por qué
    /// (por ejemplo: "contraseña débil"). Así nunca queda la seguridad a medias sin aviso.
    /// </summary>
    private static void Verificar(IdentityResult resultado, string accion)
    {
        if (resultado.Succeeded) return;

        var errores = string.Join("; ", resultado.Errors.Select(e => e.Description));
        throw new InvalidOperationException($"Seed: no se pudo {accion}. {errores}");
    }
}