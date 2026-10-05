using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class HistorialEstadoOrdenService : IHistorialEstadoOrdenService
{
    private readonly IHistorialEstadoOrdenRepository _repository;
    private readonly IMapper _mapper;

    public HistorialEstadoOrdenService(IHistorialEstadoOrdenRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return dto;
    }

    public async Task<HistorialEstadoOrdenDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<HistorialEstadoOrdenDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<HistorialEstadoOrdenDto>> FindByObservacionAsync(string observacion, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByObservacionAsync(observacion, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByOrdenMantenimientoAsync(idOrdenMantenimiento, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetByEstadoAnteriorAsync(int idEstadoAnterior, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoAnteriorAsync(idEstadoAnterior, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetByEstadoNuevoAsync(int idEstadoNuevo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoNuevoAsync(idEstadoNuevo, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetByUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByUsuarioAsync(idUsuario, cancellationToken);
        var dto = _mapper.Map<List<HistorialEstadoOrdenDto>>(response);
        return dto;
    }

    public Task<HistorialEstadoOrden> AddAsync(HistorialEstadoOrden entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(HistorialEstadoOrden entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
