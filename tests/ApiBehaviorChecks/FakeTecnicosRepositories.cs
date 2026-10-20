using System.Reflection;
using P.Domain.Entities;

public static class TecnicosState
{
    public static bool Enabled;
    public static List<Tecnico> Tecnicos = new();
    public static List<Especialidad> Especialidades = new();
    public static List<TecnicoEspecialidad> Relaciones = new();

    public static void Refresh()
    {
        foreach (var tecnico in Tecnicos)
            tecnico.TecnicoEspecialidades = Relaciones.Where(te => te.IdTecnico == tecnico.IdTecnico).ToList();
        foreach (var especialidad in Especialidades)
            especialidad.TecnicoEspecialidades = Relaciones.Where(te => te.IdEspecialidad == especialidad.IdEspecialidad).ToList();
        foreach (var relacion in Relaciones)
        {
            relacion.Tecnico = Tecnicos.Single(t => t.IdTecnico == relacion.IdTecnico);
            relacion.Especialidad = Especialidades.Single(e => e.IdEspecialidad == relacion.IdEspecialidad);
        }
    }

    public static object? Result(MethodInfo method, object? value)
    {
        if (method.ReturnType == typeof(Task)) return Task.CompletedTask;
        return typeof(Task).GetMethod(nameof(Task.FromResult))!
            .MakeGenericMethod(method.ReturnType.GetGenericArguments()[0]).Invoke(null, [value]);
    }
}

public class FakeTecnicoRepository : FakeRepository
{
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (!TecnicosState.Enabled) return base.Invoke(method, args);
        TecnicosState.Refresh();
        var id = args?.FirstOrDefault() is int key ? key : 0;
        var name = method!.Name;
        object? value = null;
        switch (name)
        {
            case "GetByIdAsync": value = TecnicosState.Tecnicos.SingleOrDefault(t => t.IdTecnico == id); break;
            case "ExistsAsync": value = TecnicosState.Tecnicos.Any(t => t.IdTecnico == id); break;
            case "EspecialidadExistsAsync": value = TecnicosState.Especialidades.Any(e => e.IdEspecialidad == id); break;
            case "IdentificacionExistsAsync":
                value = TecnicosState.Tecnicos.Any(t => t.Identificacion.Equals((string)args![0]!, StringComparison.OrdinalIgnoreCase) && t.IdTecnico != (int?)args[1]); break;
            case "AddAsync":
                var created = (Tecnico)args![0]!;
                created.IdTecnico = TecnicosState.Tecnicos.Select(t => t.IdTecnico).DefaultIfEmpty(0).Max() + 1;
                TecnicosState.Tecnicos.Add(created); value = created; break;
            case "UpdateAsync":
                var updated = (Tecnico)args![0]!;
                var index = TecnicosState.Tecnicos.FindIndex(t => t.IdTecnico == updated.IdTecnico);
                updated.OrdenTecnicos = TecnicosState.Tecnicos[index].OrdenTecnicos;
                TecnicosState.Tecnicos[index] = updated; value = true; break;
            case "GetEspecialidadAsync":
                value = TecnicosState.Relaciones.SingleOrDefault(te => te.IdTecnico == id && te.IdEspecialidad == (int)args![1]!); break;
            case "AddEspecialidadAsync": TecnicosState.Relaciones.Add((TecnicoEspecialidad)args![0]!); break;
            case "RemoveEspecialidadAsync": TecnicosState.Relaciones.Remove((TecnicoEspecialidad)args![0]!); break;
            case "CountEspecialidadesByTecnicoAsync":
                value = TecnicosState.Relaciones.Where(te => ((int[])args![0]!).Contains(te.IdTecnico))
                    .GroupBy(te => te.IdTecnico).ToDictionary(g => g.Key, g => g.Count()); break;
            case "GetAllAsync": value = (IReadOnlyList<Tecnico>)TecnicosState.Tecnicos.ToArray(); break;
            case "SearchAsync":
                var especialidad = (int?)args![0]; var disponible = (bool?)args[1];
                value = (IReadOnlyList<Tecnico>)TecnicosState.Tecnicos.Where(t => (!especialidad.HasValue || t.TecnicoEspecialidades.Any(te => te.IdEspecialidad == especialidad))
                    && (!disponible.HasValue || t.Disponible == disponible)).ToArray(); break;
            default: throw new NotSupportedException(name);
        }
        return TecnicosState.Result(method, value);
    }
}

public class FakeEspecialidadRepository : FakeRepository
{
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (!TecnicosState.Enabled) return base.Invoke(method, args);
        TecnicosState.Refresh();
        var id = args?.FirstOrDefault() is int key ? key : 0;
        var name = method!.Name;
        object? value = null;
        switch (name)
        {
            case "GetByIdAsync": value = TecnicosState.Especialidades.SingleOrDefault(e => e.IdEspecialidad == id); break;
            case "NombreExistsAsync":
                value = TecnicosState.Especialidades.Any(e => e.Nombre.Equals((string)args![0]!, StringComparison.OrdinalIgnoreCase) && e.IdEspecialidad != (int?)args[1]); break;
            case "AddAsync":
                var created = (Especialidad)args![0]!;
                created.IdEspecialidad = TecnicosState.Especialidades.Select(e => e.IdEspecialidad).DefaultIfEmpty(0).Max() + 1;
                TecnicosState.Especialidades.Add(created); value = created; break;
            case "UpdateAsync":
                var updated = (Especialidad)args![0]!;
                var index = TecnicosState.Especialidades.FindIndex(e => e.IdEspecialidad == updated.IdEspecialidad);
                updated.TiposMantenimiento = TecnicosState.Especialidades[index].TiposMantenimiento;
                TecnicosState.Especialidades[index] = updated; value = true; break;
            case "GetAllAsync": value = (IReadOnlyList<Especialidad>)TecnicosState.Especialidades.ToArray(); break;
            default: throw new NotSupportedException(name);
        }
        return TecnicosState.Result(method, value);
    }
}
