using System.Data.Common;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using P.Application.Interfaces;
using P.Domain.DTO;
using P.Domain.Entities;
using P.Infraestructure.Data;
using P.Infraestructure.Implementation;

public static class EntradaStockChecks
{
    private const decimal Maximo = 9999999999999999.99m;

    public static async Task RunAsync(HttpClient client, IServiceProvider services, FakeInventarioData data,
        IJwtTokenService tokens, Action<bool, string> check)
    {
        var admin = tokens.CreateToken(1, "admin", "Admin", "Administrador").Token;
        var coordinador = tokens.CreateToken(2, "coordinador", "Coordinador", "Coordinador/Técnico").Token;
        var solicitante = tokens.CreateToken(3, "solicitante", "Solicitante", "Solicitante/Consulta").Token;
        var original = new Repuesto { IdRepuesto = 80, Codigo = "REP-080", Nombre = "Filtro", Descripcion = "Filtro de aceite",
            UnidadMedida = "Unidad", StockActual = 5m, StockMinimo = 2m };
        data.Repuestos[80] = original;
        data.Proveedores[81] = new Proveedor { IdProveedor = 81, Nombre = "Proveedor" };
        var relacion = new RepuestoProveedor { IdRepuesto = 80, IdProveedor = 81, PrecioOfrecido = 10m, TiempoEntregaDias = 3 };
        data.Relaciones.Add(relacion);
        async Task<(int Status, JsonElement Body)> Post(object? payload, string? token, int id = 80)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"api/Repuestos/{id}/entrada-stock") { Content = JsonContent.Create(payload) };
            if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request);
            return ((int)response.StatusCode, JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.Clone());
        }
        try
        {
            var valid = await Post(new { Cantidad = 10 }, admin);
            check(valid.Status == 200 && valid.Body.GetProperty("data").GetProperty("stockActual").GetDecimal() == 15m,
                $"Entrada: debe sumar 5 + 10, no reemplazar: {valid.Body}");
            var detail = valid.Body.GetProperty("data");
            check(detail.GetProperty("stockMinimo").GetDecimal() == 2m && detail.GetProperty("codigo").GetString() == original.Codigo
                && detail.GetProperty("nombre").GetString() == original.Nombre && detail.GetProperty("descripcion").GetString() == original.Descripcion
                && detail.GetProperty("unidadMedida").GetString() == original.UnidadMedida
                && detail.GetProperty("cantidadProveedores").GetInt32() == 1 && data.Relaciones.Contains(relacion), "Entrada: modificó otros datos.");
            var writes = data.Writes;
            foreach (var payload in new object?[] { new { Cantidad = 0m }, new { Cantidad = -1m }, new { Cantidad = 0.001m },
                new { Cantidad = 1.234m }, new { Cantidad = Maximo + 0.01m }, new { Cantidad = decimal.MaxValue },
                new { }, null, new { Cantidad = "invalida" } })
            {
                var invalid = await Post(payload, admin);
                check(invalid.Status == 400, $"Entrada: aceptó cantidad inválida {JsonSerializer.Serialize(payload)}.");
                check(data.Writes == writes && data.Repuestos[80].StockActual == 15m, "Entrada: entrada inválida alteró stock.");
            }
            check((await Post(new { Cantidad = 1 }, admin, 0)).Status == 400, "Entrada: aceptó ID cero.");
            check((await Post(new { Cantidad = 1 }, admin, 99999)).Status == 404, "Entrada: repuesto ausente no devuelve 404.");
            check((await Post(new { Cantidad = 1 }, null)).Status == 401, "Entrada: aceptó usuario anónimo.");
            check((await Post(new { Cantidad = 1 }, "token-invalido")).Status == 401, "Entrada: aceptó token inválido.");
            foreach (var token in new[] { coordinador, solicitante })
                check((await Post(new { Cantidad = 1 }, token)).Status == 403, "Entrada: aceptó rol sin permiso.");
            check(data.Writes == writes, "Entrada: petición no autorizada modificó inventario.");
            var decimalInput = await Post(new { Cantidad = 0.01m, StockMinimo = 999, Nombre = "Alterado", StockActual = 0 }, admin);
            check(decimalInput.Status == 200 && data.Repuestos[80].StockActual == 15.01m && data.Repuestos[80].StockMinimo == 2m
                && data.Repuestos[80].Nombre == original.Nombre, "Entrada: precisión válida o protección de campos incorrecta.");

            // Dos solicitudes HTTP usan contextos EF distintos y ejecutan el UPDATE real;
            // el interceptor simula la ejecución atómica de SQL Server sin abrir conexiones.
            var concurrent = await Task.WhenAll(Post(new { Cantidad = 10m }, admin), Post(new { Cantidad = 20m }, admin));
            check(concurrent.All(r => r.Status == 200) && data.Repuestos[80].StockActual == 45.01m,
                "Entrada: se perdió una suma concurrente.");
            data.Repuestos[80].StockActual = Maximo - 0.01m;
            var limit = await Task.WhenAll(Post(new { Cantidad = 0.01m }, admin), Post(new { Cantidad = 0.01m }, admin));
            check(limit.Count(r => r.Status == 200) == 1 && limit.Count(r => r.Status == 409) == 1
                && data.Repuestos[80].StockActual == Maximo, "Entrada: concurrencia superó el límite decimal.");
            var overflow = await Post(new { Cantidad = 1 }, admin);
            check(overflow.Status == 409 && overflow.Body.GetProperty("codigo").GetString() == "LIMITE_STOCK"
                && data.Repuestos[80].StockActual == Maximo, "Entrada: límite sin 409 o stock alterado.");
            using var scope = services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IRepuestoService>();
            foreach (var cantidad in new decimal?[] { null, 0, -1, 0.001m, 1.234m, Maximo + 0.01m })
                check((await service.RegistrarEntradaStockAsync(80, new RepuestoEntradaStockDto { Cantidad = cantidad })).Status == 400,
                    "Entrada: Application no valida cantidad.");
            check((await service.RegistrarEntradaStockAsync(-1, new RepuestoEntradaStockDto { Cantidad = 1 })).Status == 400,
                "Entrada: Application no valida ID.");
        }
        finally { data.Repuestos.Remove(80); data.Proveedores.Remove(81); data.Relaciones.Remove(relacion); }
    }

    public static async Task<bool> EjecutarActualizacionAsync(FakeInventarioData data, int id, decimal cantidad, CancellationToken ct)
    {
        var command = new AtomicUpdate(data);
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=unused;Database=unused;Integrated Security=true;TrustServerCertificate=true")
            .AddInterceptors(new SuppressConnection(), command).Options;
        await using var context = new AppDbContext(options);
        var result = await new RepuestoRepository(context).RegistrarEntradaStockAsync(id, cantidad, ct);
        if (command.Commands != 1 || context.ChangeTracker.Entries().Any())
            throw new InvalidOperationException("Entrada: se requiere un solo UPDATE sin tracking.");
        return result;
    }
    private sealed class SuppressConnection : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(DbConnection connection, ConnectionEventData eventData,
            InterceptionResult result, CancellationToken cancellationToken = default) => ValueTask.FromResult(InterceptionResult.Suppress());
    }
    private sealed class AtomicUpdate(FakeInventarioData data) : DbCommandInterceptor
    {
        public int Commands;
        public override async ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command, CommandEventData eventData,
            InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            Commands++;
            var sql = command.CommandText;
            if (!Regex.IsMatch(sql, @"SET \[r\]\.\[StockActual\] = \[r\]\.\[StockActual\] \+ @")
                || !Regex.IsMatch(sql, @"WHERE \[r\]\.\[IdRepuesto\] = @") || !sql.Contains("[r].[StockActual] <= @")
                || sql.Contains("BEGIN TRANSACTION") || sql.Contains("SELECT") || sql.Contains("[StockMinimo]"))
                throw new InvalidOperationException("Entrada: SQL sin suma atómica, filtro o límite, o con cambios adicionales: " + sql);
            var parameters = command.Parameters.Cast<DbParameter>().ToArray();
            object Parameter(string pattern) => parameters.Single(p => p.ParameterName == Regex.Match(sql, pattern).Groups[1].Value).Value!;
            var id = (int)Parameter(@"\[IdRepuesto\] = (@\w+)");
            var cantidad = (decimal)Parameter(@"\[StockActual\] \+ (@\w+)");
            var limite = (decimal)Parameter(@"\[StockActual\] <= (@\w+)");
            if (limite != Maximo - cantidad) throw new InvalidOperationException("Entrada: límite SQL incorrecto.");
            await Task.Yield();
            lock (data)
            {
                if (!data.Repuestos.TryGetValue(id, out var repuesto) || repuesto.StockActual > limite)
                    return InterceptionResult<int>.SuppressWithResult(0);
                repuesto.StockActual += cantidad;
                data.Writes++;
                return InterceptionResult<int>.SuppressWithResult(1);
            }
        }
    }
}
