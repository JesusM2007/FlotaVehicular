using P.Domain.DTO;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;

namespace P.Application.Implementation;

public static class CalculadoraPreventivo
{
    public static EvaluacionPreventivaDto Evaluar(Activo activo)
    {
        var actual = activo.LecturasUsoActivo.OrderByDescending(l => l.FechaLectura.Date)
            .ThenByDescending(l => l.IdLecturaUsoActivo).FirstOrDefault()?.KilometrajeAcumulado;
        var intervalo = activo.IntervaloMantenimientoKilometros > 0
            ? activo.IntervaloMantenimientoKilometros : activo.CategoriaActivo.IntervaloMantenimientoKilometros;
        var acumulado = actual - activo.KilometrajeUltimoPreventivo;
        var porcentaje = intervalo > 0 && acumulado >= 0 ? acumulado / intervalo * 100m : null;
        var margen = Math.Clamp(activo.CategoriaActivo.MargenAvisoKilometros, 0, Math.Max(0, intervalo));
        var estado = actual is null ? "Sin lecturas"
            : intervalo <= 0 ? "Sin intervalo válido"
            : acumulado < 0 ? "Lectura inconsistente"
            : acumulado >= intervalo ? "Vencido"
            : acumulado >= intervalo - margen ? "Próximo" : "Al día";
        var ordenAbierta = activo.OrdenesMantenimiento
            .Where(o => o.TipoMantenimiento.Modalidad == "Preventivo"
                && o.EstadoOrden.Nombre != EstadosOrden.Completada
                && o.EstadoOrden.Nombre != EstadosOrden.Rechazada
                && o.EstadoOrden.Nombre != EstadosOrden.Cancelada)
            .OrderByDescending(o => o.FechaSolicitud).ThenByDescending(o => o.IdOrdenMantenimiento)
            .FirstOrDefault();

        return new EvaluacionPreventivaDto
        {
            IdActivo = activo.IdActivo, Codigo = activo.Codigo, Nombre = activo.Nombre,
            Categoria = activo.CategoriaActivo.Nombre, EstadoActivo = activo.EstadoActivo?.Nombre ?? "",
            LecturaBase = activo.KilometrajeUltimoPreventivo,
            LecturaActual = actual, KilometrajeAcumulado = acumulado,
            IntervaloMantenimientoKilometros = intervalo, PorcentajeConsumido = porcentaje,
            EstadoPreventivo = estado,
            IdOrdenPreventivaAbierta = ordenAbierta?.IdOrdenMantenimiento,
            CodigoOrdenPreventivaAbierta = ordenAbierta?.Codigo
        };
    }
}
