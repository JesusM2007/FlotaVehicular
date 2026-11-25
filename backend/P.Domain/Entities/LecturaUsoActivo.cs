using P.Domain.Exceptions;

namespace P.Domain.Entities;

public record class LecturaUsoActivo
{
    public int IdLecturaUsoActivo { get; set; }
    public int IdActivo { get; set; }
    public int IdUsuarioRegistro { get; set; }
    public DateTime FechaLectura { get; set; }
    public decimal KilometrajeAcumulado { get; set; }

    public virtual Activo Activo { get; set; } = null!;
    public virtual Usuario UsuarioRegistro { get; set; } = null!;

    public void ValidarContra(LecturaUsoActivo? ultima)
    {
        if (ultima is null)
            return;

        if (FechaLectura.Date < ultima.FechaLectura.Date)
            throw new BusinessValidationException("La fecha no puede ser anterior a la de la última lectura.",
                new Dictionary<string, string[]> { ["FechaLectura"] = ["Use la fecha de la última lectura o una posterior."] });

        if (KilometrajeAcumulado < ultima.KilometrajeAcumulado)
            throw new BusinessValidationException("El kilometraje no puede ser menor que el de la última lectura.",
                new Dictionary<string, string[]> { ["KilometrajeAcumulado"] = [$"Ingrese al menos {ultima.KilometrajeAcumulado} km."] });
    }
}

