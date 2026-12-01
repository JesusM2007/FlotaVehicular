using System.Collections.Generic;

using P.Domain.Entities;

namespace P.Domain.DTO;

/// <summary>
/// DTO de DETALLE: incluye los campos mínimos, el campo calculado y el listado
/// resumido de activos (código, nombre, estado) — rubro D6.
/// </summary>
public record class CategoriaActivoDetailDto
{
    public int IdCategoriaActivo { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public string VariableControl => CategoriaActivo.VariableControlKilometraje;
    public decimal IntervaloMantenimientoKilometros { get; set; }
    public decimal MargenAvisoKilometros { get; set; }

    // Campo calculado (D9): resuelto en SQL.
    public int CantidadActivos { get; set; }

    // Listado resumido de activos (D6): código, nombre, estado.
    public List<ActivoEnCategoriaDto> Activos { get; set; } = new();
}

/// <summary>
/// Sub-DTO anidado en el detalle de categoría: solo lo que pide el rubro D6.
/// </summary>
public record class ActivoEnCategoriaDto
{
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public string? Estado { get; set; }
}