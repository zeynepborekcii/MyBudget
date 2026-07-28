namespace MyBudget.Application.Exceptions;

/// <summary>
/// İş kuralı veya mantıksal bir ihlal olduğunda fırlatılır (Örn: Bütçe aşıldı).
/// Middleware bu hatayı yakalayarak HTTP 400 (Bad Request) döner.
/// </summary>
public class BadRequestException : Exception
{
    public BadRequestException(string message)
        : base(message)
    {
    }
}
