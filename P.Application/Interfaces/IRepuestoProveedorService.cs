using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IRepuestoProveedorService : IService<RepuestoProveedor, (int IdRepuesto, int IdProveedor)>
{
}
