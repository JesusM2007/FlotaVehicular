using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class TipoMantenimientoService : ITipoMantenimientoService
{
    private readonly ITipoMantenimientoRepository _repository;
    private readonly IMapper _mapper;

    public TipoMantenimientoService(ITipoMantenimientoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TipoMantenimientoDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<TipoMantenimientoDto>>(response);
        return dto;
    }

    public async Task<TipoMantenimientoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<TipoMantenimientoDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<TipoMantenimientoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<TipoMantenimientoDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<TipoMantenimientoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<TipoMantenimientoDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<TipoMantenimientoDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<TipoMantenimientoDto>>(response);
        return dto;
    }

    public Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => _repository.ExistsByDescriptionAsync(description, cancellationToken);

    public async Task<IReadOnlyList<TipoMantenimientoDto>> GetByEspecialidadRequeridaAsync(int idEspecialidadRequerida, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEspecialidadRequeridaAsync(idEspecialidadRequerida, cancellationToken);
        var dto = _mapper.Map<List<TipoMantenimientoDto>>(response);
        return dto;
    }

    public Task<TipoMantenimiento> AddAsync(TipoMantenimiento entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(TipoMantenimiento entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
