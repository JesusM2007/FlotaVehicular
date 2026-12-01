using P.Domain.DTO.PatternResult;
using P.Domain.DTO;

namespace P.Application.Interfaces;

public interface IActivoService
{
    Task<Result<IReadOnlyList<EvaluacionPreventivaDto>>> EvaluarPreventivoAsync(
        bool soloAlertas = false, CancellationToken cancellationToken = default);

    Task<Result<LecturaKilometrajeDto>> RegistrarLecturaAsync(
        int id, LecturaKilometrajeCreateDto dto, int idUsuario, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<LecturaKilometrajeDto>>> GetLecturasAsync(
        int id, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetAllAsync(CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null);

    Task<Result<ActivoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null);

    Task<Result<IReadOnlyList<HistorialEstadoActivoDto>>> GetHistorialAsync(
        int id, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetPaginationAsync(int pageNumber, int pageSize,
        CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null,
        int? idCategoriaActivo = null, int? idEstadoActivo = null);

    Task<Result<IReadOnlyList<CategoriaFiltroActivoDto>>> GetCategoriasDisponiblesAsync(CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null);

    Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetByCategoriaActivoAsync(int idCategoriaActivo, CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetByEstadoActivoAsync(int idEstadoActivo, CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null);

    Task<Result<IReadOnlyList<ActivoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null);

    /// <summary>Registra un activo. 400 por formato, 404 si la categoria no existe, 409 si el codigo ya existe.</summary>
    Task<Result<ActivoDetailDto>> CrearAsync(ActivoCreateDto activo, CancellationToken cancellationToken = default);

    /// <summary>Actualiza un activo vigente. 404 si no existe o esta dado de baja, 409 si el codigo es de otro activo.</summary>
    Task<Result<ActivoDetailDto>> ActualizarAsync(int id, ActivoCreateDto activo, CancellationToken cancellationToken = default);

    /// <summary>Baja logica. 404 si no existe; 409 si tiene órdenes asociadas.</summary>
    Task<Result<bool>> DarDeBajaAsync(int id, int idUsuario, CancellationToken cancellationToken = default);

    Task<Result<ActivoDetailDto>> CambiarEstadoAsync(int id, ActivoEstadoUpdateDto estado, int idUsuario, CancellationToken cancellationToken = default);

    Task<Result<string>> UploadImageAsync(int id, Stream content, string fileName, long length, CancellationToken cancellationToken = default);
}
