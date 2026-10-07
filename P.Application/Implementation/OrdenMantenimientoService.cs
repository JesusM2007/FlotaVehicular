using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class OrdenMantenimientoService : IOrdenMantenimientoService
{
    private readonly IOrdenMantenimientoRepository _repository;
    private readonly IMapper _mapper;

    public OrdenMantenimientoService(IOrdenMantenimientoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<OrdenMantenimientoListDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return dto;
    }

    public async Task<OrdenMantenimientoDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<OrdenMantenimientoDetailDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenMantenimientoListDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenMantenimientoListDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<OrdenMantenimientoListDto>> FindByCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByCodigoAsync(codigo, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenMantenimientoListDto>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByActivoAsync(idActivo, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenMantenimientoListDto>> GetByTipoMantenimientoAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByTipoMantenimientoAsync(idTipoMantenimiento, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenMantenimientoListDto>> GetByEstadoOrdenAsync(int idEstadoOrden, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoOrdenAsync(idEstadoOrden, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenMantenimientoListDto>> GetByUsuarioSolicitanteAsync(int idUsuarioSolicitante, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByUsuarioSolicitanteAsync(idUsuarioSolicitante, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenMantenimientoListDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPriceAsync(price, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<OrdenMantenimientoListDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetTop10PriceAsync(cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return dto;
    }

    public Task<OrdenMantenimiento> AddAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
