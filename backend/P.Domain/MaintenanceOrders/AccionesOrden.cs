namespace P.Domain.MaintenanceOrders;

/// <summary>Acciones que la API puede habilitar en el detalle de una orden.</summary>
public static class AccionesOrden
{
    public const string Diagnosticar = "Diagnosticar";
    public const string Aprobar = "Aprobar";
    public const string Rechazar = "Rechazar";
    public const string IniciarEjecucion = "Iniciar ejecución";
    public const string Reanudar = "Reanudar";
    public const string Completar = "Completar";
    public const string Cancelar = "Cancelar";

    internal const string EsperarRepuesto = "Esperar repuesto";
}
