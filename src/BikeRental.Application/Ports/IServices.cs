using BikeRental.Application.DTOs;

namespace BikeRental.Application.Ports;

/// <summary>Puerto de entrada (driving port) para la gestión de bicicletas.</summary>
public interface IBicicletaService
{
    Task<IReadOnlyList<BicicletaDto>> GetAllAsync(CancellationToken ct = default);
    Task<BicicletaDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<BicicletaDto> CreateAsync(CreateBicicletaDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdateBicicletaDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>Puerto de entrada para la gestión de clientes.</summary>
public interface IClienteService
{
    Task<IReadOnlyList<ClienteDto>> GetAllAsync(CancellationToken ct = default);
    Task<ClienteDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ClienteDto> CreateAsync(CreateClienteDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdateClienteDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>Puerto de entrada para la gestión de estaciones.</summary>
public interface IEstacionService
{
    Task<IReadOnlyList<EstacionDto>> GetAllAsync(CancellationToken ct = default);
    Task<EstacionDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<EstacionDto> CreateAsync(CreateEstacionDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdateEstacionDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>Puerto de entrada para la gestión de alquileres.</summary>
public interface IAlquilerService
{
    Task<IReadOnlyList<AlquilerDto>> GetAllAsync(CancellationToken ct = default);
    Task<AlquilerDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<AlquilerDto> CreateAsync(CreateAlquilerDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdateAlquilerDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>Puerto de entrada para autenticación.</summary>
public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken ct = default);
}
