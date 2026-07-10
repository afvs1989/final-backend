namespace BikeRental.Infrastructure.Security;

/// <summary>Configuración para la emisión y validación de tokens JWT.</summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = "clave-super-secreta-para-bike-rental-cambia-esto-1234567890";
    public string Issuer { get; set; } = "BikeRental.Api";
    public string Audience { get; set; } = "BikeRental.Client";
    public int MinutosExpiracion { get; set; } = 480;
}
