using BikeRental.Domain.Entities;

namespace BikeRental.Infrastructure.Persistence;

/// <summary>Carga datos de ejemplo iniciales en la base de datos en memoria.</summary>
public static class DataSeeder
{
    public static void Seed(BikeRentalDbContext ctx)
    {
        if (ctx.Bicicletas.Any() || ctx.Clientes.Any() || ctx.Estaciones.Any())
            return;

        var estaciones = new[]
        {
            new Estacion { Nombre = "Estación Centro", Direccion = "Cra 7 # 32-16", Capacidad = 20, Ciudad = "Bogotá" },
            new Estacion { Nombre = "Estación Norte", Direccion = "Calle 100 # 15-20", Capacidad = 15, Ciudad = "Bogotá" },
            new Estacion { Nombre = "Estación El Poblado", Direccion = "Cra 43A # 5-15", Capacidad = 25, Ciudad = "Medellín" }
        };
        ctx.Estaciones.AddRange(estaciones);

        var bicicletas = new[]
        {
            new Bicicleta { Codigo = "BIC-001", Tipo = "Urbana", Estado = "Disponible", UbicacionActual = "Estación Centro" },
            new Bicicleta { Codigo = "BIC-002", Tipo = "Montaña", Estado = "Disponible", UbicacionActual = "Estación Norte" },
            new Bicicleta { Codigo = "BIC-003", Tipo = "Eléctrica", Estado = "Alquilada", UbicacionActual = "En ruta" },
            new Bicicleta { Codigo = "BIC-004", Tipo = "Urbana", Estado = "Mantenimiento", UbicacionActual = "Taller" }
        };
        ctx.Bicicletas.AddRange(bicicletas);

        var clientes = new[]
        {
            new Cliente { Nombre = "Ana Gómez", Documento = "1012345678", Telefono = "3001112233", Email = "ana@example.com" },
            new Cliente { Nombre = "Carlos Ruiz", Documento = "1023456789", Telefono = "3014445566", Email = "carlos@example.com" }
        };
        ctx.Clientes.AddRange(clientes);

        ctx.SaveChanges();

        ctx.Alquileres.Add(new Alquiler
        {
            ClienteId = clientes[0].ClienteId,
            BicicletaId = bicicletas[2].BicicletaId,
            FechaInicio = DateTime.UtcNow.AddHours(-2),
            FechaFin = null
        });
        ctx.SaveChanges();
    }
}
