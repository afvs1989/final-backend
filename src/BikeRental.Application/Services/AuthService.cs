using BikeRental.Application.DTOs;
using BikeRental.Application.Ports;

namespace BikeRental.Application.Services;

/// <summary>Credenciales de administrador por defecto (admin / admin).</summary>
public class AdminCredentials
{
    public string Usuario { get; set; } = "admin";
    public string Password { get; set; } = "admin";
}

public class AuthService(ITokenGenerator tokenGenerator, AdminCredentials credentials) : IAuthService
{
    public Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken ct = default)
    {
        var esValido =
            string.Equals(request.Usuario, credentials.Usuario, StringComparison.OrdinalIgnoreCase) &&
            request.Password == credentials.Password;

        if (!esValido)
            return Task.FromResult<LoginResponseDto?>(null);

        var (token, expira) = tokenGenerator.Generar(credentials.Usuario);
        return Task.FromResult<LoginResponseDto?>(new LoginResponseDto(token, credentials.Usuario, expira));
    }
}
