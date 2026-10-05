using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class RepuestoPendienteOrdenService : IRepuestoPendienteOrdenService
{
    private readonly IRepuestoPendienteOrdenRepository _repository;
    private readonly IMapper _mapper;

    public RepuestoPendienteOrdenService(IRepuestoPendienteOrdenRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<RepuestoPendienteOrdenDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<RepuestoPendienteOrdenDto>>(response);
        return dto;
    }

    public async Task<RepuestoPendienteOrdenDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<RepuestoPendienteOrdenDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestoPendienteOrdenDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<RepuestoPendienteOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestoPendienteOrdenDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<RepuestoPendienteOrdenDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<RepuestoPendienteOrdenDto>> FindByEstadoAsync(string estado, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByEstadoAsync(estado, cancellationToken);
        var dto = _mapper.Map<List<RepuestoPendienteOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestoPendienteOrdenDto>> GetByOrdenMantenimientoAsync(int idOrdenMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByOrdenMantenimientoAsync(idOrdenMantenimiento, cancellationToken);
        var dto = _mapper.Map<List<RepuestoPendienteOrdenDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<RepuestoPendienteOrdenDto>> GetByRepuestoAsync(int idRepuesto, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByRepuestoAsync(idRepuesto, cancellationToken);
        var dto = _mapper.Map<List<RepuestoPendienteOrdenDto>>(response);
        return dto;
    }

    public Task<RepuestoPendienteOrden> AddAsync(RepuestoPendienteOrden entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(RepuestoPendienteOrden entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
