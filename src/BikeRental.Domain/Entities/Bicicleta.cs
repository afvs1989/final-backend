namespace BikeRental.Domain.Entities;

/// <summary>
/// Entidad de dominio que representa una bicicleta del sistema de alquiler.
/// </summary>
public class Bicicleta
{
    public int BicicletaId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Estado { get; set; } = "Disponible";
    public string UbicacionActual { get; set; } = string.Empty;
}
