using Microsoft.AspNetCore.Identity;
using P.Domain.Entities;

namespace P.Infraestructure.Data.Seed;

/// <summary>
/// DATOS OPERATIVOS FICTICIOS PARA DESARROLLO. Solo los usa DevelopmentSeeder.
///
/// CONTEXTO ELEGIDO: Sistema de Gestión de Mantenimiento de Infraestructura
/// Tecnológica para Vigilancia Digital 24/7. La empresa monitorea cámaras de
/// seguridad, alarmas y accesos de condominios, comercios y empresas; su data
/// center debe estar disponible siempre para recibir video, guardar grabaciones
/// y alertar ante incidentes.
///
/// Convenciones:
///  - Las llaves Id* son ValueGeneratedNever en AppDbContext: se asignan aqui.
///  - Las FK a catalogos usan los IDs estables definidos con HasData (SeedIds).
///  - Codigo de activo:   ACT-{categoria 2 digitos}-{secuencia 3 digitos}
///  - Codigo de repuesto:  REP-{secuencia 3 digitos}
///  - Codigo de orden:     ORD-2026-{secuencia 4 digitos}
///
/// CASOS BORDE INCLUIDOS A PROPOSITO (rubro B6):
///  - 4 activos en estado distinto de Operativo (disco y UPS En Mantenimiento;
///    router y aire acondicionado Fuera de Servicio).
///  - El tecnico 1 (Sebastian Ramirez) tiene 3 especialidades.
///  - 4 repuestos con StockActual menor que StockMinimo.
///  - 1 activo (el NVR) con mas de una orden de mantenimiento.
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
    // ACTIVOS  (modulo C - 12 registros de infraestructura de vigilancia)
    // =====================================================================
    public static List<Activo> Activos() =>
    [
        new Activo
        {
            IdActivo = 1,
            IdCategoriaActivo = 1,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-01-001",
            Nombre = "NVR Hikvision DS-9664NI-I8",
            Descripcion = "Grabador de red de 64 canales con RAID, encargado de la grabacion continua de las camaras del centro de monitoreo.",
            FechaAdquisicion = new DateTime(2021, 3, 15),
            CostoReferencia = 1250000m,
            ImagenUrl = "/imagenes/activos/act-01-001.jpg",
            Marca = "Hikvision",
            Modelo = "DS-9664NI-I8",
            NumeroSerie = "HK-77214",
            Ubicacion = "Data Center, Rack A, Bahias 1-2",
            Criticidad = "Alta",
            HorasUsoUltimoPreventivo = 1240m,
            IntervaloMantenimientoHoras = 500m
        },
        new Activo
        {
            IdActivo = 2,
            IdCategoriaActivo = 1,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-01-002",
            Nombre = "Servidor de Monitoreo Dell PowerEdge R450",
            Descripcion = "Servidor que ejecuta la plataforma de monitoreo de alarmas y accesos, y consolida las alertas de incidentes.",
            FechaAdquisicion = new DateTime(2022, 8, 2),
            CostoReferencia = 2350000m,
            ImagenUrl = "/imagenes/activos/act-01-002.jpg",
            Marca = "Dell",
            Modelo = "PowerEdge R450",
            NumeroSerie = "DL-45092",
            Ubicacion = "Data Center, Rack A, Bahias 3-4",
            Criticidad = "Alta",
            HorasUsoUltimoPreventivo = 860m,
            IntervaloMantenimientoHoras = 500m
        },
        new Activo
        {
            IdActivo = 3,
            IdCategoriaActivo = 2,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-02-001",
            Nombre = "NAS Synology RS2423RP+",
            Descripcion = "Almacenamiento NAS de 12 bahias con alimentacion redundante, destino de respaldo de las grabaciones del NVR.",
            FechaAdquisicion = new DateTime(2023, 1, 20),
            CostoReferencia = 1850000m,
            ImagenUrl = "/imagenes/activos/act-02-001.jpg",
            Marca = "Synology",
            Modelo = "RS2423RP+",
            NumeroSerie = "SY-33810",
            Ubicacion = "Data Center, Rack A, Bahias 5-6",
            Criticidad = "Alta",
            HorasUsoUltimoPreventivo = 640m,
            IntervaloMantenimientoHoras = 400m
        },
        new Activo
        {
            IdActivo = 4,
            IdCategoriaActivo = 2,
            IdEstadoActivo = SeedIds.EstadoActivoEnMantenimiento,
            Codigo = "ACT-02-002",
            Nombre = "Disco WD Gold 8TB (Bahia NAS 3)",
            Descripcion = "Disco empresarial de la bahia 3 del NAS; en mantenimiento preventivo por sectores pendientes detectados por SMART.",
            FechaAdquisicion = new DateTime(2023, 4, 11),
            CostoReferencia = 210000m,
            ImagenUrl = "/imagenes/activos/act-02-002.jpg",
            Marca = "Western Digital",
            Modelo = "WD Gold 8TB WD8004FRYZ",
            NumeroSerie = "WJ-19045",
            Ubicacion = "Data Center, Rack A, Bahia NAS 3",
            Criticidad = "Media",
            HorasUsoUltimoPreventivo = 3200m,
            IntervaloMantenimientoHoras = 400m
        },
        new Activo
        {
            IdActivo = 5,
            IdCategoriaActivo = 3,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-03-001",
            Nombre = "Switch PoE Cisco CBS350-48FP",
            Descripcion = "Switch de 48 puertos PoE que alimenta y conecta las camaras IP y los puntos de acceso del sitio principal.",
            FechaAdquisicion = new DateTime(2022, 5, 9),
            CostoReferencia = 980000m,
            ImagenUrl = "/imagenes/activos/act-03-001.jpg",
            Marca = "Cisco",
            Modelo = "CBS350-48FP-4G",
            NumeroSerie = "CS-50112",
            Ubicacion = "Data Center, Rack B, Bahias 1-2",
            Criticidad = "Alta",
            HorasUsoUltimoPreventivo = 1580m,
            IntervaloMantenimientoHoras = 350m
        },
        new Activo
        {
            IdActivo = 6,
            IdCategoriaActivo = 3,
            IdEstadoActivo = SeedIds.EstadoActivoFueraDeServicio,
            Codigo = "ACT-03-002",
            Nombre = "Router MikroTik CCR2004",
            Descripcion = "Router de borde del enlace dedicado; fuera de servicio tras la actualizacion de firmware, pendiente de reemplazo fisico.",
            FechaAdquisicion = new DateTime(2021, 11, 30),
            CostoReferencia = 385000m,
            ImagenUrl = "/imagenes/activos/act-03-002.jpg",
            Marca = "MikroTik",
            Modelo = "CCR2004-1G-12S+2XS",
            NumeroSerie = "MK-88201",
            Ubicacion = "Data Center, Rack B, Bahia 3",
            Criticidad = "Media",
            HorasUsoUltimoPreventivo = 4100m,
            IntervaloMantenimientoHoras = 350m
        },
        new Activo
        {
            IdActivo = 7,
            IdCategoriaActivo = 3,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-03-003",
            Nombre = "Firewall FortiGate 60F",
            Descripcion = "Firewall perimetral que protege el acceso a la plataforma de vigilancia y segmenta la red de camaras.",
            FechaAdquisicion = new DateTime(2023, 7, 14),
            CostoReferencia = 1420000m,
            ImagenUrl = "/imagenes/activos/act-03-003.jpg",
            Marca = "Fortinet",
            Modelo = "FortiGate 60F",
            NumeroSerie = "FG-61120",
            Ubicacion = "Data Center, Rack B, Bahia 4",
            Criticidad = "Alta",
            HorasUsoUltimoPreventivo = 720m,
            IntervaloMantenimientoHoras = 350m
        },
        new Activo
        {
            IdActivo = 8,
            IdCategoriaActivo = 4,
            IdEstadoActivo = SeedIds.EstadoActivoEnMantenimiento,
            Codigo = "ACT-04-001",
            Nombre = "UPS APC Smart-UPS SRT 5000VA",
            Descripcion = "UPS de 5 kVA que respalda Rack A; en mantenimiento por sustitucion programada del banco de baterias.",
            FechaAdquisicion = new DateTime(2020, 9, 1),
            CostoReferencia = 1980000m,
            ImagenUrl = "/imagenes/activos/act-04-001.jpg",
            Marca = "APC",
            Modelo = "Smart-UPS SRT 5000VA",
            NumeroSerie = "AP-30441",
            Ubicacion = "Data Center, Piso Tecnico, Lado A",
            Criticidad = "Alta",
            HorasUsoUltimoPreventivo = 2870m,
            IntervaloMantenimientoHoras = 300m
        },
        new Activo
        {
            IdActivo = 9,
            IdCategoriaActivo = 4,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-04-002",
            Nombre = "Generador Cummins C80 D5",
            Descripcion = "Grupo electrogeno de 80 kVA con arranque automatico que respalda el data center ante cortes del suministro electrico.",
            FechaAdquisicion = new DateTime(2019, 6, 25),
            CostoReferencia = 12800000m,
            ImagenUrl = "/imagenes/activos/act-04-002.jpg",
            Marca = "Cummins",
            Modelo = "C80 D5",
            NumeroSerie = "CM-55901",
            Ubicacion = "Exterior, Caseta de Generacion",
            Criticidad = "Alta",
            HorasUsoUltimoPreventivo = 330m,
            IntervaloMantenimientoHoras = 300m
        },
        new Activo
        {
            IdActivo = 10,
            IdCategoriaActivo = 5,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-05-001",
            Nombre = "Rack de Comunicaciones 42U",
            Descripcion = "Rack de 42U con bandejas organizadoras y sistema de identificacion de cableado del data center.",
            FechaAdquisicion = new DateTime(2020, 2, 14),
            CostoReferencia = 890000m,
            ImagenUrl = "/imagenes/activos/act-05-001.jpg",
            Marca = "Legrand",
            Modelo = "M-BL-4242",
            NumeroSerie = "LG-10022",
            Ubicacion = "Data Center, Zona de Racks",
            Criticidad = "Media",
            HorasUsoUltimoPreventivo = 3980m,
            IntervaloMantenimientoHoras = 250m
        },
        new Activo
        {
            IdActivo = 11,
            IdCategoriaActivo = 6,
            IdEstadoActivo = SeedIds.EstadoActivoFueraDeServicio,
            Codigo = "ACT-06-001",
            Nombre = "Aire Acondicionado de Precision Vertiv Liebert",
            Descripcion = "Unidad de precision de 6 kW; fuera de servicio por fuga en el circuito de refrigerante, pendiente de reparacion.",
            FechaAdquisicion = new DateTime(2019, 12, 6),
            CostoReferencia = 3650000m,
            ImagenUrl = "/imagenes/activos/act-06-001.jpg",
            Marca = "Vertiv",
            Modelo = "Liebert PCW 6kW",
            NumeroSerie = "VT-41007",
            Ubicacion = "Data Center, Piso Tecnico, Lado B",
            Criticidad = "Alta",
            HorasUsoUltimoPreventivo = 1740m,
            IntervaloMantenimientoHoras = 200m
        },
        new Activo
        {
            IdActivo = 12,
            IdCategoriaActivo = 7,
            IdEstadoActivo = SeedIds.EstadoActivoOperativo,
            Codigo = "ACT-07-001",
            Nombre = "Camara IP Axis P3265-LVE",
            Descripcion = "Camara dome exterior de 2MP con iluminacion IR, instalada en la porteria del condominio principal.",
            FechaAdquisicion = new DateTime(2024, 3, 18),
            CostoReferencia = 245000m,
            ImagenUrl = "/imagenes/activos/act-07-001.jpg",
            Marca = "Axis",
            Modelo = "P3265-LVE",
            NumeroSerie = "AX-91032",
            Ubicacion = "Condominio Vista Real, Porteria Principal",
            Criticidad = "Media",
            HorasUsoUltimoPreventivo = 220m,
            IntervaloMantenimientoHoras = 150m
        }
    ];

    // =====================================================================
    // TECNICOS  (modulo E - 8 registros)
    // =====================================================================
    public static List<Tecnico> Tecnicos() =>
    [
        new Tecnico { IdTecnico = 1, Identificacion = "3-101-456", NombreCompleto = "Sebastian Ramirez Vargas",  Telefono = "8811-2233", Correo = "sramirez@vigilanciadv.cr",  Disponible = true,  TarifaHora = 4500m, Activo = true },
        new Tecnico { IdTecnico = 2, Identificacion = "3-102-789", NombreCompleto = "Daniela Jimenez Cruz",      Telefono = "8822-3344", Correo = "djimenez@vigilanciadv.cr",  Disponible = true,  TarifaHora = 4800m, Activo = true },
        new Tecnico { IdTecnico = 3, Identificacion = "3-103-112", NombreCompleto = "Andres Soto Brenes",        Telefono = "8833-4455", Correo = "asoto@vigilanciadv.cr",    Disponible = true,  TarifaHora = 4200m, Activo = true },
        new Tecnico { IdTecnico = 4, Identificacion = "3-104-334", NombreCompleto = "Sofia Nunez Madrigal",     Telefono = "8844-5566", Correo = "snunez@vigilanciadv.cr",   Disponible = false, TarifaHora = 5200m, Activo = true },
        new Tecnico { IdTecnico = 5, Identificacion = "3-105-556", NombreCompleto = "Luis Gerardo Alfaro",      Telefono = "8855-6677", Correo = "lalfaro@vigilanciadv.cr",   Disponible = true,  TarifaHora = 3900m, Activo = true },
        new Tecnico { IdTecnico = 6, Identificacion = "3-106-778", NombreCompleto = "Karla Jimenez Elizondo",    Telefono = "8866-7788", Correo = "kjimenez@vigilanciadv.cr",  Disponible = true,  TarifaHora = 4600m, Activo = true },
        new Tecnico { IdTecnico = 7, Identificacion = "3-107-990", NombreCompleto = "Mauricio Ugalde Solano",    Telefono = "8877-8899", Correo = "mugalde@vigilanciadv.cr",   Disponible = false, TarifaHora = 4100m, Activo = true },
        new Tecnico { IdTecnico = 8, Identificacion = "3-108-204", NombreCompleto = "Paola Herrera Fonseca",     Telefono = "8888-9900", Correo = "pherrera@vigilanciadv.cr",  Disponible = true,  TarifaHora = 5000m, Activo = true }
    ];

    // =====================================================================
    // RELACION N:N  TECNICO - ESPECIALIDAD
    // Atributos propios de la tabla puente: nivel y fecha de obtencion.
    // El tecnico 1 tiene 3 especialidades: CASO BORDE.
    // Especialidades (CatalogSeeder): 1 CCTV/IP, 2 Redes, 3 Servidores y
    // Almacenamiento, 4 Energia y UPS, 5 Climatizacion, 6 Ciberseguridad.
    // =====================================================================
    public static List<TecnicoEspecialidad> TecnicoEspecialidades() =>
    [
        new TecnicoEspecialidad { IdTecnico = 1, IdEspecialidad = 1,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2019, 3, 12) },
        new TecnicoEspecialidad { IdTecnico = 1, IdEspecialidad = 3,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2020, 7, 1) },
        new TecnicoEspecialidad { IdTecnico = 1, IdEspecialidad = 6,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2021, 2, 15) },

        new TecnicoEspecialidad { IdTecnico = 2, IdEspecialidad = 2,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2018, 11, 5) },
        new TecnicoEspecialidad { IdTecnico = 2, IdEspecialidad = 6,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2022, 5, 20) },

        new TecnicoEspecialidad { IdTecnico = 3, IdEspecialidad = 1,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2021, 9, 10) },
        new TecnicoEspecialidad { IdTecnico = 3, IdEspecialidad = 2,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2023, 3, 14) },

        new TecnicoEspecialidad { IdTecnico = 4, IdEspecialidad = 4,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2017, 6, 30) },
        new TecnicoEspecialidad { IdTecnico = 4, IdEspecialidad = 2,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2019, 1, 22) },

        new TecnicoEspecialidad { IdTecnico = 5, IdEspecialidad = 5,  NivelCertificacion = "Tecnico Basico",     FechaObtencion = new DateTime(2022, 8, 8) },
        new TecnicoEspecialidad { IdTecnico = 5, IdEspecialidad = 4,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2020, 10, 5) },

        new TecnicoEspecialidad { IdTecnico = 6, IdEspecialidad = 2,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2021, 4, 18) },
        new TecnicoEspecialidad { IdTecnico = 6, IdEspecialidad = 5,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2023, 11, 2) },

        new TecnicoEspecialidad { IdTecnico = 7, IdEspecialidad = 6,  NivelCertificacion = "Tecnico Intermedio", FechaObtencion = new DateTime(2019, 9, 9) },
        new TecnicoEspecialidad { IdTecnico = 7, IdEspecialidad = 3,  NivelCertificacion = "Tecnico Basico",     FechaObtencion = new DateTime(2022, 12, 1) },

        new TecnicoEspecialidad { IdTecnico = 8, IdEspecialidad = 5,  NivelCertificacion = "Tecnico Avanzado",  FechaObtencion = new DateTime(2020, 2, 17) }
    ];

    // =====================================================================
    // REPUESTOS  (modulo F - 10 registros, 4 con stock bajo el minimo)
    // =====================================================================
    public static List<Repuesto> Repuestos() =>
    [
        new Repuesto { IdRepuesto = 1,  Codigo = "REP-001", Nombre = "Disco de Vigilancia WD Purple 6TB",      Descripcion = "Disco SATA de 6 TB optimizado para grabacion continua de video con carga de trabajo 24/7.",   UnidadMedida = "Unidad", StockActual = 3m,  StockMinimo = 6m },
        new Repuesto { IdRepuesto = 2,  Codigo = "REP-002", Nombre = "Bateria UPS 12V 9Ah",                     Descripcion = "Bateria sellada de plomo-acido de 12 V y 9 Ah para bancos de UPS de 5 kVA.",                   UnidadMedida = "Unidad", StockActual = 4m,  StockMinimo = 8m },
        new Repuesto { IdRepuesto = 3,  Codigo = "REP-003", Nombre = "Filtro de Aire para AC de Precision",     Descripcion = "Filtro de alta eficiencia para unidades de aire acondicionado de precision del data center.",   UnidadMedida = "Unidad", StockActual = 2m,  StockMinimo = 5m },
        new Repuesto { IdRepuesto = 4,  Codigo = "REP-004", Nombre = "Ventilador de Chasis 80 mm para Servidor", Descripcion = "Ventilador hot-swap de 80 mm para servidores rack y NVR con alarma termica.",                 UnidadMedida = "Unidad", StockActual = 12m, StockMinimo = 6m },
        new Repuesto { IdRepuesto = 5,  Codigo = "REP-005", Nombre = "Modulo SFP+ 10G",                          Descripcion = "Modulo transceptor SFP+ de 10 Gbps para enlaces de fibra entre switch, NAS y firewall.",       UnidadMedida = "Unidad", StockActual = 2m,  StockMinimo = 4m },
        new Repuesto { IdRepuesto = 6,  Codigo = "REP-006", Nombre = "Patch Cord Cat6a 3 m",                     Descripcion = "Cable de red Cat6a blindado de 3 metros certificado para canalizaciones del rack.",            UnidadMedida = "Unidad", StockActual = 60m, StockMinimo = 25m },
        new Repuesto { IdRepuesto = 7,  Codigo = "REP-007", Nombre = "Tarjeta de Red PoE para Camara IP",       Descripcion = "Tarjeta de interfaz PoE de repuesto para camaras IP exteriores de la serie Axis.",              UnidadMedida = "Unidad", StockActual = 8m,  StockMinimo = 3m },
        new Repuesto { IdRepuesto = 8,  Codigo = "REP-008", Nombre = "Memoria RAM ECC 16GB DDR4",                Descripcion = "Modulo de memoria ECC UDIMM de 16 GB para servidor de monitoreo Dell PowerEdge R450.",          UnidadMedida = "Unidad", StockActual = 5m,  StockMinimo = 3m },
        new Repuesto { IdRepuesto = 9,  Codigo = "REP-009", Nombre = "Fuente Redundante 750W para Servidor",    Descripcion = "Fuente redundante hot-plug de 750 W para servidores rack con doble alimentacion.",              UnidadMedida = "Unidad", StockActual = 4m,  StockMinimo = 2m },
        new Repuesto { IdRepuesto = 10, Codigo = "REP-010", Nombre = "Refrigerante R-410A",                     Descripcion = "Refrigerante R-410A en cilindro de 11.3 kg para recargas del aire acondicionado de precision.", UnidadMedida = "Galon",  StockActual = 8m,  StockMinimo = 4m }
    ];

    // =====================================================================
    // PROVEEDORES  (modulo F - 8 registros)
    // =====================================================================
    public static List<Proveedor> Proveedores() =>
    [
        new Proveedor { IdProveedor = 1, Nombre = "Distribuidora de Seguridad Electronica S.A.", Contacto = "Maria Jose Fallas Bermudez", Telefono = "2298-7700", Correo = "ventas@distelectronica.cr",   Direccion = "Zona Industrial Pavones, San Jose",     CondicionesGenerales = "Entrega en 48 horas en el GAM. Credito a 30 dias. Descuento del 5% en compras mayores a 500 000 colones." },
        new Proveedor { IdProveedor = 2, Nombre = "Soluciones de Red y Datos S.A.",              Contacto = "Jorge Alberto Ulate Solis",   Telefono = "2234-5566", Correo = "compras@redydatos.cr",         Direccion = "Parque Industrial Zarcero, Alajuela",  CondicionesGenerales = "Precios en dolares ajustados al tipo de cambio. Entrega de 5 a 7 dias habiles con factura de importacion." },
        new Proveedor { IdProveedor = 3, Nombre = "Energia y Respaldo de Costa Rica",            Contacto = "Alfonso Jimenez Barahona",    Telefono = "2266-2210", Correo = "proyectos@energiayrespaldocr.cr", Direccion = "Calle 14, Curridabat, San Jose",      CondicionesGenerales = "Asesoria tecnica sin costo. Prueba de autonomia de UPS incluida con la venta de bancos de baterias." },
        new Proveedor { IdProveedor = 4, Nombre = "Climatizacion de Precision S.A.",            Contacto = "Gabriela Mora Zuniga",        Telefono = "2277-4499", Correo = "info@climaprecision.cr",         Direccion = "Zona Industrial Santa Rosa, Escazu",  CondicionesGenerales = "Suministro e instalacion de filtros y refrigerante. Garantia de 12 meses en mano de obra." },
        new Proveedor { IdProveedor = 5, Nombre = "Importadora de Videovigilancia",             Contacto = "Ricardo Brenes Umana",       Telefono = "2519-3300", Correo = "cotizaciones@importvigi.cr",    Direccion = "Avenida Multiples, La Uruca",        CondicionesGenerales = "Distribuidor autorizado Hikvision y Axis. Entrega en 3 dias para producto en piso." },
        new Proveedor { IdProveedor = 6, Nombre = "Almacenamiento y Discos CR",                 Contacto = "Melissa Corrales Arias",     Telefono = "2533-1122", Correo = "pedidos@discoscr.cr",            Direccion = "Parque Industrial Lindora, Cartago",  CondicionesGenerales = "Discos empresariales probados antes del despacho. Entrega programada en ruta cada semana." },
        new Proveedor { IdProveedor = 7, Nombre = "Equipos de Computo Empresarial",             Contacto = "Fernando Joaquin Vega",      Telefono = "2456-7788", Correo = "ventas@computoempresarial.cr",  Direccion = "Zona Industrial Belen, Heredia",     CondicionesGenerales = "Inventario permanente de servidores y componentes. Entrega en 24 horas dentro del GAM." },
        new Proveedor { IdProveedor = 8, Nombre = "Ferreteria Tecnica del Este",                Contacto = "Silvia Ramirez Fonseca",     Telefono = "2291-6677", Correo = "servicio@ferretecnicaeste.cr",  Direccion = "Avenida Central 5, Escazu",           CondicionesGenerales = "Cableado, conectores y ferreteria tecnica. Contrato anual de mantenimiento preventivo disponible." }
    ];

    // =====================================================================
    // RELACION N:N  REPUESTO - PROVEEDOR
    // Atributos propios de la tabla puente: precio y tiempo de entrega.
    // =====================================================================
    public static List<RepuestoProveedor> RepuestoProveedores() =>
    [
        new RepuestoProveedor { IdRepuesto = 1,  IdProveedor = 5, PrecioOfrecido = 118000m, TiempoEntregaDias = 3, Descripcion = "Disco WD Purple original con garantia del fabricante para grabacion 24/7." },
        new RepuestoProveedor { IdRepuesto = 1,  IdProveedor = 6, PrecioOfrecido = 109500m, TiempoEntregaDias = 6, Descripcion = "Disco equivalente probado en banco antes del despacho, menor precio." },

        new RepuestoProveedor { IdRepuesto = 2,  IdProveedor = 3, PrecioOfrecido = 32500m,  TiempoEntregaDias = 4, Descripcion = "Bateria sellada 12V 9Ah original APC con prueba de carga documentada." },
        new RepuestoProveedor { IdRepuesto = 2,  IdProveedor = 1, PrecioOfrecido = 29800m,  TiempoEntregaDias = 2, Descripcion = "Bateria equivalente disponible en piso, ideal para reemplazos urgentes." },

        new RepuestoProveedor { IdRepuesto = 3,  IdProveedor = 4, PrecioOfrecido = 18900m,  TiempoEntregaDias = 2, Descripcion = "Filtro de alta eficiencia para unidades Liebert con instalacion incluida." },
        new RepuestoProveedor { IdRepuesto = 3,  IdProveedor = 8, PrecioOfrecido = 16200m,  TiempoEntregaDias = 3, Descripcion = "Filtro generico compatible de una pieza con marco rigido." },

        new RepuestoProveedor { IdRepuesto = 4,  IdProveedor = 7, PrecioOfrecido = 13400m,  TiempoEntregaDias = 5, Descripcion = "Ventilador hot-swap de 80 mm con alarma termica para servidores rack." },
        new RepuestoProveedor { IdRepuesto = 4,  IdProveedor = 1, PrecioOfrecido = 11800m,  TiempoEntregaDias = 7, Descripcion = "Ventilador de repuesto para NVR y chasis de 2U." },

        new RepuestoProveedor { IdRepuesto = 5,  IdProveedor = 2, PrecioOfrecido = 42900m,  TiempoEntregaDias = 10, Descripcion = "Modulo SFP+ 10G original Cisco con certificado de compatibilidad." },
        new RepuestoProveedor { IdRepuesto = 5,  IdProveedor = 1, PrecioOfrecido = 35900m,  TiempoEntregaDias = 2,  Descripcion = "Modulo SFP+ compatible, disponible en piso para enlaces de emergencia." },

        new RepuestoProveedor { IdRepuesto = 6,  IdProveedor = 8, PrecioOfrecido = 1850m,   TiempoEntregaDias = 1,  Descripcion = "Patch cord Cat6a blindado certificado, precio por unidad." },
        new RepuestoProveedor { IdRepuesto = 6,  IdProveedor = 2, PrecioOfrecido = 1620m,   TiempoEntregaDias = 2,  Descripcion = "Patch cord Cat6a industrial en presentacion de caja por 20 unidades." },

        new RepuestoProveedor { IdRepuesto = 7,  IdProveedor = 5, PrecioOfrecido = 54000m,  TiempoEntregaDias = 2,  Descripcion = "Tarjeta PoE original Axis para camaras IP de la serie P32." },
        new RepuestoProveedor { IdRepuesto = 7,  IdProveedor = 1, PrecioOfrecido = 49500m,  TiempoEntregaDias = 4,  Descripcion = "Tarjeta de repuesto para camaras exteriores con blindaje reforzado." },

        new RepuestoProveedor { IdRepuesto = 8,  IdProveedor = 7, PrecioOfrecido = 112000m, TiempoEntregaDias = 3,  Descripcion = "Modulo ECC UDIMM 16GB original Dell para PowerEdge R450." },
        new RepuestoProveedor { IdRepuesto = 8,  IdProveedor = 2, PrecioOfrecido = 98500m,  TiempoEntregaDias = 6,  Descripcion = "Modulo ECC compatible con garantia de compatibilidad de 12 meses." },

        new RepuestoProveedor { IdRepuesto = 9,  IdProveedor = 7, PrecioOfrecido = 198000m, TiempoEntregaDias = 3,  Descripcion = "Fuente redundante hot-plug 750W original Dell con doble alimentacion." },
        new RepuestoProveedor { IdRepuesto = 9,  IdProveedor = 6, PrecioOfrecido = 175500m, TiempoEntregaDias = 6,  Descripcion = "Fuente redundante equivalente probada bajo carga completa antes del despacho." },

        new RepuestoProveedor { IdRepuesto = 10, IdProveedor = 4, PrecioOfrecido = 96000m,  TiempoEntregaDias = 2,  Descripcion = "Refrigerante R-410A en cilindro de 11.3 kg con hoja de seguridad incluida." },
        new RepuestoProveedor { IdRepuesto = 10, IdProveedor = 2, PrecioOfrecido = 112000m, TiempoEntregaDias = 8,  Descripcion = "R-410A importado en envase de 12 kg, precio sujeto al tipo de cambio." }
    ];

    // =====================================================================
    // ORDENES DE MANTENIMIENTO  (modulo G - 10 registros, todas Solicitada)
    // El activo 1 (NVR) acumula dos ordenes y el activo 12 (camara IP) se
    // queda sin ninguna: asi el campo calculado "cantidad de ordenes" muestra
    // 0, 1 y 2.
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
            Motivo = "El NVR presenta ventiladores ruidosos y acumulacion de polvo tras la inspeccion semanal del rack A.",
            Prioridad = "Alta",
            FechaSolicitud = new DateTime(2026, 7, 20, 7, 45, 0),
            FechaProgramada = new DateTime(2026, 7, 24, 8, 0, 0)
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 2,
            IdActivo = 4,
            IdTipoMantenimiento = 2,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0002",
            Motivo = "El disco de la bahia 3 del NAS marca sectores pendientes en SMART; se sustituye para preservar la redundancia de grabaciones.",
            Prioridad = "Critica",
            FechaSolicitud = new DateTime(2026, 8, 3, 9, 10, 0),
            FechaProgramada = new DateTime(2026, 8, 5, 8, 0, 0)
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 3,
            IdActivo = 11,
            IdTipoMantenimiento = 4,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0003",
            Motivo = "El aire acondicionado de precision perdio refrigerante y la temperatura del data center subio a 32 grados Celsius.",
            Prioridad = "Critica",
            FechaSolicitud = new DateTime(2026, 9, 1, 6, 30, 0),
            FechaProgramada = null
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 4,
            IdActivo = 8,
            IdTipoMantenimiento = 3,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 3,
            Codigo = "ORD-2026-0004",
            Motivo = "El UPS del rack A no sostiene la carga en la prueba de autonomia; se sustituye el banco de baterias.",
            Prioridad = "Alta",
            FechaSolicitud = new DateTime(2026, 9, 12, 10, 20, 0),
            FechaProgramada = new DateTime(2026, 9, 16, 13, 0, 0)
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 5,
            IdActivo = 5,
            IdTipoMantenimiento = 5,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0005",
            Motivo = "Doce camaras IP dejan de transmitir por fallas intermitentes de alimentacion PoE en el switch del rack B.",
            Prioridad = "Alta",
            FechaSolicitud = new DateTime(2026, 9, 22, 8, 15, 0),
            FechaProgramada = new DateTime(2026, 9, 26, 8, 0, 0)
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 6,
            IdActivo = 9,
            IdTipoMantenimiento = 7,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 3,
            Codigo = "ORD-2026-0006",
            Motivo = "Prueba trimestral del generador: se verifican arranque automatico, nivel de combustible y transferencia de carga.",
            Prioridad = "Media",
            FechaSolicitud = new DateTime(2026, 10, 2, 11, 0, 0),
            FechaProgramada = null
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 7,
            IdActivo = 10,
            IdTipoMantenimiento = 6,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0007",
            Motivo = "Revision de cableado estructurado y etiquetado de enlaces del rack tras la instalacion de nuevos sitios monitoreados.",
            Prioridad = "Baja",
            FechaSolicitud = new DateTime(2026, 10, 6, 14, 30, 0),
            FechaProgramada = new DateTime(2026, 10, 20, 9, 0, 0)
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 8,
            IdActivo = 1,
            IdTipoMantenimiento = 8,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0008",
            Motivo = "Se detecto firmware desactualizado en el NVR y accesos con credenciales por defecto; corresponde actualizacion de seguridad.",
            Prioridad = "Media",
            FechaSolicitud = new DateTime(2026, 10, 9, 9, 40, 0),
            FechaProgramada = new DateTime(2026, 10, 15, 8, 0, 0)
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 9,
            IdActivo = 2,
            IdTipoMantenimiento = 10,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 3,
            Codigo = "ORD-2026-0009",
            Motivo = "Verificacion de retencion de video: revisar RAID del NAS, cuotas por sitio y integridad de los respaldos nocturnos.",
            Prioridad = "Media",
            FechaSolicitud = new DateTime(2026, 10, 13, 8, 5, 0),
            FechaProgramada = null
        },
        new OrdenMantenimiento
        {
            IdOrdenMantenimiento = 10,
            IdActivo = 7,
            IdTipoMantenimiento = 8,
            IdEstadoOrden = SeedIds.EstadoOrdenSolicitada,
            IdUsuarioSolicitante = 2,
            Codigo = "ORD-2026-0010",
            Motivo = "Rotacion de credenciales y revision de reglas de acceso del firewall perimetral tras el reporte trimestral de seguridad.",
            Prioridad = "Baja",
            FechaSolicitud = new DateTime(2026, 10, 15, 16, 20, 0),
            FechaProgramada = new DateTime(2026, 10, 22, 8, 0, 0)
        }
    ];
}
