using P.Domain.DTO.PatternResult;
using P.Domain.DTO;

namespace P.Application.Interfaces;

public interface IRepuestoService
{
    Task<Result<IReadOnlyList<RepuestoListDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<RepuestoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<Result<RepuestoDetailDto>> AddAsync(RepuestoCreateDto dto, CancellationToken cancellationToken = default);

    Task<Result<RepuestoDetailDto>> UpdateAsync(int id, RepuestoUpdateDto dto, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RepuestoListDto>>> GetStockBajoAsync(CancellationToken cancellationToken = default);
    Task<Result<RepuestoDetailDto>> AddProveedorAsync(int idRepuesto, RepuestoProveedorCreateDto dto, CancellationToken cancellationToken = default);
    Task<Result<RepuestoDetailDto>> UpdateProveedorAsync(int idRepuesto, int idProveedor, RepuestoProveedorUpdateDto dto, CancellationToken cancellationToken = default);
}
