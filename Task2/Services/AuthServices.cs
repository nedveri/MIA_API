using System.Security.Cryptography;
using System.Text;
using FoodDeliveryApi.DTOs;
using FoodDeliveryApi.Models;
using FoodDeliveryApi.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace FoodDeliveryApi.Services;

public interface IAuthService
{
    Task<TokenResponseDto> RegisterAsync(RegisterDto dto);
    Task<TokenResponseDto?> LoginAsync(LoginDto dto);
    Task<TokenResponseDto?> RefreshAsync(RefreshTokenDto dto);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokens;
    private readonly IPasswordHasher<AppUser> _passwordHasher;
    private readonly JwtSettings _settings;

    public AuthService(
        IUserRepository users,
        ITokenService tokens,
        IPasswordHasher<AppUser> passwordHasher,
        IOptions<JwtSettings> settings)
    {
        _users = users;
        _tokens = tokens;
        _passwordHasher = passwordHasher;
        _settings = settings.Value;
    }

    public async Task<TokenResponseDto> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _users.GetByEmailAsync(email) != null)
            throw new InvalidOperationException("Ця пошта вже зареєстрована.");

        var user = new AppUser
        {
            Email = email,
            Role = "User"
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
        user.RefreshToken = _tokens.GenerateRefreshToken();
        user.RefreshTokenExpiryTime =
            DateTime.UtcNow.AddDays(_settings.RefreshTokenExpirationDays);
        user.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        await _users.CreateAsync(user);

        return CreateResponse(user);
    }

    public async Task<TokenResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _users.GetByEmailAsync(
            dto.Email.Trim().ToLowerInvariant());

        if (user == null)
            return null;

        var result = _passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash, dto.Password);

        if (result == PasswordVerificationResult.Failed)
            return null;

        user.RefreshToken = _tokens.GenerateRefreshToken();
        user.RefreshTokenExpiryTime =
            DateTime.UtcNow.AddDays(_settings.RefreshTokenExpirationDays);

        await _users.UpdateAsync(user.Id, user);

        return CreateResponse(user);
    }

    public async Task<TokenResponseDto?> RefreshAsync(RefreshTokenDto dto)
    {
        var principal = _tokens.GetPrincipalFromExpiredToken(dto.AccessToken);
        var userId = principal?.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (userId == null)
            return null;

        var user = await _users.GetByIdAsync(userId);

        if (user == null ||
            user.RefreshToken != dto.RefreshToken ||
            user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            return null;

        user.RefreshToken = _tokens.GenerateRefreshToken();
        user.RefreshTokenExpiryTime =
            DateTime.UtcNow.AddDays(_settings.RefreshTokenExpirationDays);

        await _users.UpdateAsync(user.Id, user);

        return CreateResponse(user);
    }

    private TokenResponseDto CreateResponse(AppUser user)
    {
        var accessExpiry = DateTime.UtcNow.AddMinutes(
            _settings.AccessTokenExpirationMinutes);

        var refreshExpiry = user.RefreshTokenExpiryTime!.Value;

        return new TokenResponseDto(
            _tokens.GenerateAccessToken(user),
            user.RefreshToken!,
            accessExpiry,
            refreshExpiry);
    }
}