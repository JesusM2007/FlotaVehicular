using P.Domain.DTO;
using P.Domain.DTO.PatternResult;

namespace P.Application.Interfaces;

public interface ICategoriaActivoService
{
    Task<Result<IReadOnlyList<CategoriaActivoListDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<CategoriaActivoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CategoriaActivoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CategoriaActivoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CategoriaActivoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    // --- Escrituras (rubros D2, D7, D8) ---
    Task<Result<CategoriaActivoDetailDto>> CrearAsync(CategoriaActivoCrearDto dto, CancellationToken cancellationToken = default);

    Task<Result<CategoriaActivoDetailDto>> ActualizarAsync(int id, CategoriaActivoActualizarDto dto, CancellationToken cancellationToken = default);

    Task<Result<int>> EliminarAsync(int id, CancellationToken cancellationToken = default);
}