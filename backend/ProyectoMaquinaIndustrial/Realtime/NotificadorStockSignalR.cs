using Microsoft.AspNetCore.SignalR;
using P.Application.Interfaces;
using P.Domain.DTO;

namespace ProyectoMaquinaIndustrial.Realtime;

public sealed class NotificadorStockSignalR(IHubContext<StockHub> hub, ILogger<NotificadorStockSignalR> logger)
    : INotificadorStock
{
    public async Task PublicarAsync(CambioStock cambio)
    {
        // El cambio de inventario ya está confirmado, incluso si se cerró la petición HTTP.
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        try
        {
            await hub.Clients.All.SendAsync("StockBajo", new
            {
                cambio.IdRepuesto, cambio.Codigo, cambio.Nombre, cambio.Anterior, cambio.Actual, cambio.Minimo
            }, timeout.Token);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "No se pudo enviar el aviso de stock bajo del repuesto {IdRepuesto}", cambio.IdRepuesto);
        }
    }
}
