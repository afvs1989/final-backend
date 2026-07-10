using BikeRental.Domain.Entities;

namespace BikeRental.Domain.Ports;

/// <summary>Puerto para persistencia de bicicletas.</summary>
public interface IBicicletaRepository : IRepository<Bicicleta> { }

/// <summary>Puerto para persistencia de clientes.</summary>
public interface IClienteRepository : IRepository<Cliente> { }

/// <summary>Puerto para persistencia de estaciones.</summary>
public interface IEstacionRepository : IRepository<Estacion> { }

/// <summary>Puerto para persistencia de alquileres.</summary>
public interface IAlquilerRepository : IRepository<Alquiler>
{
    /// <summary>Obtiene los alquileres incluyendo cliente y bicicleta relacionados.</summary>
    Task<IReadOnlyList<Alquiler>> GetAllWithDetailsAsync(CancellationToken ct = default);
}
