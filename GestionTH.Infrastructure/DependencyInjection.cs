using GestionTH.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using GestionTH.Application.Dependencias;   // IDependenciaService
using GestionTH.Infrastructure.Services;    // DependenciaService

namespace GestionTH.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<GestionThDbContext>(options =>
    options.UseNpgsql(config.GetConnectionString("GestionTH")));

        // AddScoped: una instancia por cada petición web.
        // Cuando alguien pida IDependenciaService, recibe DependenciaService.
        services.AddScoped<IDependenciaService, DependenciaService>();

        return services;   // Siempre de último: aquí termina el método
    }
}