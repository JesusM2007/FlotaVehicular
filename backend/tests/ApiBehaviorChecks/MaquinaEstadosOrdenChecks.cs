using P.Domain.Exceptions;
using P.Domain.MaintenanceOrders;

public static class MaquinaEstadosOrdenChecks
{
    public static void Run(Action<bool, string> check)
    {
        CheckActions(EstadosOrden.Solicitada, RolesOrden.CoordinadorTecnico,
            [AccionesOrden.Diagnosticar, AccionesOrden.Cancelar], check);
        CheckActions(EstadosOrden.Solicitada, RolesOrden.Administrador,
            [AccionesOrden.Cancelar], check);
        CheckActions(EstadosOrden.Diagnosticada, RolesOrden.Administrador,
            [AccionesOrden.Aprobar, AccionesOrden.Rechazar, AccionesOrden.Cancelar], check);
        CheckActions(EstadosOrden.Diagnosticada, RolesOrden.CoordinadorTecnico,
            [AccionesOrden.Cancelar], check);
        CheckActions(EstadosOrden.Aprobada, RolesOrden.CoordinadorTecnico,
            [AccionesOrden.IniciarEjecucion, AccionesOrden.Cancelar], check);
        CheckActions(EstadosOrden.EnEjecucion, RolesOrden.CoordinadorTecnico,
            [AccionesOrden.Completar, AccionesOrden.Cancelar], check);
        CheckActions(EstadosOrden.EnEsperaDeRepuesto, RolesOrden.CoordinadorTecnico,
            [AccionesOrden.Reanudar, AccionesOrden.Cancelar], check);

        foreach (var final in new[] { EstadosOrden.Completada, EstadosOrden.Rechazada, EstadosOrden.Cancelada })
            CheckActions(final, RolesOrden.Administrador, [], check);

        var automatic = MaquinaEstadosOrden.ObtenerTransicionAutomatica(
            EstadosOrden.EnEjecucion, EstadosOrden.EnEsperaDeRepuesto);
        check(automatic.Automatica, "La espera por repuesto no quedó marcada como transición automática.");

        check(Throws<TransicionOrdenInvalidaException>(() => MaquinaEstadosOrden.ObtenerTransicion(
                EstadosOrden.Solicitada, EstadosOrden.Completada, RolesOrden.CoordinadorTecnico)),
            "La máquina aceptó una transición no contemplada.");
        check(Throws<RolTransicionNoAutorizadoException>(() => MaquinaEstadosOrden.ObtenerTransicion(
                EstadosOrden.Diagnosticada, EstadosOrden.Aprobada, RolesOrden.CoordinadorTecnico)),
            "La máquina aceptó una transición para un rol no autorizado.");
    }

    private static void CheckActions(
        string estado,
        string rol,
        IReadOnlyList<string> expected,
        Action<bool, string> check)
    {
        var actual = MaquinaEstadosOrden.ObtenerAccionesDisponibles(estado, rol);
        check(actual.SequenceEqual(expected),
            $"Acciones incorrectas para {estado} y {rol}: {string.Join(", ", actual)}.");
    }

    private static bool Throws<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
            return false;
        }
        catch (TException)
        {
            return true;
        }
    }
}
