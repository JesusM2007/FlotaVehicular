using P.Domain.DTO.PatternResult;
using P.Domain.DTO;

namespace P.Application.Interfaces;

public interface IRepuestoService
{
    Task<Result<IReadOnlyList<RepuestoListDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<RepuestoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoListDto>>> GetPaginationAsync(int pageNumber, int pageSize,
        CancellationToken cancellationToken = default, bool stockBajo = false);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoListDto>>> GetStockBajoAsync(CancellationToken cancellationToken = default);

    Task<Result<RepuestoDetailDto>> AddAsync(RepuestoCreateDto dto, CancellationToken cancellationToken = default);

    Task<Result<RepuestoDetailDto>> UpdateAsync(int id, RepuestoCreateDto dto, CancellationToken cancellationToken = default);

    Task<Result<RepuestoDetailDto>> RegistrarEntradaStockAsync(int id, RepuestoEntradaStockDto dto, CancellationToken cancellationToken = default);

    Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<RepuestoDetailDto>> AsociarProveedorAsync(int id, RepuestoProveedorCreateDto dto, CancellationToken cancellationToken = default);

    Task<Result<RepuestoDetailDto>> ActualizarCondicionesAsync(int id, int idProveedor, RepuestoProveedorUpdateDto dto, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ProveedorComparacionDto>>> CompararProveedoresAsync(int id, CancellationToken cancellationToken = default);
}
