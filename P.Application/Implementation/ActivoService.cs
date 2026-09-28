using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class ActivoService : Service<Activo, int>, IActivoService
{
    private readonly IActivoRepository _repository;

    public ActivoService(IActivoRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<Activo>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }

    public override async Task<Activo?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _repository.GetByIdAsync(id, cancellationToken);
    }
}
