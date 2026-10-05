using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RepuestosUtilizadosService : IRepuestosUtilizadosService
{
    private readonly IRepuestosUtilizadosRepository _repository;
    private readonly IMapper _mapper;

    public RepuestosUtilizadosService(IRepuestosUtilizadosRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<RepuestosUtilizadosDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<RepuestosUtilizadosDto>>(response);
        return dto;
    }

    public async Task<RepuestosUtilizadosDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<RepuestosUtilizadosDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestosUtilizadosDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<RepuestosUtilizadosDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestosUtilizadosDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<RepuestosUtilizadosDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<RepuestosUtilizadosDto>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByOrdenMantenimientoAsync(idOrdenMantenimiento, cancellationToken);
        var dto = _mapper.Map<List<RepuestosUtilizadosDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestosUtilizadosDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPriceAsync(price, cancellationToken);
        var dto = _mapper.Map<List<RepuestosUtilizadosDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestosUtilizadosDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetTop10PriceAsync(cancellationToken);
        var dto = _mapper.Map<List<RepuestosUtilizadosDto>>(response);
        return dto;
    }

    public Task<RepuestosUtilizados> AddAsync(RepuestosUtilizados entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(RepuestosUtilizados entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
