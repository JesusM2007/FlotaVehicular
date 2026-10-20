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

    Task<Result<TecnicoDetailDto>> AddAsync(TecnicoCreateDto tecnico, CancellationToken cancellationToken = default);

    Task<Result<TecnicoDetailDto>> UpdateAsync(int id, TecnicoUpdateDto tecnico, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TecnicoListDto>>> SearchAsync(TecnicoSearchDto search, CancellationToken cancellationToken = default);

    Task<Result<TecnicoDetailDto>> AddEspecialidadAsync(int idTecnico, TecnicoEspecialidadCreateDto especialidad, CancellationToken cancellationToken = default);

    Task<Result<int>> RemoveEspecialidadAsync(int idTecnico, int idEspecialidad, CancellationToken cancellationToken = default);
}
