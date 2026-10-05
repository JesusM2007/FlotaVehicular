using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IOrdenMantenimientoService
{
    Task<IReadOnlyList<OrdenMantenimientoDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<OrdenMantenimientoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoDto>> FindByCodigoAsync(string codigo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoDto>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoDto>> GetByTipoMantenimientoAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoDto>> GetByEstadoOrdenAsync(int idEstadoOrden, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoDto>> GetByUsuarioSolicitanteAsync(int idUsuarioSolicitante, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<OrdenMantenimiento> AddAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
