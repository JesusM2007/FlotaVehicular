using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Infraestructure.Interfaces;

public enum ResultadoCambioEstadoActivo
{
    Guardado,
    NoEncontrado,
    TieneOrdenes
}

public interface IActivoRepository : IRepository<Activo, int>
{
    Task<IReadOnlyList<Activo>> GetParaEvaluacionPreventivaAsync(CancellationToken cancellationToken = default);

    Task<LecturaUsoActivo> RegistrarLecturaAsync(LecturaUsoActivo lectura, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<LecturaUsoActivo> Lecturas, int Total)> GetLecturasAsync(
        int idActivo, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Activo?> GetByIdAsync(int id, int? idUsuarioSolicitante, CancellationToken cancellationToken = default);

    new Task<Activo> AddAsync(Activo entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Activo> Activos, int Total)> GetPaginationAsync(int pageNumber, int pageSize,
        CancellationToken cancellationToken = default, int? idCategoriaActivo = null, int? idEstadoActivo = null);

    Task<IReadOnlyList<CategoriaFiltroActivoDto>> GetCategoriasDisponiblesAsync(CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> GetByCategoriaActivoAsync(int idCategoriaActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> GetByEstadoActivoAsync(int idEstadoActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Activo>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Indica si el codigo ya esta en uso, incluso por un activo dado de baja
    /// (el indice unico de la base los cubre a todos). excluirId permite ignorar al propio activo al actualizar.
    /// </summary>
    Task<bool> CodigoExistsAsync(string codigo, int? excluirId = null, CancellationToken cancellationToken = default);

    Task<bool> CategoriaActivoExistsAsync(int idCategoriaActivo, CancellationToken cancellationToken = default);

    Task<int?> GetIdEstadoPorNombreAsync(string nombre, CancellationToken cancellationToken = default);

    Task<ResultadoCambioEstadoActivo> GuardarEstadoAdministrativoAsync(
        int id, int idEstado, int idUsuario, bool bajaLogica, string? observacion,
        CancellationToken cancellationToken = default);

    Task<Dictionary<int, int>> CountOrdenesByActivoAsync(int[] ids, CancellationToken cancellationToken = default, int? idUsuarioSolicitante = null);

    Task<Activo?> GetForUpdateAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoActivo>> GetHistorialAsync(
        int idActivo, int pageNumber, int pageSize, int? idUsuarioSolicitante = null,
        CancellationToken cancellationToken = default);

    Task<int> CountHistorialAsync(
        int idActivo, int? idUsuarioSolicitante = null,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
