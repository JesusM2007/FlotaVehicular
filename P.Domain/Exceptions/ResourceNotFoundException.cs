namespace P.Domain.Exceptions;

public sealed class ResourceNotFoundException(string message)
    : BusinessException(message, "NO_ENCONTRADO");
