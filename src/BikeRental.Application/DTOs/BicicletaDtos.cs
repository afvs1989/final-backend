namespace BikeRental.Application.DTOs;

public record BicicletaDto(int BicicletaId, string Codigo, string Tipo, string Estado, string UbicacionActual);

public record CreateBicicletaDto(string Codigo, string Tipo, string Estado, string UbicacionActual);

public record UpdateBicicletaDto(string Codigo, string Tipo, string Estado, string UbicacionActual);
