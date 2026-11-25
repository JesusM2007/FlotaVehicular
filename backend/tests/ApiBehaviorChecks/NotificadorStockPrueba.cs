using System.Collections.Concurrent;
using P.Application.Interfaces;
using P.Domain.DTO;

public sealed class NotificadorStockPrueba : INotificadorStock
{
    public ConcurrentQueue<CambioStock> Alertas { get; } = new();

    public Task PublicarAsync(CambioStock cambio)
    {
        Alertas.Enqueue(cambio);
        return Task.CompletedTask;
    }
}
