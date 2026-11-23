namespace P.Domain.MaintenanceOrders;

/// <summary>Una transición permitida por la matriz del ciclo de mantenimiento.</summary>
public sealed record TransicionOrden(
    string EstadoOrigen,
    string EstadoDestino,
    string Accion,
    IReadOnlySet<string> RolesAutorizados,
    bool Automatica = false);
