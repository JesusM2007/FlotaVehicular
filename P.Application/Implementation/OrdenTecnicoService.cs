using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class OrdenTecnicoService : IOrdenTecnicoService
{
    private readonly IOrdenTecnicoRepository _repository;
    private readonly IMapper _mapper;

    public OrdenTecnicoService(IOrdenTecnicoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<OrdenTecnicoDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<OrdenTecnicoDto>>(response);
        return dto;
    }

    public async Task<OrdenTecnicoDto?> GetByIdAsync((int IdOrdenMantenimiento, int IdTecnico) id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<OrdenTecnicoDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenTecnicoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<OrdenTecnicoDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenTecnicoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<OrdenTecnicoDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<OrdenTecnicoDto>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByOrdenMantenimientoAsync(idOrdenMantenimiento, cancellationToken);
        var dto = _mapper.Map<List<OrdenTecnicoDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenTecnicoDto>> GetByTecnicoAsync(int idTecnico, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByTecnicoAsync(idTecnico, cancellationToken);
        var dto = _mapper.Map<List<OrdenTecnicoDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenTecnicoDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPriceAsync(price, cancellationToken);
        var dto = _mapper.Map<List<OrdenTecnicoDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenTecnicoDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetTop10PriceAsync(cancellationToken);
        var dto = _mapper.Map<List<OrdenTecnicoDto>>(response);
        return dto;
    }

    public Task<OrdenTecnico> AddAsync(OrdenTecnico entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(OrdenTecnico entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync((int IdOrdenMantenimiento, int IdTecnico) id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
