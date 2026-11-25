using System.Reflection;
using P.Domain.Entities;
using P.Domain.MaintenanceOrders;

// Mantiene las pruebas generales existentes y habilita datos para el flujo completo de Activos.
public class FakeActivoRepository : FakeRepository
{
    public static bool Enabled;
    public static bool FailSave;
    public static List<Activo> Data = new();

    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (!Enabled)
            return base.Invoke(method, args);

        var name = method!.Name;
        var id = args?.FirstOrDefault() is int key ? key : 0;
        var entity = Data.SingleOrDefault(a => a.IdActivo == id && !a.Eliminado);
        if (name == "SaveChangesAsync")
        {
            if (FailSave) throw new InvalidOperationException("Fallo simulado al guardar imagen");
            return Task.CompletedTask;
        }

        if (name == "RegistrarLecturaAsync")
        {
            var lectura = (LecturaUsoActivo)args![0]!;
            var activoDeLectura = Data.SingleOrDefault(activo => activo.IdActivo == lectura.IdActivo && !activo.Eliminado)
                ?? throw new P.Domain.Exceptions.ResourceNotFoundException("No se encontró el activo.");
            lectura.ValidarContra(activoDeLectura.LecturasUsoActivo.LastOrDefault());
            lectura.IdLecturaUsoActivo = activoDeLectura.LecturasUsoActivo.Count + 1;
            activoDeLectura.LecturasUsoActivo.Add(lectura);
            return Task.FromResult(lectura);
        }

        if (name == "GetLecturasAsync")
        {
            var lecturas = entity!.LecturasUsoActivo.OrderByDescending(lectura => lectura.FechaLectura.Date)
                .ThenByDescending(lectura => lectura.IdLecturaUsoActivo).ToArray();
            var pageSize = (int)args![2]!;
            IReadOnlyList<LecturaUsoActivo> pagina = lecturas.Skip(((int)args[1]! - 1) * pageSize).Take(pageSize).ToArray();
            return Task.FromResult((pagina, lecturas.Length));
        }

        object? value = name switch
        {
            "GetParaEvaluacionPreventivaAsync" => (IReadOnlyList<Activo>)Data.Where(a => !a.Eliminado
                && a.EstadoActivo.Nombre is "Operativo" or "En Mantenimiento").ToArray(),
            "GetByIdAsync" => entity is not null && args!.Length == 3 && args[1] is int solicitante
                ? entity with { OrdenesMantenimiento = entity.OrdenesMantenimiento.Where(o => o.IdUsuarioSolicitante == solicitante).ToList() }
                : entity,
            "GetForUpdateAsync" => entity,
            "GetIdEstadoPorNombreAsync" => (int?)((string)args![0]! switch { "Operativo" => 1, "Fuera de Servicio" => 3, "Dado de Baja" => 4, _ => 0 }),
            "HasOrdenesAsync" => entity!.OrdenesMantenimiento.Any(),
            "HasOrdenesAbiertasAsync" => entity!.OrdenesMantenimiento.Any(o => o.EstadoOrden.Nombre is not
                (EstadosOrden.Completada or EstadosOrden.Rechazada or EstadosOrden.Cancelada)),
            "CategoriaActivoExistsAsync" => id == 1,
            "CodigoExistsAsync" => Data.Any(a => a.Codigo == (string)args![0]! && a.IdActivo != (int?)args[1]),
            "CountOrdenesByActivoAsync" => Data.Where(a => ((int[])args![0]!).Contains(a.IdActivo))
                .ToDictionary(a => a.IdActivo, a => a.OrdenesMantenimiento.Count(o => args![2] is not int usuario || o.IdUsuarioSolicitante == usuario)),
            "GetAllAsync" => (IReadOnlyList<Activo>)Data.Where(a => !a.Eliminado).ToArray(),
            "GetAllOrderDescAsync" => (IReadOnlyList<Activo>)Data.Where(a => !a.Eliminado).OrderByDescending(a => a.Nombre).ToArray(),
            "GetPaginationAsync" => (IReadOnlyList<Activo>)Data.Where(a => !a.Eliminado).OrderBy(a => a.IdActivo)
                .Skip((id - 1) * (int)args![1]!).Take((int)args[1]!).ToArray(),
            "CountAsync" => Data.Count(a => !a.Eliminado),
            "FindByNameAsync" => (IReadOnlyList<Activo>)Data.Where(a => !a.Eliminado && a.Nombre.Contains((string)args![0]!)).ToArray(),
            "GetPriceAsync" => (IReadOnlyList<Activo>)Data.Where(a => !a.Eliminado && a.CostoReferencia >= (decimal)args![0]!).ToArray(),
            "GetTop10PriceAsync" => (IReadOnlyList<Activo>)Data.Where(a => !a.Eliminado).OrderByDescending(a => a.CostoReferencia).Take(10).ToArray(),
            "GetByCategoriaActivoAsync" => (IReadOnlyList<Activo>)Data.Where(a => !a.Eliminado && a.IdCategoriaActivo == id).ToArray(),
            "GetByEstadoActivoAsync" => (IReadOnlyList<Activo>)Data.Where(a => !a.Eliminado && a.IdEstadoActivo == id).ToArray(),
            _ => null
        };

        if (name == "AddAsync")
        {
            entity = (Activo)args![0]!;
            entity.IdActivo = Data.Select(a => a.IdActivo).DefaultIfEmpty(0).Max() + 1;
            Data.Add(entity);
            value = entity;
        }
        if (name == "UpdateAsync")
        {
            var updated = (Activo)args![0]!;
            var index = Data.FindIndex(a => a.IdActivo == updated.IdActivo);
            updated.OrdenesMantenimiento = Data[index].OrdenesMantenimiento;
            Data[index] = updated;
            value = true;
        }
        if (name == "DarDeBajaAsync")
        {
            entity!.Eliminado = true;
            entity.FechaBaja = (DateTime)args![2]!;
            entity.IdEstadoActivo = (int)args[1]!;
            value = true;
        }
        if (value is Activo activo)
        {
            activo.CategoriaActivo ??= new CategoriaActivo { IdCategoriaActivo = 1, Nombre = "Pickups", IntervaloMantenimientoKilometros = 250, MargenAvisoKilometros = 20 };
            activo.EstadoActivo = new EstadoActivo { IdEstadoActivo = activo.IdEstadoActivo,
                Nombre = activo.IdEstadoActivo switch { 3 => "Fuera de Servicio", 4 => "Dado de Baja", _ => "Operativo" } };
        }
        var resultType = method.ReturnType.GetGenericArguments()[0];
        return typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(resultType).Invoke(null, [value]);
    }
}
