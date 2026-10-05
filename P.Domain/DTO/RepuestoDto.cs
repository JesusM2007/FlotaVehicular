namespace P.Domain.DTO;

public record class RepuestoDto
{
    public int IdRepuesto { set; get; }
    public string? Codigo { set; get; }
    public string? Nombre { set; get; }
    public string? Descripcion { set; get; }
    public string? UnidadMedida { set; get; }
    public decimal StockActual { set; get; }
    public decimal StockMinimo { set; get; }
}
