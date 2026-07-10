using BikeRental.Application.DTOs;
using BikeRental.Domain.Entities;

namespace BikeRental.Application.Common;

/// <summary>Conversiones entre entidades de dominio y DTOs.</summary>
internal static class Mappings
{
    public static BicicletaDto ToDto(this Bicicleta e) =>
        new(e.BicicletaId, e.Codigo, e.Tipo, e.Estado, e.UbicacionActual);

    public static ClienteDto ToDto(this Cliente e) =>
        new(e.ClienteId, e.Nombre, e.Documento, e.Telefono, e.Email);

    public static EstacionDto ToDto(this Estacion e) =>
        new(e.EstacionId, e.Nombre, e.Direccion, e.Capacidad, e.Ciudad);

    public static AlquilerDto ToDto(this Alquiler e) =>
        new(e.AlquilerId, e.ClienteId, e.Cliente?.Nombre, e.BicicletaId,
            e.Bicicleta?.Codigo, e.FechaInicio, e.FechaFin, e.EstaActivo);
}
