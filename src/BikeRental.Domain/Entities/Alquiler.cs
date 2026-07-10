namespace BikeRental.Domain.Entities;

/// <summary>
/// Entidad de dominio que representa un alquiler de una bicicleta por un cliente.
/// </summary>
public class Alquiler
{
    public int AlquilerId { get; set; }
    public int ClienteId { get; set; }
    public int BicicletaId { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }

    public Cliente? Cliente { get; set; }
    public Bicicleta? Bicicleta { get; set; }

    /// <summary>Indica si el alquiler sigue activo (sin fecha de finalización).</summary>
    public bool EstaActivo => FechaFin is null;
}
