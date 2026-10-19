using P.Domain.DTO.PatternResult;
using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface IOrdenMantenimientoService
{
    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<OrdenMantenimientoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> FindByCodigoAsync(string codigo, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByTipoMantenimientoAsync(int idTipoMantenimiento, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByEstadoOrdenAsync(int idEstadoOrden, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetByUsuarioSolicitanteAsync(int idUsuarioSolicitante, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OrdenMantenimientoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<OrdenMantenimiento> AddAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(OrdenMantenimiento entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
