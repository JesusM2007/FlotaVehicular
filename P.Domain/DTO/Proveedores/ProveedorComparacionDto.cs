namespace P.Domain.DTO;

public record class ProveedorComparacionDto : ProveedorRepuestoDto
{
    public int Posicion { get; set; }

    /// <summary>Penalización de 0 a 100: menor es mejor; 60 % precio y 40 % plazo.</summary>
    public decimal Puntaje { get; set; }
}
