using P.Domain.DTO.PatternResult;
using P.Domain.DTO;
using P.Domain.Entities;

namespace P.Application.Interfaces;

public interface ILecturaUsoActivoService
{
    Task<Result<IReadOnlyList<LecturaUsoActivoDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<LecturaUsoActivoDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<LecturaUsoActivoDto>>> GetAllOrderDescAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<LecturaUsoActivoDto>>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<int>> CountAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<LecturaUsoActivoDto>>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<LecturaUsoActivoDto>>> GetByUsuarioRegistroAsync(int idUsuarioRegistro, CancellationToken cancellationToken = default);

    Task<LecturaUsoActivo> AddAsync(LecturaUsoActivo entity, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(LecturaUsoActivo entity, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
