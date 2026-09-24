namespace P.Domain.Entities;

public record class Usuario
{
    public int IdUsuario { get; set; }
    public int IdRol { get; set; }
    public string NombreCompleto { get; set; } = null!;
    public string Login { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaUltimoAcceso { get; set; }

    public virtual Rol Rol { get; set; } = null!;
    public virtual ICollection<LecturaUsoActivo> LecturasUsoRegistradas { get; set; } = new List<LecturaUsoActivo>();
    public virtual ICollection<OrdenMantenimiento> OrdenesSolicitadas { get; set; } = new List<OrdenMantenimiento>();
    public virtual ICollection<HistorialEstadoActivo> HistorialesEstadoActivo { get; set; } = new List<HistorialEstadoActivo>();
    public virtual ICollection<HistorialEstadoOrden> HistorialesEstadoOrden { get; set; } = new List<HistorialEstadoOrden>();
}

