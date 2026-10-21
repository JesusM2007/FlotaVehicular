using P.Domain.DTO.PatternResult;
using P.Application.Validation;
using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class ProveedorService : IProveedorService
{
    private readonly IProveedorRepository _repository;
    private readonly IMapper _mapper;

    public ProveedorService(IProveedorRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<ProveedorDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<ProveedorDto>>(response);
        return Result<IReadOnlyList<ProveedorDto>>.Success(dto);
    }

    public async Task<Result<ProveedorDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<ProveedorDetailDto>.Failure(404, "Not Found", "No se encontró el registro solicitado.", "NO_ENCONTRADO");

        var dto = _mapper.Map<ProveedorDetailDto>(response);
        return Result<ProveedorDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ProveedorDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<ProveedorDto>>(response);
        return Result<IReadOnlyList<ProveedorDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ProveedorDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<ProveedorDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<ProveedorDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<ProveedorDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<ProveedorDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<ProveedorDto>>(response);
        return Result<IReadOnlyList<ProveedorDto>>.Success(dto);
    }

    public async Task<Result<ProveedorDetailDto>> AddAsync(ProveedorCreateDto dto, CancellationToken cancellationToken = default)
    {
        dto = dto with { Nombre = dto.Nombre?.Trim() ?? "", Contacto = dto.Contacto?.Trim() ?? "", Telefono = dto.Telefono?.Trim() ?? "", Correo = dto.Correo?.Trim() ?? "", Direccion = dto.Direccion?.Trim() ?? "", CondicionesGenerales = dto.CondicionesGenerales?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<ProveedorDetailDto>.Failure(400, "Bad Request", "Revise los datos del proveedor.", "VALIDACION", errors);

        var entity = _mapper.Map<Proveedor>(dto);
        await _repository.AddAsync(entity, cancellationToken);
        var saved = await _repository.GetByIdAsync(entity.IdProveedor, cancellationToken);
        var data = _mapper.Map<ProveedorDetailDto>(saved!);
        return Result<ProveedorDetailDto>.Success(data, 201, "Created", "Registro creado.");
    }

    public async Task<Result<ProveedorDetailDto>> UpdateAsync(int id, ProveedorUpdateDto dto, CancellationToken cancellationToken = default)
    {
        dto = dto with { Nombre = dto.Nombre?.Trim() ?? "", Contacto = dto.Contacto?.Trim() ?? "", Telefono = dto.Telefono?.Trim() ?? "", Correo = dto.Correo?.Trim() ?? "", Direccion = dto.Direccion?.Trim() ?? "", CondicionesGenerales = dto.CondicionesGenerales?.Trim() ?? "" };
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<ProveedorDetailDto>.Failure(400, "Bad Request", "Revise los datos del proveedor.", "VALIDACION", errors);
        if (await _repository.GetByIdAsync(id, cancellationToken) is null)
            return Result<ProveedorDetailDto>.Failure(404, "Not Found", "No se encontró el proveedor.", "NO_ENCONTRADO");

        var entity = _mapper.Map<Proveedor>(dto);
        entity.IdProveedor = id;
        if (!await _repository.UpdateAsync(entity, cancellationToken))
            return Result<ProveedorDetailDto>.Failure(404, "Not Found", "No se encontró el proveedor.", "NO_ENCONTRADO");
        var saved = await _repository.GetByIdAsync(entity.IdProveedor, cancellationToken);
        var data = _mapper.Map<ProveedorDetailDto>(saved!);
        return Result<ProveedorDetailDto>.Success(data, 200, "OK", "Registro actualizado.");
    }

}
