using BikeRental.Application.Common;
using BikeRental.Application.DTOs;
using BikeRental.Application.Ports;
using BikeRental.Domain.Entities;
using BikeRental.Domain.Ports;

namespace BikeRental.Application.Services;

public class AlquilerService(IAlquilerRepository repo) : IAlquilerService
{
    public async Task<IReadOnlyList<AlquilerDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await repo.GetAllWithDetailsAsync(ct);
        return items.Select(x => x.ToDto()).ToList();
    }

    public async Task<AlquilerDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        return entity?.ToDto();
    }

    public async Task<AlquilerDto> CreateAsync(CreateAlquilerDto dto, CancellationToken ct = default)
    {
        var entity = new Alquiler
        {
            ClienteId = dto.ClienteId,
            BicicletaId = dto.BicicletaId,
            FechaInicio = dto.FechaInicio,
            FechaFin = dto.FechaFin
        };
        var created = await repo.AddAsync(entity, ct);
        return created.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateAlquilerDto dto, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null) return false;

        entity.ClienteId = dto.ClienteId;
        entity.BicicletaId = dto.BicicletaId;
        entity.FechaInicio = dto.FechaInicio;
        entity.FechaFin = dto.FechaFin;
        return await repo.UpdateAsync(entity, ct);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default) => repo.DeleteAsync(id, ct);
}
