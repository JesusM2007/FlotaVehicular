using Microsoft.Extensions.Logging;
using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Application.Interfaces.Repositories;

namespace P.Application.Implementation;

public class ProveedorService : IProveedorService
{
    private readonly IProveedorRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<ProveedorService> _logger;

    public ProveedorService(IProveedorRepository repository, IMapper mapper, ILogger<ProveedorService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyList<ProveedorListDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<ProveedorListDto>>(response);
        return Result<IReadOnlyList<ProveedorListDto>>.Success(dto);
    }

    public async Task<Result<ProveedorDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<ProveedorDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<ProveedorDetailDto>(response);
        return Result<ProveedorDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ProveedorListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<ProveedorListDto>>(response);
        return Result<IReadOnlyList<ProveedorListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ProveedorListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<ProveedorListDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<ProveedorListDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<ProveedorListDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<ProveedorListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<ProveedorListDto>>(response);
        return Result<IReadOnlyList<ProveedorListDto>>.Success(dto);
    }

    public async Task<Result<ProveedorDetailDto>> AddAsync(ProveedorCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = Normalizar(dto);
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<ProveedorDetailDto>.Failure(400, "Bad Request", "Revise los datos del proveedor.", "VALIDACION", errors);
        var entity = _mapper.Map<Proveedor>(dto);
        await _repository.AddAsync(entity, cancellationToken);
        _logger.LogInformation("Proveedor {IdProveedor} creado: {Nombre}", entity.IdProveedor, entity.Nombre);
        return Result<ProveedorDetailDto>.Success(_mapper.Map<ProveedorDetailDto>(entity), 201, "Created", "Proveedor registrado.");
    }

    public async Task<Result<ProveedorDetailDto>> UpdateAsync(int id, ProveedorCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = Normalizar(dto);
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<ProveedorDetailDto>.Failure(400, "Bad Request", "Revise los datos del proveedor.", "VALIDACION", errors);
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<ProveedorDetailDto>.Failure(404, "Not Found", "No se encontró el proveedor.", "NO_ENCONTRADO");
        var entity = _mapper.Map<Proveedor>(dto);
        entity.IdProveedor = id;
        if (!await _repository.UpdateAsync(entity, cancellationToken))
            return Result<ProveedorDetailDto>.Failure(404, "Not Found", "No se encontró el proveedor.", "NO_ENCONTRADO");
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<int>.Failure(404, "Not Found", "No se encontró el proveedor.", "NO_ENCONTRADO");
        if (!await _repository.DeleteAsync(id, cancellationToken))
            return Result<int>.Failure(404, "Not Found", "No se encontró el proveedor.", "NO_ENCONTRADO");
        return Result<int>.Success(id, 200, "OK", "Proveedor eliminado.");
    }

    private static ProveedorCreateDto Normalizar(ProveedorCreateDto dto) => dto with
    {
        Nombre = dto.Nombre?.Trim() ?? "", Contacto = dto.Contacto?.Trim() ?? "",
        Telefono = dto.Telefono?.Trim() ?? "", Correo = dto.Correo?.Trim() ?? "",
        Direccion = dto.Direccion?.Trim() ?? "", CondicionesGenerales = dto.CondicionesGenerales?.Trim() ?? ""
    };
}
