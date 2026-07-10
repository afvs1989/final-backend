namespace BikeRental.Application.Ports;

/// <summary>
/// Puerto secundario (driven port) para la generación de tokens de autenticación.
/// La infraestructura implementa la generación concreta (p. ej. JWT).
/// </summary>
public interface ITokenGenerator
{
    /// <summary>Genera un token para el usuario indicado y devuelve el token y su expiración.</summary>
    (string Token, DateTime Expira) Generar(string usuario);
}
