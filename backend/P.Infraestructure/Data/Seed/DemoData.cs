using P.Domain.Entities;
using static P.Infraestructure.Data.Seed.SeedIds;

namespace P.Infraestructure.Data.Seed;

/// <summary>Datos ficticios de desarrollo para una flota vehicular institucional.</summary>
internal static class DemoData
{
    public static List<Usuario> Personal(string? demoPassword)
    {
        if (string.IsNullOrWhiteSpace(demoPassword))
            throw new InvalidOperationException("Configura Seed:DemoPassword antes de crear los usuarios iniciales.");

        var usuarios = new List<Usuario>
        {
            new() { IdUsuario = 2, IdRol = SeedIds.RolCoordinadorTecnico, NombreCompleto = "Andrea Bogantes Solano", Login = "abogantes", Activo = true, FechaCreacion = new DateTime(2026, 1, 16, 7, 30, 0) },
            new() { IdUsuario = 3, IdRol = SeedIds.RolSolicitanteConsulta, NombreCompleto = "Carlos Méndez Rojas", Login = "cmendez", Activo = true, FechaCreacion = new DateTime(2026, 1, 16, 7, 35, 0) },
            new() { IdUsuario = 4, IdRol = SeedIds.RolSolicitanteConsulta, NombreCompleto = "Valeria Jiménez Mora", Login = "vjimenez", Activo = true, FechaCreacion = new DateTime(2026, 1, 20, 8, 10, 0) }
        };

        usuarios.ForEach(usuario =>
            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(demoPassword, workFactor: 12));
        return usuarios;
    }

    public static List<Activo> Activos() =>
    [
        Vehiculo(1, 2, SeedIds.EstadoActivoOperativo, "VEH-001", "Pickup Operaciones 01", "Pickup para supervisión de rutas y traslado de herramientas.", new DateTime(2022, 3, 15), 28500000m, "Toyota", "Hilux", "CL-482901", "8AJHA3CD4N1234501", 2022, "Diésel", "Plantel Central", "Alta", 48000m, 8000m),
        Vehiculo(2, 2, SeedIds.EstadoActivoOperativo, "VEH-002", "Pickup Operaciones 02", "Unidad de apoyo para mantenimiento de instalaciones regionales.", new DateTime(2021, 8, 2), 24800000m, "Nissan", "Frontier", "CL-482902", "3N6AD33A1MK123502", 2021, "Diésel", "Plantel Central", "Media", 62500m, 8000m),
        Vehiculo(3, 1, SeedIds.EstadoActivoOperativo, "VEH-003", "Sedán Administrativo 01", "Vehículo para visitas administrativas y mensajería ejecutiva.", new DateTime(2023, 1, 20), 17800000m, "Toyota", "Corolla", "BKR-190", "5YFB4MDE6PP123503", 2023, "Gasolina", "Sede San José", "Baja", 21000m, 10000m),
        Vehiculo(4, 3, SeedIds.EstadoActivoEnMantenimiento, "VEH-004", "Microbús Personal 01", "Microbús de transporte interno actualmente en revisión de frenos.", new DateTime(2020, 4, 11), 36500000m, "Hyundai", "H-1", "BUS-204", "KMJWA37HBLU123504", 2020, "Diésel", "Terminal Norte", "Alta", 91000m, 7500m),
        Vehiculo(5, 4, SeedIds.EstadoActivoOperativo, "VEH-005", "Autobús Ruta Norte", "Unidad de pasajeros asignada a la ruta institucional norte.", new DateTime(2019, 5, 9), 78500000m, "Yutong", "ZK6122", "BUS-305", "LZYTATE68K1234505", 2019, "Diésel", "Terminal Norte", "Alta", 184000m, 6000m),
        Vehiculo(6, 5, SeedIds.EstadoActivoFueraDeServicio, "VEH-006", "Camión Reparto 01", "Camión de distribución fuera de servicio por falla en el sistema de inyección.", new DateTime(2020, 11, 30), 42000000m, "Isuzu", "NPR", "C-154233", "JALC4W166L7123506", 2020, "Diésel", "Centro de Distribución", "Alta", 132000m, 7000m),
        Vehiculo(7, 5, SeedIds.EstadoActivoOperativo, "VEH-007", "Camión Reparto 02", "Unidad de distribución urbana de carga liviana.", new DateTime(2022, 7, 14), 46800000m, "Hino", "300", "C-154234", "JHHUCS3H2NK123507", 2022, "Diésel", "Centro de Distribución", "Media", 76000m, 7000m),
        Vehiculo(8, 6, SeedIds.EstadoActivoEnMantenimiento, "VEH-008", "Camión Pesado 01", "Cabezal en mantenimiento preventivo de motor y transmisión.", new DateTime(2018, 9, 1), 96000000m, "Freightliner", "Cascadia", "C-887710", "3AKJHHDR6JS123508", 2018, "Diésel", "Patio de Carga", "Critica", 356000m, 5000m),
        Vehiculo(9, 7, SeedIds.EstadoActivoOperativo, "VEH-009", "Motocicleta Mensajería 01", "Motocicleta para entrega de documentación en el GAM.", new DateTime(2024, 2, 18), 1850000m, "Honda", "CB190R", "M-908112", "9C2KC2210RR123509", 2024, "Gasolina", "Sede San José", "Media", 12500m, 4000m),
        Vehiculo(10, 7, SeedIds.EstadoActivoOperativo, "VEH-010", "Motocicleta Mensajería 02", "Motocicleta de respaldo para mensajería institucional.", new DateTime(2023, 6, 5), 1690000m, "Yamaha", "FZ 2.0", "M-908113", "ME1RG4327P0123510", 2023, "Gasolina", "Sede Heredia", "Baja", 18800m, 4000m),
        Vehiculo(11, 1, SeedIds.EstadoActivoOperativo, "VEH-011", "SUV Supervisión 01", "SUV para inspección de rutas y visitas a sedes regionales.", new DateTime(2022, 10, 7), 31500000m, "Hyundai", "Tucson", "BXR-411", "KM8J33A46NU123511", 2022, "Gasolina", "Sede Alajuela", "Media", 39500m, 10000m),
        Vehiculo(12, 3, SeedIds.EstadoActivoOperativo, "VEH-012", "Microbús Personal 02", "Unidad para traslados programados de personal entre sedes.", new DateTime(2021, 12, 1), 39700000m, "Toyota", "Hiace", "BUS-412", "JTFSX22P1M6123512", 2021, "Diésel", "Terminal Sur", "Alta", 80500m, 7500m)
    ];

