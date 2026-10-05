using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class TecnicoEspecialidadService : ITecnicoEspecialidadService
{
    private readonly ITecnicoEspecialidadRepository _repository;
    private readonly IMapper _mapper;

    public TecnicoEspecialidadService(ITecnicoEspecialidadRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TecnicoEspecialidadDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<TecnicoEspecialidadDto>>(response);
        return dto;
    }

    public async Task<TecnicoEspecialidadDto?> GetByIdAsync((int IdTecnico, int IdEspecialidad) id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<TecnicoEspecialidadDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<TecnicoEspecialidadDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<TecnicoEspecialidadDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<TecnicoEspecialidadDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<TecnicoEspecialidadDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<TecnicoEspecialidadDto>> FindByNivelCertificacionAsync(string nivelCertificacion, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNivelCertificacionAsync(nivelCertificacion, cancellationToken);
        var dto = _mapper.Map<List<TecnicoEspecialidadDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<TecnicoEspecialidadDto>> GetByTecnicoAsync(int idTecnico, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByTecnicoAsync(idTecnico, cancellationToken);
        var dto = _mapper.Map<List<TecnicoEspecialidadDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<TecnicoEspecialidadDto>> GetByEspecialidadAsync(int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEspecialidadAsync(idEspecialidad, cancellationToken);
        var dto = _mapper.Map<List<TecnicoEspecialidadDto>>(response);
        return dto;
    }

    public Task<TecnicoEspecialidad> AddAsync(TecnicoEspecialidad entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(TecnicoEspecialidad entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync((int IdTecnico, int IdEspecialidad) id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
