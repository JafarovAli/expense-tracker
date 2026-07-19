namespace ExpenseTracker.Application.DTOs.Auth;

public record RegisterDto(string FullName, string Email, string Password);
public record LoginDto(string Email, string Password);
public record TokenResponseDto(string AccessToken, string RefreshToken);
public record RefreshTokenRequestDto(string RefreshToken);
