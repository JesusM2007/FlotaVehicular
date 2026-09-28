using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class OrdenTecnicoService : Service<OrdenTecnico, (int IdOrdenMantenimiento, int IdTecnico)>, IOrdenTecnicoService
{
    private readonly IOrdenTecnicoRepository _repository;

    public OrdenTecnicoService(IOrdenTecnicoRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<OrdenTecnico>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
