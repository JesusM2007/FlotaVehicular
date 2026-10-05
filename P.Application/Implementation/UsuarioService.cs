using MapsterMapper;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;
    private readonly IMapper _mapper;

    public UsuarioService(IUsuarioRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<UsuarioDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllAsync(cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return dto;
    }

    public async Task<UsuarioDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByIdAsync(id, cancellationToken);
        if (response is null)
            return null;

        var dto = _mapper.Map<UsuarioDto>(response);
        return dto;
    }

    public async Task<IReadOnlyList<UsuarioDto>> GetAllOrderDescAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetAllOrderDescAsync(cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<UsuarioDto>> GetPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetPaginationAsync(pageNumber, pageSize, cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return dto;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<UsuarioDto>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByNameAsync(name, cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<UsuarioDto>> GetByRolAsync(int idRol, CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetByRolAsync(idRol, cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<UsuarioDto>> FindByLoginAsync(string login, CancellationToken cancellationToken = default)
    {
        var response = await _repository.FindByLoginAsync(login, cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return dto;
    }

    public async Task<IReadOnlyList<UsuarioDto>> GetActivosAsync(CancellationToken cancellationToken = default)
    {
        var response = await _repository.GetActivosAsync(cancellationToken);
        var dto = _mapper.Map<List<UsuarioDto>>(response);
        return dto;
    }

    public Task<Usuario> AddAsync(Usuario entity, CancellationToken cancellationToken = default)
        => _repository.AddAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(Usuario entity, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(entity, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
