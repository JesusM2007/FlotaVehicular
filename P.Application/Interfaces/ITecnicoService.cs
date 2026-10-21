using P.Domain.DTO.PatternResult;
using P.Domain.DTO;

namespace P.Application.Interfaces;

public interface ITecnicoService
{
    Task<Result<IReadOnlyList<TecnicoListDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<TecnicoDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TecnicoListDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TecnicoListDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TecnicoListDto>>> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TecnicoListDto>>> GetPriceAsync(decimal price, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TecnicoListDto>>> GetTop10PriceAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TecnicoListDto>>> GetDisponiblesByEspecialidadAsync(int idEspecialidad, CancellationToken cancellationToken = default);

    Task<Result<TecnicoDetailDto>> AddAsync(TecnicoGuardarDto dto, CancellationToken cancellationToken = default);

    Task<Result<TecnicoDetailDto>> UpdateAsync(int id, TecnicoGuardarDto dto, CancellationToken cancellationToken = default);

    Task<Result<int>> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<TecnicoDetailDto>> AsociarEspecialidadAsync(int id, TecnicoEspecialidadCreateDto dto, CancellationToken cancellationToken = default);

    Task<Result<bool>> DesasociarEspecialidadAsync(int id, int idEspecialidad, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TecnicoListDto>>> SearchAsync(TecnicoSearchDto search, CancellationToken cancellationToken = default);
}
