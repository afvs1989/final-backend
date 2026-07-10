using BikeRental.Application.Common;
using BikeRental.Application.DTOs;
using BikeRental.Application.Ports;
using BikeRental.Domain.Entities;
using BikeRental.Domain.Ports;

namespace BikeRental.Application.Services;

public class BicicletaService(IBicicletaRepository repo) : IBicicletaService
{
    public async Task<IReadOnlyList<BicicletaDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await repo.GetAllAsync(ct);
        return items.Select(x => x.ToDto()).ToList();
    }

    public async Task<BicicletaDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        return entity?.ToDto();
    }

    public async Task<BicicletaDto> CreateAsync(CreateBicicletaDto dto, CancellationToken ct = default)
    {
        var entity = new Bicicleta
        {
            Codigo = dto.Codigo,
            Tipo = dto.Tipo,
            Estado = string.IsNullOrWhiteSpace(dto.Estado) ? "Disponible" : dto.Estado,
            UbicacionActual = dto.UbicacionActual
        };
        var created = await repo.AddAsync(entity, ct);
        return created.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateBicicletaDto dto, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null) return false;

        entity.Codigo = dto.Codigo;
        entity.Tipo = dto.Tipo;
        entity.Estado = dto.Estado;
        entity.UbicacionActual = dto.UbicacionActual;
        return await repo.UpdateAsync(entity, ct);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default) => repo.DeleteAsync(id, ct);
}
