using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RolService : Service<Rol, int>, IRolService
{
    private readonly IRolRepository _repository;

    public RolService(IRolRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<Rol>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
