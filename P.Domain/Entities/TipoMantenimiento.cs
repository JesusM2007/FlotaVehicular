namespace P.Domain.Entities;

public record class TipoMantenimiento
{
    public int IdTipoMantenimiento { get; set; }
    public int IdEspecialidadRequerida { get; set; }
    public string Nombre { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    // Valores: Preventivo, Correctivo o Emergencia.
    public string Modalidad { get; set; } = null!;

    public virtual Especialidad EspecialidadRequerida { get; set; } = null!;
    public virtual ICollection<OrdenMantenimiento> OrdenesMantenimiento { get; set; } = new List<OrdenMantenimiento>();
}