    private static Activo Vehiculo(int id, int categoria, int estado, string codigo, string nombre, string descripcion,
        DateTime adquisicion, decimal costo, string marca, string modelo, string placa, string vin, int anio,
        string combustible, string ubicacion, string criticidad, decimal ultimoPreventivo, decimal intervalo) =>
        new()
        {
            IdActivo = id,
            IdCategoriaActivo = categoria,
            IdEstadoActivo = estado,
            Codigo = codigo,
            Nombre = nombre,
            Descripcion = descripcion,
            FechaAdquisicion = adquisicion,
            CostoReferencia = costo,
            FechaRegistro = new DateTime(2026, 1, 21),
            ImagenUrl = string.Empty,
            Marca = marca,
            Modelo = modelo,
            Placa = placa,
            Vin = vin,
            Anio = anio,
            TipoCombustible = combustible,
            Ubicacion = ubicacion,
            Criticidad = criticidad,
            KilometrajeUltimoPreventivo = ultimoPreventivo,
            IntervaloMantenimientoKilometros = intervalo
        };

    public static List<Tecnico> Tecnicos() =>
    [
        Tecnico(1, "3-101-456", "Sebastián Ramírez Vargas", "8811-2233", "sramirez@flotacr.local", true, 6500m),
        Tecnico(2, "3-102-789", "Daniela Jiménez Cruz", "8822-3344", "djimenez@flotacr.local", true, 6800m),
        Tecnico(3, "3-103-112", "Andrés Soto Brenes", "8833-4455", "asoto@flotacr.local", true, 6200m),
        Tecnico(4, "3-104-334", "Sofía Núñez Madrigal", "8844-5566", "snunez@flotacr.local", false, 7200m),
        Tecnico(5, "3-105-556", "Luis Gerardo Alfaro", "8855-6677", "lalfaro@flotacr.local", true, 5900m),
        Tecnico(6, "3-106-778", "Karla Jiménez Elizondo", "8866-7788", "kjimenez@flotacr.local", true, 6600m),
        Tecnico(7, "3-107-990", "Mauricio Ugalde Solano", "8877-8899", "mugalde@flotacr.local", false, 6400m),
        Tecnico(8, "3-108-204", "Paola Herrera Fonseca", "8888-9900", "pherrera@flotacr.local", true, 7000m)
    ];

