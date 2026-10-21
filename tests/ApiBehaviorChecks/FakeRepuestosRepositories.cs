using System.Reflection;
using P.Domain.Entities;

public static class RepuestosState
{
    public static bool Enabled;
    public static List<Repuesto> Repuestos = new();
    public static List<Proveedor> Proveedores = new();
    public static List<RepuestoProveedor> Relaciones = new();

    public static void Refresh()
    {
        foreach (var repuesto in Repuestos)
            repuesto.RepuestoProveedores = Relaciones.Where(rp => rp.IdRepuesto == repuesto.IdRepuesto).ToList();
        foreach (var proveedor in Proveedores)
            proveedor.RepuestoProveedores = Relaciones.Where(rp => rp.IdProveedor == proveedor.IdProveedor).ToList();
        foreach (var relacion in Relaciones)
        {
            relacion.Repuesto = Repuestos.Single(r => r.IdRepuesto == relacion.IdRepuesto);
            relacion.Proveedor = Proveedores.Single(p => p.IdProveedor == relacion.IdProveedor);
        }
    }

    public static object? Result(MethodInfo method, object? value)
    {
        if (method.ReturnType == typeof(Task)) return Task.CompletedTask;
        return typeof(Task).GetMethod(nameof(Task.FromResult))!
            .MakeGenericMethod(method.ReturnType.GetGenericArguments()[0]).Invoke(null, [value]);
    }
}

public class FakeRepuestoRepository : FakeRepository
{
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (!RepuestosState.Enabled) return base.Invoke(method, args);
        RepuestosState.Refresh();
        var id = args?.FirstOrDefault() is int key ? key : 0;
        object? value = null;
        switch (method!.Name)
        {
            case "GetByIdAsync": value = RepuestosState.Repuestos.SingleOrDefault(r => r.IdRepuesto == id); break;
            case "ExistsAsync": value = RepuestosState.Repuestos.Any(r => r.IdRepuesto == id); break;
            case "ProveedorExistsAsync": value = RepuestosState.Proveedores.Any(p => p.IdProveedor == id); break;
            case "CodigoExistsAsync":
                value = RepuestosState.Repuestos.Any(r => r.Codigo.Equals((string)args![0]!, StringComparison.OrdinalIgnoreCase) && r.IdRepuesto != (int?)args[1]); break;
            case "AddAsync":
                var created = (Repuesto)args![0]!;
                created.IdRepuesto = RepuestosState.Repuestos.Select(r => r.IdRepuesto).DefaultIfEmpty(0).Max() + 1;
                RepuestosState.Repuestos.Add(created); value = created; break;
            case "UpdateAsync":
                var updated = (Repuesto)args![0]!;
                var index = RepuestosState.Repuestos.FindIndex(r => r.IdRepuesto == updated.IdRepuesto);
                updated.DetallesRepuestoOrden = RepuestosState.Repuestos[index].DetallesRepuestoOrden;
                updated.RepuestosPendientesOrden = RepuestosState.Repuestos[index].RepuestosPendientesOrden;
                RepuestosState.Repuestos[index] = updated; value = true; break;
            case "GetProveedorAsync":
                value = RepuestosState.Relaciones.SingleOrDefault(rp => rp.IdRepuesto == id && rp.IdProveedor == (int)args![1]!); break;
            case "AddProveedorAsync": RepuestosState.Relaciones.Add((RepuestoProveedor)args![0]!); break;
            case "SaveChangesAsync": break;
            case "CountProveedoresByRepuestoAsync":
                value = RepuestosState.Relaciones.Where(rp => ((int[])args![0]!).Contains(rp.IdRepuesto))
                    .GroupBy(rp => rp.IdRepuesto).ToDictionary(g => g.Key, g => g.Count()); break;
            case "GetAllAsync": value = (IReadOnlyList<Repuesto>)RepuestosState.Repuestos.ToArray(); break;
            case "GetStockBajoAsync": value = (IReadOnlyList<Repuesto>)RepuestosState.Repuestos.Where(r => r.StockActual < r.StockMinimo).ToArray(); break;
            default: throw new NotSupportedException(method.Name);
        }
        return RepuestosState.Result(method, value);
    }
}

public class FakeProveedorRepository : FakeRepository
{
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (!RepuestosState.Enabled) return base.Invoke(method, args);
        RepuestosState.Refresh();
        var id = args?.FirstOrDefault() is int key ? key : 0;
        object? value = null;
        switch (method!.Name)
        {
            case "GetByIdAsync": value = RepuestosState.Proveedores.SingleOrDefault(p => p.IdProveedor == id); break;
            case "AddAsync":
                var created = (Proveedor)args![0]!;
                created.IdProveedor = RepuestosState.Proveedores.Select(p => p.IdProveedor).DefaultIfEmpty(0).Max() + 1;
                RepuestosState.Proveedores.Add(created); value = created; break;
            case "UpdateAsync":
                var updated = (Proveedor)args![0]!;
                var index = RepuestosState.Proveedores.FindIndex(p => p.IdProveedor == updated.IdProveedor);
                RepuestosState.Proveedores[index] = updated; value = true; break;
            case "GetAllAsync": value = (IReadOnlyList<Proveedor>)RepuestosState.Proveedores.ToArray(); break;
            default: throw new NotSupportedException(method.Name);
        }
        return RepuestosState.Result(method, value);
    }
}
