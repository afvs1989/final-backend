namespace BikeRental.Application.DTOs;

public record EstacionDto(int EstacionId, string Nombre, string Direccion, int Capacidad, string Ciudad);

public record CreateEstacionDto(string Nombre, string Direccion, int Capacidad, string Ciudad);

public record UpdateEstacionDto(string Nombre, string Direccion, int Capacidad, string Ciudad);
