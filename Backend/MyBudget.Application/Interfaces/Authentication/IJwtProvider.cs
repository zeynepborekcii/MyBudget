using MyBudget.Domain.Entities;

namespace MyBudget.Application.Interfaces.Authentication;

public interface IJwtProvider
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
}
