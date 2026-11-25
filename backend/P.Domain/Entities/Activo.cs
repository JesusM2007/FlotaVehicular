namespace P.Domain.Entities;

public record class Activo
{
    public int IdActivo { get; set; }
    public int IdCategoriaActivo { get; set; }
    public int IdEstadoActivo { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public DateTime FechaAdquisicion { get; set; }
    public DateTime? FechaRegistro { get; set; }
    public decimal CostoReferencia { get; set; }
    public string ImagenUrl { get; set; } = null!;
    public string Marca { get; set; } = null!;
    public string Modelo { get; set; } = null!;
    public string Placa { get; set; } = null!;
    public string Vin { get; set; } = null!;
    public int Anio { get; set; }
    public string TipoCombustible { get; set; } = null!;
    public string Ubicacion { get; set; } = null!;
    public string Criticidad { get; set; } = null!;
    public decimal KilometrajeUltimoPreventivo { get; set; }
    public decimal IntervaloMantenimientoKilometros { get; set; }

    // Baja lógica (el enunciado prohíbe el borrado físico de activos con órdenes).
    public bool Eliminado { get; set; }
    public DateTime? FechaBaja { get; set; }

    public virtual CategoriaActivo CategoriaActivo { get; set; } = null!;
    public virtual EstadoActivo EstadoActivo { get; set; } = null!;
    public virtual ICollection<LecturaUsoActivo> LecturasUsoActivo { get; set; } = new List<LecturaUsoActivo>();
    public virtual ICollection<OrdenMantenimiento> OrdenesMantenimiento { get; set; } = new List<OrdenMantenimiento>();
    public virtual ICollection<HistorialEstadoActivo> HistorialesEstadoActivo { get; set; } = new List<HistorialEstadoActivo>();
}

