using BikeRental.Domain.Entities;
using BikeRental.Domain.Ports;
using BikeRental.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BikeRental.Infrastructure.Repositories;

public class BicicletaRepository(BikeRentalDbContext ctx) : EfRepository<Bicicleta>(ctx), IBicicletaRepository { }

public class ClienteRepository(BikeRentalDbContext ctx) : EfRepository<Cliente>(ctx), IClienteRepository { }

public class EstacionRepository(BikeRentalDbContext ctx) : EfRepository<Estacion>(ctx), IEstacionRepository { }

public class AlquilerRepository(BikeRentalDbContext ctx) : EfRepository<Alquiler>(ctx), IAlquilerRepository
{
    public async Task<IReadOnlyList<Alquiler>> GetAllWithDetailsAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking()
            .Include(a => a.Cliente)
            .Include(a => a.Bicicleta)
            .OrderByDescending(a => a.FechaInicio)
            .ToListAsync(ct);

    public override async Task<Alquiler?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await Set.AsNoTracking()
            .Include(a => a.Cliente)
            .Include(a => a.Bicicleta)
            .FirstOrDefaultAsync(a => a.AlquilerId == id, ct);
}
