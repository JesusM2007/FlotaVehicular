using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ProyectoMaquinaIndustrial.Realtime;

[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
public sealed class StockHub : Hub
{
    public const string Ruta = "/hubs/stock";
}
