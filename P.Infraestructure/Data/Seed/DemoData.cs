using Microsoft.AspNetCore.Identity;
using P.Domain.Entities;

namespace P.Infraestructure.Data.Seed;

/// <summary>
/// DATOS OPERATIVOS FICTICIOS PARA DESARROLLO. Solo los usa DevelopmentSeeder.
///
/// CONTEXTO ELEGIDO: mantenimiento de maquinaria industrial de una planta
/// manufacturera en el Gran Area Metropolitana de Costa Rica.
///
/// Convenciones:
///  - Las llaves Id* son ValueGeneratedNever en AppDbContext: se asignan aqui.
///  - Las FK a catalogos usan los IDs estables definidos con HasData (SeedIds).
///  - Codigo de activo:   ACT-{categoria 2 digitos}-{secuencia 3 digitos}
///  - Codigo de repuesto:  REP-{secuencia 3 digitos}
///  - Codigo de orden:     ORD-2026-{secuencia 4 digitos}
///
/// CASOS BORDE INCLUIDOS A PROPOSITO (rubro B6):
///  - 3 activos en estado distinto de Operativo.
///  - El tecnico 1 (Sebastian Ramirez) tiene 3 especialidades.
///  - 4 repuestos con StockActual menor que StockMinimo.
///  - 1 activo con mas de una orden de mantenimiento.
/// </summary>
internal static class DemoData
{
    // =====================================================================
    // USUARIOS
    // El Id 1 ("admin") lo crea MasterSeeder en todos los ambientes.
    // =====================================================================
    public static List<Usuario> Personal(string? demoPassword)
    {
        if (string.IsNullOrWhiteSpace(demoPassword))
            throw new InvalidOperationException("Configura Seed:DemoPassword en User Secrets (Development) o en una variable de entorno antes de crear los usuarios iniciales.");

        var hasher = new PasswordHasher<Usuario>();
        var usuarios = new List<Usuario>
        {
            new Usuario
            {
                IdUsuario = 2,
                IdRol = SeedIds.RolSupervisor,
                NombreCompleto = "Marta Espinoza Quesada",
                Login = "mespinoza",
                Activo = true,
                FechaCreacion = new DateTime(2026, 1, 16, 7, 30, 0)
            },
            new Usuario
            {
                IdUsuario = 3,
                IdRol = SeedIds.RolTecnico,
                NombreCompleto = "Carlos Alberto Vega Hidalgo",
                Login = "cvega",
                Activo = true,
                FechaCreacion = new DateTime(2026, 1, 16, 7, 35, 0)
            },
            new Usuario
            {
                IdUsuario = 4,
                IdRol = SeedIds.RolTecnico,
                NombreCompleto = "Yendry Carvajal Zamora",
                Login = "ycarvajal",
                Activo = true,
                FechaCreacion = new DateTime(2026, 1, 20, 8, 10, 0)
            }
        };

        usuarios.ForEach(u => u.PasswordHash = hasher.HashPassword(u, demoPassword));
        return usuarios;
    }

