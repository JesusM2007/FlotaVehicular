using P.Domain.DTO.PatternResult;
using P.Domain.DTO;

namespace P.Application.Interfaces;

public interface IActivoService
{
    Task<Result<IReadOnlyList<ActivoListDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<ActivoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetByCategoriaActivoAsync(int idCategoriaActivo, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetByEstadoActivoAsync(int idEstadoActivo, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    /// <summary>Registra un activo. 400 por formato, 404 si la categoria no existe, 409 si el codigo ya existe.</summary>
    Task<Result<ActivoDetailDto>> CrearAsync(ActivoGuardarDto activo, CancellationToken cancellationToken = default);

    /// <summary>Actualiza un activo vigente. 404 si no existe o esta dado de baja, 409 si el codigo es de otro activo.</summary>
    Task<Result<ActivoDetailDto>> ActualizarAsync(int id, ActivoGuardarDto activo, CancellationToken cancellationToken = default);

    /// <summary>Baja logica (no borra la fila). 404 si no existe o ya estaba dado de baja.</summary>
    Task<Result<bool>> DarDeBajaAsync(int id, CancellationToken cancellationToken = default);
}
