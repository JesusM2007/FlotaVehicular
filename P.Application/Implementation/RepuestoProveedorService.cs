using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RepuestoProveedorService : IRepuestoProveedorService
{
    private readonly IRepuestoProveedorRepository _repository;
    private readonly IMapper _mapper;

    public RepuestoProveedorService(IRepuestoProveedorRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<RepuestoProveedorDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<RepuestoProveedorDto>>(response);
        return dto;
    }

    public async Task<RepuestoProveedorDto?> GetByIdAsync((int IdRepuesto, int IdProveedor) id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<RepuestoProveedorDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestoProveedorDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<RepuestoProveedorDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestoProveedorDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<RepuestoProveedorDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<RepuestoProveedorDto>> FindByDescripcionAsync(string descripcion, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByDescripcionAsync(descripcion, cancellationToken);
        var dto = _mapper.Map<List<RepuestoProveedorDto>>(response);
        return dto;
    }

    public Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
        => _repository.ExistsByDescriptionAsync(description, cancellationToken);

    public async Task<IReadOnlyList<RepuestoProveedorDto>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByRepuestoAsync(idRepuesto, cancellationToken);
        var dto = _mapper.Map<List<RepuestoProveedorDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestoProveedorDto>> GetByProveedorAsync(int idProveedor, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByProveedorAsync(idProveedor, cancellationToken);
        var dto = _mapper.Map<List<RepuestoProveedorDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestoProveedorDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPriceAsync(price, cancellationToken);
        var dto = _mapper.Map<List<RepuestoProveedorDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestoProveedorDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetTop10PriceAsync(cancellationToken);
        var dto = _mapper.Map<List<RepuestoProveedorDto>>(response);
        return dto;
    }

    public Task<RepuestoProveedor> AddAsync(RepuestoProveedor entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(RepuestoProveedor entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync((int IdRepuesto, int IdProveedor) id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
