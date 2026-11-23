namespace P.Domain.MaintenanceOrders;

/// <summary>Nombres estables de los estados del ciclo de vida de una orden.</summary>
public static class EstadosOrden
{
    public const string Solicitada = "Solicitada";
    public const string Diagnosticada = "Diagnosticada";
    public const string Aprobada = "Aprobada";
    public const string EnEjecucion = "En Ejecución";
    public const string EnEsperaDeRepuesto = "En Espera de Repuesto";
    public const string Completada = "Completada";
    public const string Rechazada = "Rechazada";
    public const string Cancelada = "Cancelada";
}
