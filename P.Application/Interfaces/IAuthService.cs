using P.Domain.DTO;
using P.Domain.DTO.PatternResult;

namespace P.Application.Interfaces;

public interface IAuthService
{
    Task<Result<LoginResponseDto>> LoginAsync(
        LoginRequestDto login,
        CancellationToken cancellationToken = default);
}
