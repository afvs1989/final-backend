using BikeRental.Application.Common;
using BikeRental.Application.DTOs;
using BikeRental.Application.Ports;
using BikeRental.Domain.Entities;
using BikeRental.Domain.Ports;

namespace BikeRental.Application.Services;

public class EstacionService(IEstacionRepository repo) : IEstacionService
{
    public async Task<IReadOnlyList<EstacionDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await repo.GetAllAsync(ct);
        return items.Select(x => x.ToDto()).ToList();
    }

    public async Task<EstacionDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        return entity?.ToDto();
    }

    public async Task<EstacionDto> CreateAsync(CreateEstacionDto dto, CancellationToken ct = default)
    {
        var entity = new Estacion
        {
            Nombre = dto.Nombre,
            Direccion = dto.Direccion,
            Capacidad = dto.Capacidad,
            Ciudad = dto.Ciudad
        };
        var created = await repo.AddAsync(entity, ct);
        return created.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateEstacionDto dto, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null) return false;

        entity.Nombre = dto.Nombre;
        entity.Direccion = dto.Direccion;
        entity.Capacidad = dto.Capacidad;
        entity.Ciudad = dto.Ciudad;
        return await repo.UpdateAsync(entity, ct);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default) => repo.DeleteAsync(id, ct);
}