    // =====================================================================
    // ACTIVOS  (modulo C - 10 registros)
    // =====================================================================
    public static List<Activo> Activos() =>
    [
        new Activo
        {
            IdActivo = 1,
            IdCategoriaActivo = 2,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-02-001",
            Nombre = "Centro de Maquinado Vertical Haas VF-4",
            Descripcion = "Centro de mecanizado vertical de 4 ejes con husillo de 12000 rpm y cambiador automatico de 20 herramientas.",
            FechaAdquisicion = new DateTime(2021, 3, 15),
            CostoReferencia = 185000m,
            ImagenUrl = "/imagenes/activos/act-02-001.jpg",
            Marca = "Haas Automation",
            Modelo = "VF-4SS",
            NumeroSerie = "HM-88421",
            Ubicacion = "Planta 1, Nave A, Estacion 2",
            Criticidad = "Alta",
            HorasUsoUltimoPreventivo = 1240m,
            IntervaloMantenimientoHoras = 200m
        },
        new Activo
        {
            IdActivo = 2,
            IdCategoriaActivo = 2,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-02-002",
            Nombre = "Centro de Maquinado DMG Mori NHX 5000",
            Descripcion = "Centro horizontal de 4 ejes con pool de 30 herramientas y carga frontal para produccion en serie.",
            FechaAdquisicion = new DateTime(2022, 8, 2),
            CostoReferencia = 320000m,
            ImagenUrl = "/imagenes/activos/act-02-002.jpg",
            Marca = "DMG Mori",
            Modelo = "NHX 5000",
            NumeroSerie = "DM-19077",
            Ubicacion = "Planta 1, Nave A, Estacion 5",
            Criticidad = "Alta",
            HorasUsoUltimoPreventivo = 860m,
            IntervaloMantenimientoHoras = 200m
        },
        new Activo
        {
            IdActivo = 3,
            IdCategoriaActivo = 3,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-03-001",
            Nombre = "Compresor de Tornillo Atlas Copco GA-75",
            Descripcion = "Compresor de tornillo rotativo de 75 HP que alimenta la red de aire comprimido de la Nave A.",
            FechaAdquisicion = new DateTime(2019, 5, 27),
            CostoReferencia = 68000m,
            ImagenUrl = "/imagenes/activos/act-03-001.jpg",
            Marca = "Atlas Copco",
            Modelo = "GA-75 VSD+",
            NumeroSerie = "AC-551203",
            Ubicacion = "Planta 1, Cuarto de compresores",
            Criticidad = "Critica",
            HorasUsoUltimoPreventivo = 3120m,
            IntervaloMantenimientoHoras = 400m
        },
        new Activo
        {
            IdActivo = 4,
            IdCategoriaActivo = 5,
            // CASO BORDE: estado distinto de Operativo
            IdEstadoActivo = SeedIds.EstadoActivoEnMantenimiento,
            Codigo = "ACT-05-001",
            Nombre = "Horno de Tratamiento Termico TT-1600",
            Descripcion = "Horno de temple con control de temperatura en 5 zonas y aturdimiento con aceite.",
            FechaAdquisicion = new DateTime(2018, 11, 9),
            CostoReferencia = 142000m,
            ImagenUrl = "/imagenes/activos/act-05-001.jpg",
            Marca = "Thermal Process",
            Modelo = "TT-1600",
            NumeroSerie = "TP-77341",
            Ubicacion = "Planta 2, Nave C, Estacion 1",
            Criticidad = "Alta",
            HorasUsoUltimoPreventivo = 4180m,
            IntervaloMantenimientoHoras = 500m
        },
        new Activo
        {
            IdActivo = 5,
            IdCategoriaActivo = 6,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-06-001",
            Nombre = "Transportador de Banda Interroll 1200 mm",
            Descripcion = "Cinta transportadora modular de 18 metros para el traslado de piezas entre el torno y el area de acabado.",
            FechaAdquisicion = new DateTime(2020, 2, 20),
            CostoReferencia = 41500m,
            ImagenUrl = "/imagenes/activos/act-06-001.jpg",
            Marca = "Interroll",
            Modelo = "MCP 1200",
            NumeroSerie = "IN-20993",
            Ubicacion = "Planta 1, Nave A, pasillo central",
            Criticidad = "Media",
            HorasUsoUltimoPreventivo = 970m,
            IntervaloMantenimientoHoras = 150m
        },
        new Activo
        {
            IdActivo = 6,
            IdCategoriaActivo = 8,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-08-001",
            Nombre = "Torno Mecanico Monarch 1330",
            Descripcion = "Torno paralelo de 13 pulgadas con avance automatico de husillo y torreta indexada de 4 posiciones.",
            FechaAdquisicion = new DateTime(2017, 7, 14),
            CostoReferencia = 56000m,
            ImagenUrl = "/imagenes/activos/act-08-001.jpg",
            Marca = "Monarch",
            Modelo = "1330 MS",
            NumeroSerie = "MN-30871",
            Ubicacion = "Planta 1, Nave B, Estacion 3",
            Criticidad = "Media",
            HorasUsoUltimoPreventivo = 2740m,
            IntervaloMantenimientoHoras = 220m
        },
        new Activo
        {
            IdActivo = 7,
            IdCategoriaActivo = 10,
            // CASO BORDE: estado distinto de Operativo
            IdEstadoActivo = SeedIds.EstadoActivoFueraDeServicio,
            Codigo = "ACT-10-001",
            Nombre = "Generador Cummins C500",
            Descripcion = "Grupo electrógeno de 500 kVA para continuidad operativa; bloqueado por falla en el arrancador.",
            FechaAdquisicion = new DateTime(2016, 4, 30),
            CostoReferencia = 98000m,
            ImagenUrl = "/imagenes/activos/act-10-001.jpg",
            Marca = "Cummins",
            Modelo = "C500D5",
            NumeroSerie = "CU-881204",
            Ubicacion = "Planta 2, Casa de maquinas",
            Criticidad = "Critica",
            HorasUsoUltimoPreventivo = 2260m,
            IntervaloMantenimientoHoras = 350m
        },
        new Activo
        {
            IdActivo = 8,
            IdCategoriaActivo = 4,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-04-001",
            Nombre = "Bomba Hidraulica Bosch Rexroth ABPAC",
            Descripcion = "Unidad de potencia hidraulica de 30 L/min que alimenta la prensa de embutido de 150 toneladas.",
            FechaAdquisicion = new DateTime(2023, 1, 12),
            CostoReferencia = 37500m,
            ImagenUrl = "/imagenes/activos/act-04-001.jpg",
            Marca = "Bosch Rexroth",
            Modelo = "ABPAC-30",
            NumeroSerie = "BR-447120",
            Ubicacion = "Planta 2, Nave C, Estacion 3",
            Criticidad = "Alta",
            HorasUsoUltimoPreventivo = 430m,
            IntervaloMantenimientoHoras = 300m
        },
        new Activo
        {
            IdActivo = 9,
            IdCategoriaActivo = 7,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-07-001",
            Nombre = "Rectificadora de Superficie Doall",
            Descripcion = "Rectificadora de superficie para acabado plano de bancada con capacidad de 600 x 300 mm.",
            FechaAdquisicion = new DateTime(2019, 9, 3),
            CostoReferencia = 29500m,
            ImagenUrl = "/imagenes/activos/act-07-001.jpg",
            Marca = "Doall",
            Modelo = "D-600-30",
            NumeroSerie = "DO-112480",
            Ubicacion = "Planta 1, Nave B, Estacion 6",
            Criticidad = "Baja",
            HorasUsoUltimoPreventivo = 610m,
            IntervaloMantenimientoHoras = 260m
        },
        new Activo
        {
            IdActivo = 10,
            IdCategoriaActivo = 9,
            // CASO BORDE: estado distinto de Operativo
            IdEstadoActivo = SeedIds.EstadoActivoDadoDeBaja,
            Codigo = "ACT-09-001",
            Nombre = "Sierra Automatica Kasto KKS 400",
            Descripcion = "Sierra de cinta automatica para perfiles de acero; sustituida en el 2025 por la Kasto KKS 520.",
            FechaAdquisicion = new DateTime(2015, 6, 18),
            CostoReferencia = 18500m,
            ImagenUrl = "/imagenes/activos/act-09-001.jpg",
            Marca = "Kasto",
            Modelo = "KKS 400",
            NumeroSerie = "KS-771209",
            Ubicacion = "Planta 2, Nave D, almacen de equipos",
            Criticidad = "Baja",
            HorasUsoUltimoPreventivo = 3980m,
            IntervaloMantenimientoHoras = 180m
        }
    ];

