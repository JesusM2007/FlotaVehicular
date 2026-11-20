namespace P.Domain.Entities;

public record class TecnicoEspecialidad
{
    // Clave primaria compuesta: IdTecnico, IdEspecialidad (configurar en el DbContext).
    public int IdTecnico { get; set; }
    public int IdEspecialidad { get; set; }
    public string NivelCertificacion { get; set; } = null!;
    public DateTime FechaObtencion { get; set; }

    public virtual Tecnico Tecnico { get; set; } = null!;
    public virtual Especialidad Especialidad { get; set; } = null!;
}

