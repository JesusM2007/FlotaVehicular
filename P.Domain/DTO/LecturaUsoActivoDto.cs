namespace P.Domain.DTO;

public record class LecturaUsoActivoDto
{
    public int IdLecturaUsoActivo { set; get; }
    public int IdActivo { set; get; }
    public int IdUsuarioRegistro { set; get; }
    public DateTime FechaLectura { set; get; }
    public decimal HorasAcumuladas { set; get; }
}