    private static Tecnico Tecnico(int id, string identificacion, string nombre, string telefono, string correo, bool disponible, decimal tarifa) =>
        new() { IdTecnico = id, Identificacion = identificacion, NombreCompleto = nombre, Telefono = telefono, Correo = correo, Disponible = disponible, TarifaHora = tarifa, Activo = true };

    public static List<TecnicoEspecialidad> TecnicoEspecialidades() =>
    [
        TE(1, 1, "Avanzado", 2018), TE(1, 3, "Intermedio", 2020), TE(1, 4, "Intermedio", 2021),
        TE(2, 2, "Avanzado", 2018), TE(2, 6, "Intermedio", 2022),
        TE(3, 1, "Intermedio", 2021), TE(3, 5, "Avanzado", 2023),
        TE(4, 4, "Avanzado", 2017), TE(4, 1, "Avanzado", 2019),
        TE(5, 5, "Intermedio", 2022), TE(5, 3, "Intermedio", 2020),
        TE(6, 2, "Intermedio", 2021), TE(6, 6, "Avanzado", 2023),
        TE(7, 3, "Intermedio", 2019), TE(7, 4, "Básico", 2022),
        TE(8, 1, "Avanzado", 2020)
    ];

    private static TecnicoEspecialidad TE(int tecnico, int especialidad, string nivel, int anio) =>
        new() { IdTecnico = tecnico, IdEspecialidad = especialidad, NivelCertificacion = nivel, FechaObtencion = new DateTime(anio, 6, 15) };

    public static List<Repuesto> Repuestos() =>
    [
        Repuesto(1, "REP-001", "Filtro de Aceite", "Filtro de aceite para motores gasolina y diésel livianos.", "Unidad", 12m, 8m),
        Repuesto(2, "REP-002", "Filtro de Aire", "Filtro de aire de motor para servicio preventivo.", "Unidad", 6m, 10m),
        Repuesto(3, "REP-003", "Pastillas de Freno Delanteras", "Juego de pastillas semimetálicas para vehículos livianos.", "Juego", 4m, 6m),
        Repuesto(4, "REP-004", "Aceite de Motor 15W-40", "Aceite multigrado para motores diésel.", "Litro", 80m, 40m),
        Repuesto(5, "REP-005", "Batería 12V 70Ah", "Batería libre de mantenimiento para vehículos livianos.", "Unidad", 3m, 5m),
        Repuesto(6, "REP-006", "Llantas 215/75 R17.5", "Llanta comercial para camión liviano y microbús.", "Unidad", 10m, 8m),
        Repuesto(7, "REP-007", "Amortiguador Delantero", "Amortiguador reforzado para pickup de trabajo.", "Unidad", 7m, 4m),
        Repuesto(8, "REP-008", "Correa de Accesorios", "Correa para alternador y accesorios del motor.", "Unidad", 2m, 4m),
        Repuesto(9, "REP-009", "Refrigerante de Motor", "Refrigerante de larga duración premezclado.", "Galón", 16m, 8m),
        Repuesto(10, "REP-010", "Bombillo LED H4", "Bombillo LED homologado para faro principal.", "Unidad", 5m, 6m)
    ];

    private static Repuesto Repuesto(int id, string codigo, string nombre, string descripcion, string unidad, decimal stock, decimal minimo) =>
        new() { IdRepuesto = id, Codigo = codigo, Nombre = nombre, Descripcion = descripcion, UnidadMedida = unidad, StockActual = stock, StockMinimo = minimo };

