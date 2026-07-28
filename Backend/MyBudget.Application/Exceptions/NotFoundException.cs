namespace MyBudget.Application.Exceptions;

/// <summary>
/// İlgili kayıt veritabanında bulunamadığında fırlatılır.
/// Middleware bu hatayı yakalayarak HTTP 404 (Not Found) döner.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }

    public NotFoundException(string name, object key)
        : base($"'{name}' varlığı ({key}) bulunamadı.")
    {
    }
}
