namespace FoodDeliveryApi.DTOs;

public record RegisterDto(string Email, string Password);

public record LoginDto(string Email, string Password);

public record RefreshTokenDto(string AccessToken, string RefreshToken);

public record TokenResponseDto(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAt,
    DateTime RefreshTokenExpiresAt);