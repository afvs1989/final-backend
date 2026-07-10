namespace BikeRental.Domain.Entities;

/// <summary>
/// Entidad de dominio que representa una estación física de bicicletas.
/// </summary>
public class Estacion
{
    public int EstacionId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public int Capacidad { get; set; }
    public string Ciudad { get; set; } = string.Empty;
}
