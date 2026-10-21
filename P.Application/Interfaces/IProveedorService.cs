using P.Domain.DTO.PatternResult;
using P.Domain.DTO;

namespace P.Application.Interfaces;

public interface IProveedorService
{
    Task<Result<IReadOnlyList<ProveedorDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<ProveedorDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ProveedorDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ProveedorDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ProveedorDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<Result<ProveedorDetailDto>> AddAsync(ProveedorCreateDto dto, CancellationToken cancellationToken = default);

    Task<Result<ProveedorDetailDto>> UpdateAsync(int id, ProveedorUpdateDto dto, CancellationToken cancellationToken = default);
}
