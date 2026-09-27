using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RepuestosUtilizadosService : Service<RepuestosUtilizados, int>, IRepuestosUtilizadosService
{
    public RepuestosUtilizadosService(IRepuestosUtilizadosRepository repository) : base(repository)
    {
    }
}