    // =====================================================================
    // TECNICOS  (modulo E - 8 registros)
    // =====================================================================
    public static List<Tecnico> Tecnicos() =>
    [
        new Tecnico { IdTecnico = 1, Identificacion = "3-101-456", NombreCompleto = "Sebastian Ramirez Vargas",  Telefono = "8811-2233", Correo = "sramirez@maquinaria.cr",  Disponible = true,  TarifaHora = 4500m, Activo = true },
        new Tecnico { IdTecnico = 2, Identificacion = "3-102-789", NombreCompleto = "Daniela Jimenez Cruz",      Telefono = "8822-3344", Correo = "djimenez@maquinaria.cr",  Disponible = true,  TarifaHora = 4800m, Activo = true },
        new Tecnico { IdTecnico = 3, Identificacion = "3-103-112", NombreCompleto = "Andres Soto Brenes",        Telefono = "8833-4455", Correo = "asoto@maquinaria.cr",    Disponible = true,  TarifaHora = 4200m, Activo = true },
        new Tecnico { IdTecnico = 4, Identificacion = "3-104-334", NombreCompleto = "Sofia Nunez Madrigal",     Telefono = "8844-5566", Correo = "snunez@maquinaria.cr",   Disponible = false, TarifaHora = 5200m, Activo = true },
        new Tecnico { IdTecnico = 5, Identificacion = "3-105-556", NombreCompleto = "Luis Gerardo Alfaro",      Telefono = "8855-6677", Correo = "lalfaro@maquinaria.cr",   Disponible = true,  TarifaHora = 3900m, Activo = true },
        new Tecnico { IdTecnico = 6, Identificacion = "3-106-778", NombreCompleto = "Karla Jimenez Elizondo",    Telefono = "8866-7788", Correo = "kjimenez@maquinaria.cr",  Disponible = true,  TarifaHora = 4600m, Activo = true },
        new Tecnico { IdTecnico = 7, Identificacion = "3-107-990", NombreCompleto = "Mauricio Ugalde Solano",    Telefono = "8877-8899", Correo = "mugalde@maquinaria.cr",   Disponible = false, TarifaHora = 4100m, Activo = true },
        new Tecnico { IdTecnico = 8, Identificacion = "3-108-204", NombreCompleto = "Paola Herrera Fonseca",     Telefono = "8888-9900", Correo = "pherrera@maquinaria.cr",  Disponible = true,  TarifaHora = 5000m, Activo = true }
    ];

