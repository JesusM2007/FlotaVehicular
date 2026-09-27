using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IOrdenTecnicoService : IService<OrdenTecnico, (int IdOrdenMantenimiento, int IdTecnico)>
{
}
