namespace BikeRental.Domain.Entities;

/// <summary>
/// Entidad de dominio que representa a un cliente del sistema.
/// </summary>
public class Cliente
{
    public int ClienteId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
