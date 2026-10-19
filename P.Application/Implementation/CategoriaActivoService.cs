using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using P.Application.Interfaces;
using P.Application.Validation;
using P.Domain.DTO;
using P.Domain.DTO.PatternResult;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class CategoriaActivoService : ICategoriaActivoService
{
    private readonly ICategoriaActivoRepository _repository;
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public CategoriaActivoService(ICategoriaActivoRepository repository, AppDbContext context, IMapper mapper)
    {
        _repository = repository;
        _context = context;
        _mapper = mapper;
    }

    // =====================================================================
    // LECTURAS
    // =====================================================================
    public async Task<Result<IReadOnlyList<CategoriaActivoListDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<CategoriaActivoListDto>>(response);
        return Result<IReadOnlyList<CategoriaActivoListDto>>.Success(dto);
    }

    public async Task<Result<CategoriaActivoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return Result<CategoriaActivoDetailDto>.Failure(404, "Not Found", "No se encontró la categoría.", "NO_ENCONTRADO");

        var dto = _mapper.Map<CategoriaActivoDetailDto>(response);
        return Result<CategoriaActivoDetailDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<CategoriaActivoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<CategoriaActivoListDto>>(response);
        return Result<IReadOnlyList<CategoriaActivoListDto>>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<CategoriaActivoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(new PaginationDto { PageNumber = pageNumber, PageSize = pageSize });
        if (errors.Count > 0)
            return Result<IReadOnlyList<CategoriaActivoListDto>>.Failure(400, "Bad Request", "La paginación no es válida.", "VALIDACION", errors);

        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<CategoriaActivoListDto>>(response);
        var totalRecords = await _repository.CountAsync(cancellationToken);
        return Result<IReadOnlyList<CategoriaActivoListDto>>.Paged(dto, pageNumber, pageSize, totalRecords);
    }

    public async Task<Result<int>> CountAsync(CancellationToken cancellationToken = default)
        => Result<int>.Success(await _repository.CountAsync(cancellationToken));

    public async Task<Result<IReadOnlyList<CategoriaActivoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<CategoriaActivoListDto>>(response);
        return Result<IReadOnlyList<CategoriaActivoListDto>>.Success(dto);
    }

    public async Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default)
    {
        var response = await _repository.ExistsByDescriptionAsync(description, cancellationToken);
        return Result<bool>.Success(response);
    }

    // =====================================================================
    // ESCRITURAS (rubros D2, D7, D8)
    // =====================================================================
    public async Task<Result<CategoriaActivoDetailDto>> CrearAsync(CategoriaActivoCrearDto dto, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<CategoriaActivoDetailDto>.Failure(400, "Bad Request", "La solicitud no cumple las validaciones.", "VALIDACION", errors);

        if (await _repository.NombreExisteAsync(dto.Nombre, excluirId: null, cancellationToken))
            return Result<CategoriaActivoDetailDto>.Failure(409, "Conflict", $"La categoría '{dto.Nombre}' ya existe.", "NOMBRE_DUPLICADO");

        var entity = _mapper.Map<CategoriaActivo>(dto);
        await _repository.AddAsync(entity, cancellationToken);

        var created = await _repository.GetByIdAsync(entity.IdCategoriaActivo, cancellationToken);
        var data = _mapper.Map<CategoriaActivoDetailDto>(created!);
        return Result<CategoriaActivoDetailDto>.Success(data, 201, "Created", "Categoría registrada.");
    }

    public async Task<Result<CategoriaActivoDetailDto>> ActualizarAsync(int id, CategoriaActivoActualizarDto dto, CancellationToken cancellationToken = default)
    {
        var errors = DtoValidator.Validate(dto);
        if (errors.Count > 0)
            return Result<CategoriaActivoDetailDto>.Failure(400, "Bad Request", "La solicitud no cumple las validaciones.", "VALIDACION", errors);

        // Usar GetForUpdateAsync (sin AsNoTracking) para que el ChangeTracker
        // detecte los cambios mapeados sobre la entidad.
        var entity = await _repository.GetForUpdateAsync(id, cancellationToken);
        if (entity is null)
            return Result<CategoriaActivoDetailDto>.Failure(404, "Not Found", "No se encontró la categoría.", "NO_ENCONTRADO");

        if (await _repository.NombreExisteAsync(dto.Nombre, id, cancellationToken))
            return Result<CategoriaActivoDetailDto>.Failure(409, "Conflict", $"La categoría '{dto.Nombre}' ya existe.", "NOMBRE_DUPLICADO");

        // Actualización manual para asegurar que los cambios se detecten
        entity.Nombre = dto.Nombre;
        entity.Descripcion = dto.Descripcion;
        entity.IntervaloMantenimientoHoras = dto.IntervaloMantenimientoHoras;
        entity.MargenAvisoHoras = dto.MargenAvisoHoras;

        await _context.SaveChangesAsync(cancellationToken);

        var updated = await _repository.GetByIdAsync(id, cancellationToken);
        var data = _mapper.Map<CategoriaActivoDetailDto>(updated!);
        return Result<CategoriaActivoDetailDto>.Success(data, 200, "OK", "Categoría actualizada.");
    }

    public async Task<Result<int>> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            var existe = await _repository.GetByIdAsync(id, cancellationToken);
            if (existe is null)
                return Result<int>.Failure(404, "Not Found", "No se encontró la categoría.", "NO_ENCONTRADO");
            return Result<int>.Failure(409, "Conflict", "No se puede eliminar: la categoría tiene activos asociados.", "TIENE_ACTIVOS");
        }
        return Result<int>.Success(id, 200, "OK", "Categoría eliminada.");
    }
}