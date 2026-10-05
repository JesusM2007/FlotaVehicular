using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class DetalleRepuestoOrdenService : IDetalleRepuestoOrdenService
{
    private readonly IDetalleRepuestoOrdenRepository _repository;
    private readonly IMapper _mapper;

    public DetalleRepuestoOrdenService(IDetalleRepuestoOrdenRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<DetalleRepuestoOrdenDto>>(response);
        return dto;
    }

    public async Task<DetalleRepuestoOrdenDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<DetalleRepuestoOrdenDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<DetalleRepuestoOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<DetalleRepuestoOrdenDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetByRepuestosUtilizadosAsync(int idRepuestosUtilizados, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByRepuestosUtilizadosAsync(idRepuestosUtilizados, cancellationToken);
        var dto = _mapper.Map<List<DetalleRepuestoOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByRepuestoAsync(idRepuesto, cancellationToken);
        var dto = _mapper.Map<List<DetalleRepuestoOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPriceAsync(price, cancellationToken);
        var dto = _mapper.Map<List<DetalleRepuestoOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<DetalleRepuestoOrdenDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetTop10PriceAsync(cancellationToken);
        var dto = _mapper.Map<List<DetalleRepuestoOrdenDto>>(response);
        return dto;
    }

    public Task<DetalleRepuestoOrden> AddAsync(DetalleRepuestoOrden entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(DetalleRepuestoOrden entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
