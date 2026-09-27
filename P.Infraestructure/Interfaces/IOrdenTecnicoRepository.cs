using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public interface IOrdenTecnicoRepository : IRepository<OrdenTecnico, (int IdOrdenMantenimiento, int IdTecnico)>
{
}
