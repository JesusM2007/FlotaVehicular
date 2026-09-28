using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class LecturaUsoActivoService : Service<LecturaUsoActivo, int>, ILecturaUsoActivoService
{
    private readonly ILecturaUsoActivoRepository _repository;

    public LecturaUsoActivoService(ILecturaUsoActivoRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<LecturaUsoActivo>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
