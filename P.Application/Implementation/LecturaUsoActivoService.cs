using P.Application.Interfaces;
using P.Domain.Entities;
using P.Infraestructure.Interfaces;

namespace P.Application.Implementation;

public class LecturaUsoActivoService : Service<LecturaUsoActivo, int>, ILecturaUsoActivoService
{
    public LecturaUsoActivoService(ILecturaUsoActivoRepository repository) : base(repository)
    {
    }
}
