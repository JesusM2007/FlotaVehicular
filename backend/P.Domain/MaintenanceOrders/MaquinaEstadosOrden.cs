using P.Domain.Exceptions;

namespace P.Domain.MaintenanceOrders;

/// <summary>
/// Fuente única de las transiciones de la orden. No ejecuta persistencia ni efectos
/// automáticos; esos casos de uso corresponden a Application.
/// </summary>
public static class MaquinaEstadosOrden
{
    private static readonly IReadOnlyList<TransicionOrden> Transiciones =
    [
        Usuario(EstadosOrden.Solicitada, EstadosOrden.Diagnosticada, AccionesOrden.Diagnosticar,
            RolesOrden.CoordinadorTecnico),
        Usuario(EstadosOrden.Solicitada, EstadosOrden.Cancelada, AccionesOrden.Cancelar,
            RolesOrden.Administrador, RolesOrden.CoordinadorTecnico),
        Usuario(EstadosOrden.Diagnosticada, EstadosOrden.Aprobada, AccionesOrden.Aprobar,
            RolesOrden.Administrador),
        Usuario(EstadosOrden.Diagnosticada, EstadosOrden.Rechazada, AccionesOrden.Rechazar,
            RolesOrden.Administrador),
        Usuario(EstadosOrden.Diagnosticada, EstadosOrden.Cancelada, AccionesOrden.Cancelar,
            RolesOrden.Administrador, RolesOrden.CoordinadorTecnico),
        Usuario(EstadosOrden.Aprobada, EstadosOrden.EnEjecucion, AccionesOrden.IniciarEjecucion,
            RolesOrden.CoordinadorTecnico),
        Usuario(EstadosOrden.Aprobada, EstadosOrden.Cancelada, AccionesOrden.Cancelar,
            RolesOrden.Administrador, RolesOrden.CoordinadorTecnico),
        Sistema(EstadosOrden.EnEjecucion, EstadosOrden.EnEsperaDeRepuesto, AccionesOrden.EsperarRepuesto),
        Usuario(EstadosOrden.EnEsperaDeRepuesto, EstadosOrden.EnEjecucion, AccionesOrden.Reanudar,
            RolesOrden.CoordinadorTecnico),
        Usuario(EstadosOrden.EnEjecucion, EstadosOrden.Completada, AccionesOrden.Completar,
            RolesOrden.CoordinadorTecnico),
        Usuario(EstadosOrden.EnEjecucion, EstadosOrden.Cancelada, AccionesOrden.Cancelar,
            RolesOrden.Administrador, RolesOrden.CoordinadorTecnico),
        Usuario(EstadosOrden.EnEsperaDeRepuesto, EstadosOrden.Cancelada, AccionesOrden.Cancelar,
            RolesOrden.Administrador, RolesOrden.CoordinadorTecnico)
    ];

    public static IReadOnlyList<string> ObtenerAccionesDisponibles(string estadoActual, string rol)
        => Transiciones
            .Where(transicion => !transicion.Automatica
                && transicion.EstadoOrigen == estadoActual
                && transicion.RolesAutorizados.Contains(rol))
            .Select(transicion => transicion.Accion)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

    public static TransicionOrden ObtenerTransicion(string estadoActual, string estadoDestino, string rol)
    {
        var transicion = Transiciones.SingleOrDefault(item => !item.Automatica
            && item.EstadoOrigen == estadoActual
            && item.EstadoDestino == estadoDestino);

        if (transicion is null)
            throw new TransicionOrdenInvalidaException(estadoActual, estadoDestino);

        if (!transicion.RolesAutorizados.Contains(rol))
            throw new RolTransicionNoAutorizadoException(rol, estadoActual, estadoDestino);

        return transicion;
    }

    public static TransicionOrden ObtenerTransicionAutomatica(string estadoActual, string estadoDestino)
        => Transiciones.SingleOrDefault(item => item.Automatica
                && item.EstadoOrigen == estadoActual
                && item.EstadoDestino == estadoDestino)
            ?? throw new TransicionOrdenInvalidaException(estadoActual, estadoDestino);

    private static TransicionOrden Usuario(string origen, string destino, string accion, params string[] roles)
        => new(origen, destino, accion, new HashSet<string>(roles, StringComparer.Ordinal));

    private static TransicionOrden Sistema(string origen, string destino, string accion)
        => new(origen, destino, accion, new HashSet<string>(StringComparer.Ordinal), true);
}
