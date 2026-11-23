namespace P.Domain.Exceptions;

public sealed class RolTransicionNoAutorizadoException(string rol, string estadoActual, string estadoDestino)
    : BusinessException(
        $"El rol {rol} no puede cambiar una orden de {estadoActual} a {estadoDestino}.",
        "ROL_TRANSICION_NO_AUTORIZADO");
