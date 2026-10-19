namespace P.Domain.Exceptions;

public abstract class BusinessException(string message, string codigo) : Exception(message)
{
    public string Codigo { get; } = codigo;
}
