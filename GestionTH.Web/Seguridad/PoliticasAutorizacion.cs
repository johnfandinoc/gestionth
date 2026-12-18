using GestionTH.Domain.Constants;

namespace GestionTH.Web.Seguridad;

/// ÚNICO lugar donde se define qué roles cumplen cada política.
/// Es un método de extensión: en Program.cs se usa como builder.Services.AddPoliticasGestionTH()
public static class PoliticasAutorizacion
{
    public static IServiceCollection AddPoliticasGestionTH(this IServiceCollection services)
    {
        // RequireRole(a, b) = debe tener AL MENOS UNO de esos roles
        services.AddAuthorizationBuilder()
            .AddPolicy(Politicas.SoloSuperUsuario, p => p
                .RequireAuthenticatedUser()   // primero: debe haber iniciado sesión
                .RequireRole(Roles.SuperUsuario))
            .AddPolicy(Politicas.GestionFuncional, p => p
                .RequireAuthenticatedUser()
                .RequireRole(Roles.SuperUsuario, Roles.AdministradorFuncional))
            .AddPolicy(Politicas.GestionTalentoHumano, p => p
                .RequireAuthenticatedUser()
                .RequireRole(Roles.SuperUsuario, Roles.AdministradorFuncional, Roles.TalentoHumano));

        return services; // permite seguir encadenando
    }
}