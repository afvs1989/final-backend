namespace BikeRental.Application.DTOs;

public record AlquilerDto(
    int AlquilerId,
    int ClienteId,
    string? ClienteNombre,
    int BicicletaId,
    string? BicicletaCodigo,
    DateTime FechaInicio,
    DateTime? FechaFin,
    bool EstaActivo);

public record CreateAlquilerDto(int ClienteId, int BicicletaId, DateTime FechaInicio, DateTime? FechaFin);

public record UpdateAlquilerDto(int ClienteId, int BicicletaId, DateTime FechaInicio, DateTime? FechaFin);
