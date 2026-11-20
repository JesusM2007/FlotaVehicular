namespace P.Domain.Exceptions;

public sealed class BusinessValidationException(string message, IReadOnlyDictionary<string, string[]>? errores = null)
    : BusinessException(message, "VALIDACION")
{
    public IReadOnlyDictionary<string, string[]>? Errores { get; } = errores;
}
