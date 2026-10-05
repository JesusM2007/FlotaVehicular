namespace P.Domain.DTO;

public record class TecnicoDto
{
    public int IdTecnico { set; get; }
    public string? Identificacion { set; get; }
    public string? NombreCompleto { set; get; }
    public string? Telefono { set; get; }
    public string? Correo { set; get; }
    public bool Disponible { set; get; }
    public decimal TarifaHora { set; get; }
    public bool Activo { set; get; }
}
