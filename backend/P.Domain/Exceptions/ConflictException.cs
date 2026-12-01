namespace P.Domain.Exceptions;

public sealed class ConflictException(string message, string codigo = "CONFLICTO")
    : BusinessException(message, codigo);
