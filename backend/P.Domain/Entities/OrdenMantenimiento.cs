namespace P.Domain.Entities;

public record class OrdenMantenimiento
{
    public int IdOrdenMantenimiento { get; set; }
    public int IdActivo { get; set; }
    public int IdTipoMantenimiento { get; set; }
    public int IdEstadoOrden { get; set; }
    public int IdUsuarioSolicitante { get; set; }
    public string Codigo { get; set; } = null!;
    public string Motivo { get; set; } = null!;
    public string? Diagnostico { get; set; }
    public string Prioridad { get; set; } = null!;
    public DateTime FechaSolicitud { get; set; }
    public DateTime? FechaProgramada { get; set; }
    public DateTime? FechaCierre { get; set; }
    public decimal CostoTotal { get; set; }

    public virtual Activo Activo { get; set; } = null!;
    public virtual TipoMantenimiento TipoMantenimiento { get; set; } = null!;
    public virtual EstadoOrden EstadoOrden { get; set; } = null!;
    public virtual Usuario UsuarioSolicitante { get; set; } = null!;
    public virtual ICollection<OrdenTecnico> OrdenTecnicos { get; set; } = new List<OrdenTecnico>();
    public virtual RepuestosUtilizados RepuestosUtilizados { get; set; } = null!;
    public virtual ICollection<RepuestoPendienteOrden> RepuestosPendientesOrden { get; set; } = new List<RepuestoPendienteOrden>();
    public virtual ICollection<HistorialEstadoOrden> HistorialesEstadoOrden { get; set; } = new List<HistorialEstadoOrden>();
    public virtual ICollection<HistorialEstadoActivo> HistorialesEstadoActivoCausados { get; set; } = new List<HistorialEstadoActivo>();
}

