using System.Reflection;
using Microsoft.EntityFrameworkCore.Storage;
using P.Domain.Entities;

public class FakePreventivaRepository : FakeRepository
{
    public bool PreventivoEnabled;
    public bool FallarCierre;
    public Activo? Vehiculo;
    public TipoMantenimiento Tipo = new() { IdTipoMantenimiento = 1, Nombre = "Preventivo", Modalidad = "Preventivo" };
    public int Commits;
    private readonly SemaphoreSlim _gate = new(1);

    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (!PreventivoEnabled) return base.Invoke(method, args);
        var id = args?.FirstOrDefault() is int value ? value : 0;
        switch (method!.Name)
        {
            case "IniciarGeneracionPreventivaAsync": return BeginAsync();
            case "GetActivoParaPreventivoAsync": return Task.FromResult(Vehiculo?.IdActivo == id ? Vehiculo : null);
            case "GetTipoMantenimientoAsync": return Task.FromResult<TipoMantenimiento?>(Tipo.IdTipoMantenimiento == id ? Tipo : null);
            case "GetUltimaLecturaKilometrajeAsync": return Task.FromResult(Vehiculo?.LecturasUsoActivo
                .OrderByDescending(l => l.FechaLectura.Date).ThenByDescending(l => l.IdLecturaUsoActivo)
                .FirstOrDefault()?.KilometrajeAcumulado);
            case "AddAsync": return AddAsync((Task<OrdenMantenimiento>)base.Invoke(method, args)!);
            case "GuardarTransicionAsync":
                if (FallarCierre) throw new InvalidOperationException("Fallo simulado del cierre.");
                var orden = (OrdenMantenimiento)args![0]!;
                var response = base.Invoke(method, args);
                if (orden.IdEstadoOrden == 4 && orden.TipoMantenimiento.Modalidad == "Preventivo")
                    orden.Activo.KilometrajeUltimoPreventivo = orden.Activo.LecturasUsoActivo
                        .OrderByDescending(l => l.FechaLectura.Date).ThenByDescending(l => l.IdLecturaUsoActivo)
                        .First().KilometrajeAcumulado;
                return response;
            default: return base.Invoke(method, args);
        }
    }

    private async Task<OrdenMantenimiento> AddAsync(Task<OrdenMantenimiento> task)
    {
        var orden = await task;
        orden.Activo = Vehiculo!;
        orden.TipoMantenimiento = Tipo;
        Vehiculo!.OrdenesMantenimiento.Add(orden);
        return orden;
    }

    private async Task<IDbContextTransaction> BeginAsync()
    {
        await _gate.WaitAsync();
        await Task.Yield();
        return new Transaction(this);
    }

    private sealed class Transaction(FakePreventivaRepository owner) : IDbContextTransaction
    {
        private bool _disposed;
        public Guid TransactionId { get; } = Guid.NewGuid();
        public void Commit() => owner.Commits++;
        public Task CommitAsync(CancellationToken cancellationToken = default) { Commit(); return Task.CompletedTask; }
        public void Rollback() { }
        public Task RollbackAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public void Dispose() { if (!_disposed) { _disposed = true; owner._gate.Release(); } }
        public ValueTask DisposeAsync() { Dispose(); return ValueTask.CompletedTask; }
    }
}
