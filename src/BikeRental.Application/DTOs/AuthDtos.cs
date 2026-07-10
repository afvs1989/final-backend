namespace BikeRental.Application.DTOs;

public record LoginRequestDto(string Usuario, string Password);

public record LoginResponseDto(string Token, string Usuario, DateTime Expira);
