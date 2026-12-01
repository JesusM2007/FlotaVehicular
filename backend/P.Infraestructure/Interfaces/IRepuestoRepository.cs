using P.Domain.Entities;
using P.Domain.DTO;

namespace P.Infraestructure.Interfaces;

public interface IRepuestoRepository : IRepository<Repuesto, int>
{
    new Task<Repuesto> AddAsync(Repuesto entity, CancellationToken cancellationToken = default);
    Task<CambioStock?> ActualizarConStockAsync(Repuesto entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Repuesto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Repuesto> Repuestos, int Total)> GetPaginationAsync(int pageNumber, int pageSize,
        CancellationToken cancellationToken = default, bool stockBajo = false);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Repuesto>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<bool> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<bool> CodigoExisteAsync(string codigo, int? excluirId = null, CancellationToken cancellationToken = default);

    Task<bool> HasUsoEnOrdenesAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Repuesto>> GetStockBajoAsync(CancellationToken cancellationToken = default);

    Task<bool> RegistrarEntradaStockAsync(int id, decimal cantidad, CancellationToken cancellationToken = default);

    Task AsociarProveedorAsync(RepuestoProveedor relacion, CancellationToken cancellationToken = default);

    Task<bool> ActualizarCondicionesAsync(RepuestoProveedor relacion, CancellationToken cancellationToken = default);

    new Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<Dictionary<int, int>> CountProveedoresByRepuestoAsync(int[] ids, CancellationToken cancellationToken = default);
}
