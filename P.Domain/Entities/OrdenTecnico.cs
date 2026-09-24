namespace P.Domain.Entities;

public record class OrdenTecnico
{
    // Clave primaria compuesta: IdOrdenMantenimiento, IdTecnico (configurar en el DbContext).
    public int IdOrdenMantenimiento { get; set; }
    public int IdTecnico { get; set; }
    public DateTime FechaAsignacion { get; set; }
    public decimal HorasTrabajadas { get; set; }
    public decimal TarifaHoraAplicada { get; set; }

    public virtual OrdenMantenimiento OrdenMantenimiento { get; set; } = null!;
    public virtual Tecnico Tecnico { get; set; } = null!;
}

