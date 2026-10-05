using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class EstadoOrdenService : IEstadoOrdenService
{
    private readonly IEstadoOrdenRepository _repository;
    private readonly IMapper _mapper;

    public EstadoOrdenService(IEstadoOrdenRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<EstadoOrdenDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<EstadoOrdenDto>>(response);
        return dto;
    }

    public async Task<EstadoOrdenDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<EstadoOrdenDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<EstadoOrdenDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<EstadoOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<EstadoOrdenDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<EstadoOrdenDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<EstadoOrdenDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<EstadoOrdenDto>>(response);
        return dto;
    }

    public Task<EstadoOrden> AddAsync(EstadoOrden entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(EstadoOrden entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