    // =====================================================================
    // RELACION N:N  TECNICO - ESPECIALIDAD
    // Atributos propios de la tabla puente: nivel y fecha de obtencion.
    // El tecnico 1 tiene 3 especialidades: CASO BORDE.
    // =====================================================================
    public static List<TecnicoEspecialidad> TecnicoEspecialidades() =>
    [
        new TecnicoEspecialidad { IdTecnico = 1, IdEspecialidad = 1,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2019, 3, 12) },
        new TecnicoEspecialidad { IdTecnico = 1, IdEspecialidad = 3,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2020, 7, 1) },
        new TecnicoEspecialidad { IdTecnico = 1, IdEspecialidad = 8,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2021, 2, 15) },

        new TecnicoEspecialidad { IdTecnico = 2, IdEspecialidad = 2,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2018, 11, 5) },
        new TecnicoEspecialidad { IdTecnico = 2, IdEspecialidad = 8,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2022, 5, 20) },

        new TecnicoEspecialidad { IdTecnico = 3, IdEspecialidad = 1,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2021, 9, 10) },
        new TecnicoEspecialidad { IdTecnico = 3, IdEspecialidad = 9,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2023, 3, 14) },

        new TecnicoEspecialidad { IdTecnico = 4, IdEspecialidad = 4,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2017, 6, 30) },
        new TecnicoEspecialidad { IdTecnico = 4, IdEspecialidad = 5,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2019, 1, 22) },

        new TecnicoEspecialidad { IdTecnico = 5, IdEspecialidad = 3,  NivelCertificacion = "Tecnico Basico",     FechaObtencion = new DateTime(2022, 8, 8) },
        new TecnicoEspecialidad { IdTecnico = 5, IdEspecialidad = 1,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2020, 10, 5) },

        new TecnicoEspecialidad { IdTecnico = 6, IdEspecialidad = 2,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2021, 4, 18) },
        new TecnicoEspecialidad { IdTecnico = 6, IdEspecialidad = 10, NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2023, 11, 2) },

        new TecnicoEspecialidad { IdTecnico = 7, IdEspecialidad = 6,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2019, 9, 9) },
        new TecnicoEspecialidad { IdTecnico = 7, IdEspecialidad = 5,  NivelCertificacion = "Tecnico Basico",     FechaObtencion = new DateTime(2022, 12, 1) },

        new TecnicoEspecialidad { IdTecnico = 8, IdEspecialidad = 7,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2020, 2, 17) }
    ];

    // =====================================================================
    // REPUESTOS  (modulo F - 10 registros, 4 con stock bajo el minimo)
    // =====================================================================
    public static List<Repuesto> Repuestos() =>
    [
        new Repuesto { IdRepuesto = 1,  Codigo = "REP-001", Nombre = "Rodamiento SKF 6205-2RS",          Descripcion = "Rodamiento de bolas rigido a dos filas para alta velocidad.",              UnidadMedida = "Unidad",    StockActual = 24m, StockMinimo = 10m },
        new Repuesto { IdRepuesto = 2,  Codigo = "REP-002", Nombre = "Correa Dentada Gates 8M-1600",     Descripcion = "Correa dentada de 8 mm de paso y 1600 mm de longitud, perfil estandar.",  UnidadMedida = "Unidad",    StockActual = 3m,  StockMinimo = 8m },
        new Repuesto { IdRepuesto = 3,  Codigo = "REP-003", Nombre = "Filtro de Aire Atlas Copto 1613",   Descripcion = "Filtro de aire para los compresores de tornillo de la serie GA.",          UnidadMedida = "Unidad",    StockActual = 12m, StockMinimo = 6m },
        new Repuesto { IdRepuesto = 4,  Codigo = "REP-004", Nombre = "Banda Transportadora Habasit 1200", Descripcion = "Banda modular de 1200 mm de ancho con tacos de poliuretano y uniniones ocultas.", UnidadMedida = "Metro", StockActual = 45m, StockMinimo = 20m },
        new Repuesto { IdRepuesto = 5,  Codigo = "REP-005", Nombre = "Aceite Hidraulico ISO 46",          Descripcion = "Aceite hidraulico antidesgaste de 150 cSt a 40 grados Celsius.",         UnidadMedida = "Galon",     StockActual = 6m,  StockMinimo = 15m },
        new Repuesto { IdRepuesto = 6,  Codigo = "REP-006", Nombre = "Electrodo ER70S-6 de 1.2 mm",      Descripcion = "Electrodo de acero inoxidable austenitico para soldadura con proteccion.", UnidadMedida = "Kilogramo", StockActual = 18m, StockMinimo = 10m },
        new Repuesto { IdRepuesto = 7,  Codigo = "REP-007", Nombre = "Fusible HRC de 20 A",               Descripcion = "Fusible de cartucho de alta capacidad interruptiva para tableros de 400 V.", UnidadMedida = "Unidad", StockActual = 2m, StockMinimo = 25m },
        new Repuesto { IdRepuesto = 8,  Codigo = "REP-008", Nombre = "Sensor Inductivo M18 PNP",          Descripcion = "Sensor de proximidad inductivo, salida PNP normalmente abierta, 8 mm.",  UnidadMedida = "Unidad",    StockActual = 9m,  StockMinimo = 5m },
        new Repuesto { IdRepuesto = 9,  Codigo = "REP-009", Nombre = "Reten Mecanico 35x52x7",           Descripcion = "Reten mecanico de doble labio para husillo de 35 mm de diametro.",       UnidadMedida = "Unidad",    StockActual = 30m, StockMinimo = 12m },
        new Repuesto { IdRepuesto = 10, Codigo = "REP-010", Nombre = "Refrigerante R-134a",               Descripcion = "Refrigerante para sistemas de compresion de media presion.",               UnidadMedida = "Galon",     StockActual = 4m,  StockMinimo = 6m }
    ];

    // =====================================================================
    // PROVEEDORES  (modulo F - 8 registros)
    // =====================================================================
    public static List<Proveedor> Proveedores() =>
    [
        new Proveedor { IdProveedor = 1, Nombre = "Bodegas Industriales S.A.",       Contacto = "Maria Jose Fallas Bermudez",  Telefono = "2298-7700", Correo = "ventas@bodegasindustriales.cr",    Direccion = "Zona Industrial Pavones, San Jose",        CondicionesGenerales = "Entrega en 48 horas en San Jose. Credito a 30 dias. Descuento del 5% en compras mayores a 500 000 colones." },
        new Proveedor { IdProveedor = 2, Nombre = "Importaciones Metalicas",         Contacto = "Jorge Alberto Ulate Solis",    Telefono = "2234-5566", Correo = "compras@importacionesmetalicas.cr", Direccion = "Parque Industrial Zarcero, Alajuela",     CondicionesGenerales = "Precios en dolares ajustados al tipo de cambio. Entrega de 5 a 7 dias habiles." },
        new Proveedor { IdProveedor = 3, Nombre = "Suministros Electricos del Este",  Contacto = "Alfonso Jimenez Barahona",     Telefono = "2266-2210", Correo = "proyectos@seelectricosdeleste.cr",  Direccion = "Calle 14, Curridabat, San Jose",          CondicionesGenerales = "Asesoria tecnica sin costo. Entrega inmediata en San Jose y 24 horas en el Gran Area Metropolitana." },
        new Proveedor { IdProveedor = 4, Nombre = "Refractarios y Hornos S.A.",       Contacto = "Gabriela Mora Zuniga",         Telefono = "2277-4499", Correo = "info@refractariosyhornos.cr",         Direccion = "Zona Industrial Santa Rosa, Escazu",     CondicionesGenerales = "Suministro e instalacion de refractarios. Garantia de 12 meses en mano de obra." },
        new Proveedor { IdProveedor = 5, Nombre = "Rodamientos y Transmisiones",     Contacto = "Ricardo Brenes Umana",         Telefono = "2519-3300", Correo = "cotizaciones@rodtransmisiones.cr",   Direccion = "Avenida Multiples, La Uruca",            CondicionesGenerales = "Entrega en 3 dias para producto en piso. Sin credito para clientes nuevos." },
        new Proveedor { IdProveedor = 6, Nombre = "Lubricantes del Caribe",          Contacto = "Melissa Corrales Arias",       Telefono = "2533-1122", Correo = "pedidos@lubricantescaribe.cr",        Direccion = "Parque Industrial Lindora, Cartago",     CondicionesGenerales = "Entrega programada en ruta cada dos semanas. Tanques de 200 litros a precio de tanque." },
        new Proveedor { IdProveedor = 7, Nombre = "Neumatica Internacional",         Contacto = "Fernando Joaquin Vega",       Telefono = "2456-7788", Correo = "ventas@neumaticainternacional.cr",    Direccion = "Zona Industrial Belen, Heredia",        CondicionesGenerales = "Inventario permanente de los modelos mas usados. Entrega en 24 horas dentro del GAM." },
        new Proveedor { IdProveedor = 8, Nombre = "Equipos de Refrigeracion S.A.",   Contacto = "Silvia Ramirez Fonseca",       Telefono = "2291-6677", Correo = "servicio@equiposrefrigeracion.cr",    Direccion = "Avenida Central 5, Escazu",            CondicionesGenerales = "Servicio tecnico en sitio con tecnico certificado. Contrato anual de mantenimiento preventivo." }
    ];

    // =====================================================================
    // RELACION N:N  REPUESTO - PROVEEDOR
    // Atributos propios de la tabla puente: precio y tiempo de entrega.
    // =====================================================================
    public static List<RepuestoProveedor> RepuestoProveedores() =>
    [
        new RepuestoProveedor { IdRepuesto = 1,  IdProveedor = 5, PrecioOfrecido = 7450m, TiempoEntregaDias = 3, Descripcion = "Rodamiento original SKF con garantia del fabricante." },
        new RepuestoProveedor { IdRepuesto = 1,  IdProveedor = 2, PrecioOfrecido = 6980m, TiempoEntregaDias = 6, Descripcion = "Rodamiento de marca equivalente con menor plazo de entrega por stock local." },

        new RepuestoProveedor { IdRepuesto = 2,  IdProveedor = 5, PrecioOfrecido = 8950m, TiempoEntregaDias = 4, Descripcion = "Correa Gates con perfil 8M de acero templado." },
        new RepuestoProveedor { IdRepuesto = 2,  IdProveedor = 1, PrecioOfrecido = 9700m, TiempoEntregaDias = 2, Descripcion = "Correa equivalente de marca nacional, disponible en piso." },

        new RepuestoProveedor { IdRepuesto = 3,  IdProveedor = 3, PrecioOfrecido = 12900m, TiempoEntregaDias = 2, Descripcion = "Filtro de aire original para la serie GA de Atlas Copco." },
        new RepuestoProveedor { IdRepuesto = 3,  IdProveedor = 1, PrecioOfrecido = 11400m, TiempoEntregaDias = 3, Descripcion = "Filtro de aire aftermarket con sellado reforzado." },

        new RepuestoProveedor { IdRepuesto = 4,  IdProveedor = 7, PrecioOfrecido = 23400m, TiempoEntregaDias = 5, Descripcion = "Banda modular con tacos de poliuretano y union oculta." },
        new RepuestoProveedor { IdRepuesto = 4,  IdProveedor = 1, PrecioOfrecido = 21800m, TiempoEntregaDias = 7, Descripcion = "Banda de PVC reforzado para cargas livianas." },

        new RepuestoProveedor { IdRepuesto = 5,  IdProveedor = 6, PrecioOfrecido = 3250m, TiempoEntregaDias = 10, Descripcion = "Aceite hidraulico antidesgaste ISO 46 en presentacion de 208 litros." },
        new RepuestoProveedor { IdRepuesto = 5,  IdProveedor = 1, PrecioOfrecido = 3590m, TiempoEntregaDias = 2, Descripcion = "Aceite hidraulico de alta viscosidad en envase de un galon." },

        new RepuestoProveedor { IdRepuesto = 6,  IdProveedor = 2, PrecioOfrecido = 8900m, TiempoEntregaDias = 5, Descripcion = "Electrodo ER70S-6 de 1.2 mm en presentacion de 5 kg." },
        new RepuestoProveedor { IdRepuesto = 6,  IdProveedor = 4, PrecioOfrecido = 9450m, TiempoEntregaDias = 3, Descripcion = "Electrodo con alambre recocido y menor generacion de polvo." },

        new RepuestoProveedor { IdRepuesto = 7,  IdProveedor = 3, PrecioOfrecido = 1850m, TiempoEntregaDias = 1, Descripcion = "Fusible HRC de 20 A para proteccion de circuitos de media tension." },
        new RepuestoProveedor { IdRepuesto = 7,  IdProveedor = 1, PrecioOfrecido = 1620m, TiempoEntregaDias = 2, Descripcion = "Fusible ceramico equivalente de 20 A." },

        new RepuestoProveedor { IdRepuesto = 8,  IdProveedor = 3, PrecioOfrecido = 5400m, TiempoEntregaDias = 2, Descripcion = "Sensor inductivo M18 con salida PNP normalmente abierta." },
        new RepuestoProveedor { IdRepuesto = 8,  IdProveedor = 7, PrecioOfrecido = 4950m, TiempoEntregaDias = 4, Descripcion = "Sensor inductivo blindado para entornos con alto voltaje." },

        new RepuestoProveedor { IdRepuesto = 9,  IdProveedor = 5, PrecioOfrecido = 3200m, TiempoEntregaDias = 3, Descripcion = "Reten mecanico de doble labio con resorte de acero." },
        new RepuestoProveedor { IdRepuesto = 9,  IdProveedor = 2, PrecioOfrecido = 2850m, TiempoEntregaDias = 6, Descripcion = "Reten mecanico equivalente en nitrilo." },

        new RepuestoProveedor { IdRepuesto = 10, IdProveedor = 8, PrecioOfrecido = 9600m, TiempoEntregaDias = 2, Descripcion = "Refrigerante R-134a en cilindro de 11.3 kg, analizado y verificado." },
        new RepuestoProveedor { IdRepuesto = 10, IdProveedor = 2, PrecioOfrecido = 11200m, TiempoEntregaDias = 8, Descripcion = "R-134a importado en envase de 12 kg, precio sujeto al tipo de cambio." }
    ];

    // =====================================================================
    // ORDENES DE MANTENIMIENTO  (modulo G - 10 registros, todas Solicitada)
    // El activo 1 acumula dos ordenes y el activo 10 se queda sin ninguna:
    // asi el campo calculado "cantidad de ordenes" muestra 0, 1 y 2.
    // =====================================================================
    public static List<OrdenMantenimiento> Ordenes() =>
    [
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 1,
            IdActivo = 1,
            IdTipoMantenimiento = 1,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0001",
            Motivo = "Se detecto juego excesivo en el eje Y durante el chequeo diario de calidad de pieza.",
            Prioridad = "Alta",
            FechaSolicitud = new DateTime(2026, 7, 20, 7, 45, 0),
            FechaProgramada = new DateTime(2026, 7, 24, 8, 0, 0)
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 2,
            IdActivo = 3,
            IdTipoMantenimiento = 5,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0002",
            Motivo = "El compresor alcanzo las 3100 horas de uso; toca cambio de filtro de aire y engrase de etapas.",
            Prioridad = "Media",
            FechaSolicitud = new DateTime(2026, 8, 3, 9, 10, 0),
            FechaProgramada = new DateTime(2026, 8, 7, 8, 0, 0)
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 3,
            IdActivo = 7,
            IdTipoMantenimiento = 4,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0003",
            Motivo = "El generador no arranca en la prueba semanal; se sospecha del solenoide de arranque.",
            Prioridad = "Critica",
            FechaSolicitud = new DateTime(2026, 9, 1, 6, 30, 0),
            FechaProgramada = null
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 4,
            IdActivo = 4,
            IdTipoMantenimiento = 6,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 3,
            Codigo = "ORD-2026-0004",
            Motivo = "Fuga de aceite en el cilindro de apertura de compuerta; se requiere cambio de sellos.",
            Prioridad = "Alta",
            FechaSolicitud = new DateTime(2026, 9, 12, 10, 20, 0),
            FechaProgramada = new DateTime(2026, 9, 16, 13, 0, 0)
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 5,
            IdActivo = 6,
            IdTipoMantenimiento = 1,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0005",
            Motivo = "Ajuste de alineacion del contrapunto y revision del avance automatico del husillo.",
            Prioridad = "Media",
            FechaSolicitud = new DateTime(2026, 9, 22, 8, 15, 0),
            FechaProgramada = new DateTime(2026, 9, 26, 8, 0, 0)
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 6,
            IdActivo = 8,
            IdTipoMantenimiento = 6,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 3,
            Codigo = "ORD-2026-0006",
            Motivo = "Ruido activo en el acople de la bomba y temperatura elevada en el filtro de retorno.",
            Prioridad = "Alta",
            FechaSolicitud = new DateTime(2026, 10, 2, 11, 0, 0),
            FechaProgramada = null
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 7,
            IdActivo = 5,
            IdTipoMantenimiento = 8,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0007",
            Motivo = "Revision de sensores de presencia y ajuste de tension en los rodillos de retorno.",
            Prioridad = "Baja",
            FechaSolicitud = new DateTime(2026, 10, 6, 14, 30, 0),
            FechaProgramada = new DateTime(2026, 10, 20, 9, 0, 0)
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 8,
            IdActivo = 1,
            IdTipoMantenimiento = 3,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0008",
            Motivo = "El variador de frecuencia del spindle marca sobretemperatura en los ultimos turnos.",
            Prioridad = "Media",
            FechaSolicitud = new DateTime(2026, 10, 9, 9, 40, 0),
            FechaProgramada = new DateTime(2026, 10, 15, 8, 0, 0)
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 9,
            IdActivo = 2,
            IdTipoMantenimiento = 8,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 3,
            Codigo = "ORD-2026-0009",
            Motivo = "Calibracion del pool de herramientas y verificacion de sensores del changehead frontal.",
            Prioridad = "Media",
            FechaSolicitud = new DateTime(2026, 10, 13, 8, 5, 0),
            FechaProgramada = null
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 10,
            IdActivo = 9,
            IdTipoMantenimiento = 1,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0010",
            Motivo = "Ajuste de las guias de la mesa y verificacion del paralelismo de la superficie de trabajo.",
            Prioridad = "Baja",
            FechaSolicitud = new DateTime(2026, 10, 15, 16, 20, 0),
            FechaProgramada = new DateTime(2026, 10, 22, 8, 0, 0)
        }
    ];
}
