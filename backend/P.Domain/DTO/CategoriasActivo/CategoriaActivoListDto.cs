using P.Domain.Entities;

namespace P.Domain.DTO;

/// <summary>
/// DTO de LISTA: liviano, para tablas. El nombre de la categoría ya está en la entidad.
/// Campo calculado: CantidadActivos (resuelto en SQL con COUNT).
/// </summary>
public record class CategoriaActivoListDto
{
    public int IdCategoriaActivo { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public string VariableControl => CategoriaActivo.VariableControlKilometraje;
    public decimal IntervaloMantenimientoKilometros { get; set; }
    public decimal MargenAvisoKilometros { get; set; }

    // Campo calculado (rubrio D9): cantidad de activos asociados.
    public int CantidadActivos { get; set; }
}