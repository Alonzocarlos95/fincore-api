namespace FinCore.Application.Exceptions;

public class ValidationException : AppException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(string message) : base(message)
    {
        Errors = new Dictionary<string, string[]>
        {
            { "general", new[] { message } }
        };
    }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("Se encontraron errores de validación.")
    {
        Errors = new Dictionary<string, string[]>(errors);
    }
}