    public static List<Proveedor> Proveedores() =>
    [
        Proveedor(1, "Auto Repuestos Central S.A.", "María José Fallas", "2298-7700", "ventas@autorepuestoscentral.cr", "La Uruca, San José", "Entrega en 48 horas y crédito a 30 días."),
        Proveedor(2, "Filtros y Lubricantes CR", "Jorge Ulate Solís", "2234-5566", "compras@filtrosylubricantes.cr", "Curridabat, San José", "Descuento por volumen en aceites y filtros."),
        Proveedor(3, "Frenos Seguros S.A.", "Alfonso Jiménez", "2266-2210", "ventas@frenosseguros.cr", "Heredia Centro", "Garantía de seis meses en componentes de freno."),
        Proveedor(4, "Llantas del Valle", "Gabriela Mora", "2277-4499", "info@llantasdelvalle.cr", "Escazú, San José", "Montaje y balanceo incluidos."),
        Proveedor(5, "Baterías y Eléctricos del Este", "Ricardo Brenes", "2519-3300", "cotizaciones@bateriaseste.cr", "San Pedro, Montes de Oca", "Prueba de batería y alternador sin costo."),
        Proveedor(6, "Repuestos Diésel de Costa Rica", "Melissa Corrales", "2533-1122", "pedidos@dieselcr.cr", "Cartago Centro", "Componentes de inyección con garantía de 12 meses."),
        Proveedor(7, "Importadora Automotriz Nacional", "Fernando Vega", "2456-7788", "ventas@importadoraauto.cr", "Belén, Heredia", "Repuestos originales y alternativos bajo pedido."),
        Proveedor(8, "Taller y Suministros Móviles", "Silvia Ramírez", "2291-6677", "servicio@suministrosmoviles.cr", "Alajuela Centro", "Entrega urgente en planteles del GAM." )
    ];

    private static Proveedor Proveedor(int id, string nombre, string contacto, string telefono, string correo, string direccion, string condiciones) =>
        new() { IdProveedor = id, Nombre = nombre, Contacto = contacto, Telefono = telefono, Correo = correo, Direccion = direccion, CondicionesGenerales = condiciones };

    public static List<RepuestoProveedor> RepuestoProveedores() =>
    [
        RP(1, 1, 6200m, 2), RP(1, 2, 5700m, 1), RP(2, 1, 8900m, 2), RP(2, 2, 8100m, 1),
        RP(3, 3, 38500m, 2), RP(3, 7, 34900m, 5), RP(4, 2, 5200m, 1), RP(4, 6, 5600m, 2),
        RP(5, 5, 74500m, 1), RP(5, 7, 69900m, 4), RP(6, 4, 96500m, 3), RP(6, 7, 89900m, 6),
        RP(7, 1, 52800m, 2), RP(7, 8, 48900m, 3), RP(8, 6, 27500m, 4), RP(8, 7, 24900m, 5),
        RP(9, 2, 9800m, 1), RP(9, 8, 9200m, 2), RP(10, 1, 14500m, 1), RP(10, 7, 12900m, 4)
    ];

    private static RepuestoProveedor RP(int repuesto, int proveedor, decimal precio, int dias) =>
        new() { IdRepuesto = repuesto, IdProveedor = proveedor, PrecioOfrecido = precio, TiempoEntregaDias = dias, Descripcion = "Oferta vigente para la flota institucional." };

    public static List<OrdenMantenimiento> Ordenes() =>
    [
        Orden(1, 1, 1, 3, "Servicio preventivo por cumplimiento de kilometraje.", "Media", new DateTime(2026, 7, 20)),
        Orden(2, 4, 2, 4, "Ruido y vibración al frenar; requiere revisión inmediata.", "Alta", new DateTime(2026, 8, 3),
            "Pastillas delanteras desgastadas. Se requiere cambio y prueba de frenado.",
            EstadoOrdenDiagnosticada, EstadoOrdenAprobada, EstadoOrdenEnEjecucion),
        Orden(3, 6, 6, 3, "Pérdida de potencia y humo excesivo en aceleración.", "Critica", new DateTime(2026, 9, 1),
            null, EstadoOrdenCancelada),
        Orden(4, 8, 1, 3, "Mantenimiento preventivo de motor y transmisión por kilometraje.", "Alta", new DateTime(2026, 9, 12),
            "Corresponde renovar lubricantes y filtros según el plan preventivo.",
            EstadoOrdenDiagnosticada, EstadoOrdenAprobada, EstadoOrdenEnEjecucion, EstadoOrdenEnEsperaDeRepuesto),
        Orden(5, 5, 9, 4, "Dos llantas alcanzaron el límite de desgaste permitido.", "Alta", new DateTime(2026, 9, 22),
            "Las dos llantas del eje trasero requieren sustitución.",
            EstadoOrdenDiagnosticada, EstadoOrdenAprobada),
        Orden(6, 9, 3, 3, "Balanceo programado para la motocicleta.", "Baja", new DateTime(2026, 10, 2),
            "La rueda delantera necesita ajuste de balanceo.",
            EstadoOrdenDiagnosticada, EstadoOrdenAprobada, EstadoOrdenEnEjecucion, EstadoOrdenCompletada),
        Orden(7, 7, 7, 4, "El aire acondicionado no enfría durante recorridos urbanos.", "Media", new DateTime(2026, 10, 6),
            "Se detectó una fuga de refrigerante en una conexión.", EstadoOrdenDiagnosticada),
        Orden(8, 1, 4, 4, "Testigo de batería encendido y dificultad de arranque.", "Alta", new DateTime(2026, 10, 9),
            "El aviso no se reprodujo y la batería pasó la prueba de carga.",
            EstadoOrdenDiagnosticada, EstadoOrdenRechazada),
        Orden(9, 2, 8, 3, "Golpeteo en suspensión delantera al circular por irregularidades.", "Media", new DateTime(2026, 10, 13)),
        Orden(10, 11, 10, 4, "Inspección técnica de seguridad previa a viaje regional.", "Baja", new DateTime(2026, 10, 15))
    ];

