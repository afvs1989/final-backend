using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BikeRental.Application.Ports;
using Microsoft.IdentityModel.Tokens;

namespace BikeRental.Infrastructure.Security;

/// <summary>Adaptador que implementa <see cref="ITokenGenerator"/> generando JWT.</summary>
public class JwtTokenGenerator(JwtOptions options) : ITokenGenerator
{
    public (string Token, DateTime Expira) Generar(string usuario)
    {
        var expira = DateTime.UtcNow.AddMinutes(options.MinutosExpiracion);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario),
            new Claim(ClaimTypes.Name, usuario),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            expires: expira,
            signingCredentials: creds);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return (tokenString, expira);
    }
}
