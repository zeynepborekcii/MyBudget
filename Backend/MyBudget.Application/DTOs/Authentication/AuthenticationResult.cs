namespace MyBudget.Application.DTOs.Authentication;

public record AuthenticationResult(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn
);
