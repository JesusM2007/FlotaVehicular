namespace ProyectoMaquinaIndustrial;

/// <summary>Nombres de las policies de autorización de la flota vehicular.</summary>
public static class AuthorizationPolicies
{
    public const string AdminOnly = "AdminOnly";
    public const string FleetManagers = "FleetManagers";
    public const string OrderRequesters = "OrderRequesters";
}
