using P.Domain.DTO.PatternResult;
using P.Domain.DTO;

namespace P.Application.Interfaces;

public interface IEspecialidadService
{
    Task<Result<IReadOnlyList<EspecialidadListDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<EspecialidadDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EspecialidadListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EspecialidadListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EspecialidadListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<Result<bool>> ExistsByDescriptionAsync(string description, CancellationToken cancellationToken = default);

    Task<Result<EspecialidadDetailDto>> AddAsync(EspecialidadCreateDto dto, CancellationToken cancellationToken = default);

    Task<Result<EspecialidadDetailDto>> UpdateAsync(int id, EspecialidadCreateDto dto, CancellationToken cancellationToken = default);

    Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken = default);

}
