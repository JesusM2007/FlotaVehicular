namespace P.Domain.Entities;

public record class CategoriaActivo
{
    public const string VariableControlKilometraje = "Kilometraje";

    public int IdCategoriaActivo { get; set; }
    public string Nombre { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public decimal IntervaloMantenimientoKilometros { get; set; }
    public decimal MargenAvisoKilometros { get; set; }

    public virtual ICollection<Activo> Activos { get; set; } = new List<Activo>();
}

