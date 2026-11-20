namespace P.Domain.Entities;

public record class LecturaUsoActivo
{
    public int IdLecturaUsoActivo { get; set; }
    public int IdActivo { get; set; }
    public int IdUsuarioRegistro { get; set; }
    public DateTime FechaLectura { get; set; }
    public decimal KilometrajeAcumulado { get; set; }

    public virtual Activo Activo { get; set; } = null!;
    public virtual Usuario UsuarioRegistro { get; set; } = null!;
}

