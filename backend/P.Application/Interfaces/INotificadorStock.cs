using P.Domain.DTO;

namespace P.Application.Interfaces;

public interface INotificadorStock
{
    Task PublicarAsync(CambioStock cambio);
}
