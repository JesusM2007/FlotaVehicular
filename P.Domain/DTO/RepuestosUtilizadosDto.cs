namespace P.Domain.DTO;

public record class RepuestosUtilizadosDto
{
    public int IdRepuestosUtilizados { set; get; }
    public int IdOrdenMantenimiento { set; get; }
    public DateTime FechaRegistro { set; get; }
    public decimal CostoTotal { set; get; }
}
