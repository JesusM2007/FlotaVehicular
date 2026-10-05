using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class HistorialEstadoActivoService : IHistorialEstadoActivoService
{
    private readonly IHistorialEstadoActivoRepository _repository;
    private readonly IMapper _mapper;

    public HistorialEstadoActivoService(IHistorialEstadoActivoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<HistorialEstadoActivoDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return dto;
    }

    public async Task<HistorialEstadoActivoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<HistorialEstadoActivoDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<HistorialEstadoActivoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<HistorialEstadoActivoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<HistorialEstadoActivoDto>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByObservacionAsync(observacion, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<HistorialEstadoActivoDto>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByActivoAsync(idActivo, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<HistorialEstadoActivoDto>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoAnteriorAsync(idEstadoAnterior, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<HistorialEstadoActivoDto>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoNuevoAsync(idEstadoNuevo, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<HistorialEstadoActivoDto>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByUsuarioAsync(idUsuario, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoActivoDto>>(response);
        return dto;
    }

    public Task<HistorialEstadoActivo> AddAsync(HistorialEstadoActivo entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(HistorialEstadoActivo entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