    public static List<LecturaUsoActivo> Lecturas() =>
    [
        Lectura(1, 2, new DateTime(2026, 10, 5), 68000m),
        Lectura(2, 2, new DateTime(2026, 10, 18), 70000m),
        Lectura(3, 9, new DateTime(2026, 10, 6), 12500m),
        Lectura(4, 12, new DateTime(2026, 10, 18), 88500m)
    ];

    private static LecturaUsoActivo Lectura(int id, int activo, DateTime fecha, decimal kilometraje) =>
        new() { IdLecturaUsoActivo = id, IdActivo = activo, IdUsuarioRegistro = 1, FechaLectura = fecha, KilometrajeAcumulado = kilometraje };

    private static OrdenMantenimiento Orden(int id, int activo, int tipo, int usuario, string motivo,
        string prioridad, DateTime solicitud, string? diagnostico = null, params int[] cambios)
    {
        var orden = new OrdenMantenimiento
        {
            IdOrdenMantenimiento = id,
            IdActivo = activo,
            IdTipoMantenimiento = tipo,
            IdEstadoOrden = EstadoOrdenSolicitada,
            IdUsuarioSolicitante = usuario,
            Codigo = $"ORD-{solicitud.Year}-{id:D4}",
            Motivo = motivo,
            Prioridad = prioridad,
            FechaSolicitud = solicitud,
            Diagnostico = diagnostico
        };

        for (var i = 0; i < cambios.Length; i++)
        {
            var estado = cambios[i];
            var fecha = solicitud.AddDays(i + 1).AddHours(9);
            var idHistorial = id * 10 + i + 1;
            orden.HistorialesEstadoOrden.Add(new HistorialEstadoOrden
            {
                IdHistorialEstadoOrden = idHistorial,
                IdEstadoAnterior = orden.IdEstadoOrden,
                IdEstadoNuevo = estado,
                IdUsuario = estado is EstadoOrdenAprobada or EstadoOrdenRechazada ? 1 : 2,
                FechaCambio = fecha
            });
            orden.IdEstadoOrden = estado;

            if (estado == EstadoOrdenAprobada)
                orden.FechaProgramada = fecha.AddDays(1);
            if (estado is EstadoOrdenCompletada or EstadoOrdenCancelada)
                orden.FechaCierre = fecha;
            if (estado is EstadoOrdenEnEjecucion or EstadoOrdenCompletada)
            {
                var inicio = estado == EstadoOrdenEnEjecucion;
                orden.HistorialesEstadoActivoCausados.Add(new HistorialEstadoActivo
                {
                    IdHistorialEstadoActivo = idHistorial,
                    IdActivo = activo,
                    IdEstadoAnterior = inicio ? EstadoActivoOperativo : EstadoActivoEnMantenimiento,
                    IdEstadoNuevo = inicio ? EstadoActivoEnMantenimiento : EstadoActivoOperativo,
                    IdUsuario = 2,
                    FechaCambio = fecha
                });
            }
            if (estado == EstadoOrdenEnEsperaDeRepuesto)
                orden.RepuestosPendientesOrden.Add(new RepuestoPendienteOrden
                {
                    IdRepuestoPendienteOrden = id,
                    IdRepuesto = 2,
                    CantidadPendiente = 8m,
                    FechaSolicitud = fecha,
                    Estado = "Pendiente"
                });
        }

        return orden;
    }
}
