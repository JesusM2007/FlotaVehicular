using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IOrdenMantenimientoService
{
    Task<IReadOnlyList<OrdenMantenimientoListDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<OrdenMantenimientoDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoListDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoListDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoListDto>> FindByCodigoAsync(string codigo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoListDto>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoListDto>> GetByTipoMantenimientoAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoListDto>> GetByEstadoOrdenAsync(int idEstadoOrden, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoListDto>> GetByUsuarioSolicitanteAsync(int idUsuarioSolicitante, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoListDto>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrdenMantenimientoListDto>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<OrdenMantenimiento> AddAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
