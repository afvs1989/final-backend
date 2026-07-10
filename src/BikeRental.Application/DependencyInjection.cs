using BikeRental.Application.Ports;
using BikeRental.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BikeRental.Application;

public static class DependencyInjection
{
    /// <summary>Registra los servicios de aplicación (puertos de entrada).</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IBicicletaService, BicicletaService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IEstacionService, EstacionService>();
        services.AddScoped<IAlquilerService, AlquilerService>();
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
