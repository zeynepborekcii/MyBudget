namespace MyBudget.Application.Exceptions;

/// <summary>
/// FluentValidation'dan dönen kural ihlallerini sarmalar.
/// Middleware bu hatayı yakalar, HTTP 400 döner ve 'errors' objesi ile liste halinde hataları iletir.
/// </summary>
public class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException()
        : base("Bir veya daha fazla validasyon hatası oluştu.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IDictionary<string, string[]> errors)
        : this()
    {
        Errors = errors;
    }
}
