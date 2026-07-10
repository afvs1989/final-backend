namespace BikeRental.Application.DTOs;

public record ClienteDto(int ClienteId, string Nombre, string Documento, string Telefono, string Email);

public record CreateClienteDto(string Nombre, string Documento, string Telefono, string Email);

public record UpdateClienteDto(string Nombre, string Documento, string Telefono, string Email);
