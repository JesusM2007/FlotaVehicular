using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class LecturaUsoActivoService : ILecturaUsoActivoService
{
    private readonly ILecturaUsoActivoRepository _repository;
    private readonly IMapper _mapper;

    public LecturaUsoActivoService(ILecturaUsoActivoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<LecturaUsoActivoDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<LecturaUsoActivoDto>>(response);
        return dto;
    }

    public async Task<LecturaUsoActivoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<LecturaUsoActivoDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<LecturaUsoActivoDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<LecturaUsoActivoDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<LecturaUsoActivoDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<LecturaUsoActivoDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<LecturaUsoActivoDto>> GetByActivoAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByActivoAsync(idActivo, cancellationToken);
        var dto = _mapper.Map<List<LecturaUsoActivoDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<LecturaUsoActivoDto>> GetByUsuarioRegistroAsync(int idUsuarioRegistro, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByUsuarioRegistroAsync(idUsuarioRegistro, cancellationToken);
        var dto = _mapper.Map<List<LecturaUsoActivoDto>>(response);
        return dto;
    }

    public Task<LecturaUsoActivo> AddAsync(LecturaUsoActivo entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(LecturaUsoActivo entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
