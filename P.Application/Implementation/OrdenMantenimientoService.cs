using P.Domain.DTO.PatternResult;
using P.Application.Validation;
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

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<OrdenMantenimientoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<OrdenMantenimientoDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<OrdenMantenimientoDetailDto>(response);
        return Result<OrdenMantenimientoDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> FindByCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByCodigoAsync(codigo, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByActivoAsync(idActivo, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByTipoMantenimientoAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByTipoMantenimientoAsync(idTipoMantenimiento, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByEstadoOrdenAsync(int idEstadoOrden, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByEstadoOrdenAsync(idEstadoOrden, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByUsuarioSolicitanteAsync(int idUsuarioSolicitante, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByUsuarioSolicitanteAsync(idUsuarioSolicitante, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPriceAsync(price, cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetTop10PriceAsync(cancellationToken);
        var dto = _mapper.Map<List<OrdenMantenimientoListDto>>(response);
        return Result<IReadOnlyList<OrdenMantenimientoListDto>>.Success(dto);
    }

    public Task<OrdenMantenimiento> AddAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
