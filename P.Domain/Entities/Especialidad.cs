namespace P.Domain.Entities;

public record class Especialidad
{
    public int IdEspecialidad { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string Descripcion { get; set; } = null!;

    public virtual ICollection<TecnicoEspecialidad> TecnicoEspecialidades { get; set; } = new List<TecnicoEspecialidad>();
    public virtual ICollection<TipoMantenimiento> TiposMantenimiento { get; set; } = new List<TipoMantenimiento>();
}

