namespace P.Domain.Exceptions;

public sealed class ConflictException(string message)
    : BusinessException(message, "CONFLICTO");
