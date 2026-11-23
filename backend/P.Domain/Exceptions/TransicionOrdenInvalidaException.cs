namespace P.Domain.Exceptions;

public sealed class TransicionOrdenInvalidaException(string estadoActual, string estadoDestino)
    : BusinessException(
        $"No se permite cambiar una orden de {estadoActual} a {estadoDestino}.",
        "TRANSICION_INVALIDA");
