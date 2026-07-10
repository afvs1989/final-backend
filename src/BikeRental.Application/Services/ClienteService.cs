using BikeRental.Application.Common;
using BikeRental.Application.DTOs;
using BikeRental.Application.Ports;
using BikeRental.Domain.Entities;
using BikeRental.Domain.Ports;

namespace BikeRental.Application.Services;

public class ClienteService(IClienteRepository repo) : IClienteService
{
    public async Task<IReadOnlyList<ClienteDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await repo.GetAllAsync(ct);
        return items.Select(x => x.ToDto()).ToList();
    }

    public async Task<ClienteDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        return entity?.ToDto();
    }

    public async Task<ClienteDto> CreateAsync(CreateClienteDto dto, CancellationToken ct = default)
    {
        var entity = new Cliente
        {
            Nombre = dto.Nombre,
            Documento = dto.Documento,
            Telefono = dto.Telefono,
            Email = dto.Email
        };
        var created = await repo.AddAsync(entity, ct);
        return created.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateClienteDto dto, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null) return false;

        entity.Nombre = dto.Nombre;
        entity.Documento = dto.Documento;
        entity.Telefono = dto.Telefono;
        entity.Email = dto.Email;
        return await repo.UpdateAsync(entity, ct);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default) => repo.DeleteAsync(id, ct);
}
