using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Interfaces.Services;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
}