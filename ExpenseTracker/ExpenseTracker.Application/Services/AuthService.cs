using AutoMapper;
using ExpenseTracker.Application.DTOs.Auth;
using ExpenseTracker.Application.Exceptions;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Interfaces.Services;
using ExpenseTracker.Domain.Entities;
using Microsoft.Extensions.Options;
using ExpenseTracker.Application.Common;

namespace ExpenseTracker.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IPasswordHasher passwordHasher;
    private readonly IJwtService jwtService;
    private readonly JwtSettings jwtSettings;

    public AuthService(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtService jwtService,
        IOptions<JwtSettings> jwtSettings)
    {
        this.unitOfWork = unitOfWork;
        this.passwordHasher = passwordHasher;
        this.jwtService = jwtService;
        this.jwtSettings = jwtSettings.Value;
    }

    public async Task<TokenResponseDto> RegisterAsync(RegisterDto dto)
    {
        if (await unitOfWork.Users.EmailExistsAsync(dto.Email))
            throw new BadRequestException("Bu email artıq istifadə olunur.");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = passwordHasher.Hash(dto.Password)
        };

        await unitOfWork.Users.AddAsync(user);
        await unitOfWork.SaveChangesAsync();

        return await GenerateTokensAsync(user);
    }

    public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await unitOfWork.Users.GetByEmailAsync(dto.Email);

        if (user is null || !passwordHasher.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Email və ya parol yanlışdır.");

        return await GenerateTokensAsync(user);
    }

    public async Task<TokenResponseDto> RefreshTokenAsync(string refreshToken)
    {
        var existingToken = await unitOfWork.RefreshTokens.GetByTokenAsync(refreshToken);

        if (existingToken is null || !existingToken.IsActive)
            throw new UnauthorizedAccessException("Refresh token etibarsızdır və ya vaxtı bitib.");

        existingToken.IsRevoked = true;
        unitOfWork.RefreshTokens.Update(existingToken);

        var tokens = await GenerateTokensAsync(existingToken.User);
        await unitOfWork.SaveChangesAsync();

        return tokens;
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var existingToken = await unitOfWork.RefreshTokens.GetByTokenAsync(refreshToken);
        if (existingToken is null) return;

        existingToken.IsRevoked = true;
        unitOfWork.RefreshTokens.Update(existingToken);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<TokenResponseDto> GenerateTokensAsync(User user)
    {
        var accessToken = jwtService.GenerateAccessToken(user);
        var refreshTokenValue = jwtService.GenerateRefreshToken();

        var refreshToken = new RefreshToken
        {
            Token = refreshTokenValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(jwtSettings.RefreshTokenExpirationDays)
        };

        await unitOfWork.RefreshTokens.AddAsync(refreshToken);
        await unitOfWork.SaveChangesAsync();

        return new TokenResponseDto(accessToken, refreshTokenValue);
    }
}