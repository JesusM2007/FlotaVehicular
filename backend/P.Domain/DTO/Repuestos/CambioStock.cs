namespace P.Domain.DTO;

public sealed record CambioStock(int IdRepuesto, string Codigo, string Nombre,
    decimal Anterior, decimal Actual, decimal MinimoAnterior, decimal Minimo)
{
    public bool CruzoElMinimo => Anterior >= MinimoAnterior && Actual < Minimo;
}
