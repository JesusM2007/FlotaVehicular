namespace P.Domain.DTO;

public record class OrdenMantenimientoDto
{
    public int IdOrdenMantenimiento { set; get; }
    public int IdActivo { set; get; }
    public int IdTipoMantenimiento { set; get; }
    public int IdEstadoOrden { set; get; }
    public int IdUsuarioSolicitante { set; get; }
    public string? Codigo { set; get; }
    public string? Motivo { set; get; }
    public string? Diagnostico { set; get; }
    public string? Prioridad { set; get; }
    public DateTime FechaSolicitud { set; get; }
    public DateTime? FechaProgramada { set; get; }
    public DateTime? FechaCierre { set; get; }
    public decimal CostoTotal { set; get; }
}
