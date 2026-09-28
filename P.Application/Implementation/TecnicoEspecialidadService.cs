using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class TecnicoEspecialidadService : Service<TecnicoEspecialidad, (int IdTecnico, int IdEspecialidad)>, ITecnicoEspecialidadService
{
    private readonly ITecnicoEspecialidadRepository _repository;

    public TecnicoEspecialidadService(ITecnicoEspecialidadRepository repository) : base(repository)
    {
        _repository = repository;
    }

    public override async Task<IReadOnlyList<TecnicoEspecialidad>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}
