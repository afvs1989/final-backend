using BikeRental.Application.Ports;
using BikeRental.Application.Services;
using BikeRental.Domain.Ports;
using BikeRental.Infrastructure.Persistence;
using BikeRental.Infrastructure.Repositories;
using BikeRental.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BikeRental.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registra los adaptadores de infraestructura (persistencia y seguridad).</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<BikeRentalDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsAssembly(typeof(BikeRentalDbContext).Assembly.FullName)));

        services.AddScoped<IBicicletaRepository, BicicletaRepository>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IEstacionRepository, EstacionRepository>();
        services.AddScoped<IAlquilerRepository, AlquilerRepository>();

        var jwtOptions = new JwtOptions();
        configuration.GetSection(JwtOptions.SectionName).Bind(jwtOptions);
        services.AddSingleton(jwtOptions);
        services.AddSingleton<ITokenGenerator, JwtTokenGenerator>();

        var adminCredentials = new AdminCredentials();
        configuration.GetSection("Admin").Bind(adminCredentials);
        services.AddSingleton(adminCredentials);

        return services;
    }

    /// <summary>Aplica las migraciones pendientes y carga los datos de ejemplo iniciales.</summary>
    public static void MigrateAndSeed(this IServiceProvider provider)
    {
        using var scope = provider.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<BikeRentalDbContext>();
        ctx.Database.Migrate();
        DataSeeder.Seed(ctx);
    }
}
