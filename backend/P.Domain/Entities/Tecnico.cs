namespace P.Domain.Entities;

public record class Tecnico
{
    public int IdTecnico { get; set; }
    public string Identificacion { get; set; } = null!;
    public string NombreCompleto { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public bool Disponible { get; set; }
    public decimal TarifaHora { get; set; }
    public bool Activo { get; set; }

    public virtual ICollection<TecnicoEspecialidad> TecnicoEspecialidades { get; set; } = new List<TecnicoEspecialidad>();
    public virtual ICollection<OrdenTecnico> OrdenTecnicos { get; set; } = new List<OrdenTecnico>();
}

