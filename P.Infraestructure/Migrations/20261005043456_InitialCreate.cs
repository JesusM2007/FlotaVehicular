using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace P.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CategoriaActivo",
                columns: table => new
                {
                    IdCategoriaActivo = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IntervaloMantenimientoHoras = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MargenAvisoHoras = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriaActivo", x => x.IdCategoriaActivo);
                });

            migrationBuilder.CreateTable(
                name: "Especialidad",
                columns: table => new
                {
                    IdEspecialidad = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especialidad", x => x.IdEspecialidad);
                });

            migrationBuilder.CreateTable(
                name: "EstadoActivo",
                columns: table => new
                {
                    IdEstadoActivo = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadoActivo", x => x.IdEstadoActivo);
                });

            migrationBuilder.CreateTable(
                name: "EstadoOrden",
                columns: table => new
                {
                    IdEstadoOrden = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadoOrden", x => x.IdEstadoOrden);
                });

            migrationBuilder.CreateTable(
                name: "Proveedor",
                columns: table => new
                {
                    IdProveedor = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Contacto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CondicionesGenerales = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proveedor", x => x.IdProveedor);
                });

            migrationBuilder.CreateTable(
                name: "Repuesto",
                columns: table => new
                {
                    IdRepuesto = table.Column<int>(type: "int", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    UnidadMedida = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StockActual = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    StockMinimo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Repuesto", x => x.IdRepuesto);
                });

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    IdRol = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rol", x => x.IdRol);
                });

            migrationBuilder.CreateTable(
                name: "Tecnico",
                columns: table => new
                {
                    IdTecnico = table.Column<int>(type: "int", nullable: false),
                    Identificacion = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Disponible = table.Column<bool>(type: "bit", nullable: false),
                    TarifaHora = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tecnico", x => x.IdTecnico);
                });

            migrationBuilder.CreateTable(
                name: "TipoMantenimiento",
                columns: table => new
                {
                    IdTipoMantenimiento = table.Column<int>(type: "int", nullable: false),
                    IdEspecialidadRequerida = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Modalidad = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoMantenimiento", x => x.IdTipoMantenimiento);
                    table.ForeignKey(
                        name: "FK_TipoMantenimiento_Especialidad_IdEspecialidadRequerida",
                        column: x => x.IdEspecialidadRequerida,
                        principalTable: "Especialidad",
                        principalColumn: "IdEspecialidad",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Activo",
                columns: table => new
                {
                    IdActivo = table.Column<int>(type: "int", nullable: false),
                    IdCategoriaActivo = table.Column<int>(type: "int", nullable: false),
                    IdEstadoActivo = table.Column<int>(type: "int", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FechaAdquisicion = table.Column<DateTime>(type: "date", nullable: false),
                    CostoReferencia = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ImagenUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    Marca = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Modelo = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    NumeroSerie = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ubicacion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Criticidad = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    HorasUsoUltimoPreventivo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IntervaloMantenimientoHoras = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activo", x => x.IdActivo);
                    table.ForeignKey(
                        name: "FK_Activo_CategoriaActivo_IdCategoriaActivo",
                        column: x => x.IdCategoriaActivo,
                        principalTable: "CategoriaActivo",
                        principalColumn: "IdCategoriaActivo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Activo_EstadoActivo_IdEstadoActivo",
                        column: x => x.IdEstadoActivo,
                        principalTable: "EstadoActivo",
                        principalColumn: "IdEstadoActivo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RepuestoProveedor",
                columns: table => new
                {
                    IdRepuesto = table.Column<int>(type: "int", nullable: false),
                    IdProveedor = table.Column<int>(type: "int", nullable: false),
                    PrecioOfrecido = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TiempoEntregaDias = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepuestoProveedor", x => new { x.IdRepuesto, x.IdProveedor });
                    table.ForeignKey(
                        name: "FK_RepuestoProveedor_Proveedor_IdProveedor",
                        column: x => x.IdProveedor,
                        principalTable: "Proveedor",
                        principalColumn: "IdProveedor",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepuestoProveedor_Repuesto_IdRepuesto",
                        column: x => x.IdRepuesto,
                        principalTable: "Repuesto",
                        principalColumn: "IdRepuesto",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    IdRol = table.Column<int>(type: "int", nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Login = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    FechaUltimoAcceso = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.IdUsuario);
                    table.ForeignKey(
                        name: "FK_Usuario_Rol_IdRol",
                        column: x => x.IdRol,
                        principalTable: "Rol",
                        principalColumn: "IdRol",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TecnicoEspecialidad",
                columns: table => new
                {
                    IdTecnico = table.Column<int>(type: "int", nullable: false),
                    IdEspecialidad = table.Column<int>(type: "int", nullable: false),
                    NivelCertificacion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaObtencion = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TecnicoEspecialidad", x => new { x.IdTecnico, x.IdEspecialidad });
                    table.ForeignKey(
                        name: "FK_TecnicoEspecialidad_Especialidad_IdEspecialidad",
                        column: x => x.IdEspecialidad,
                        principalTable: "Especialidad",
                        principalColumn: "IdEspecialidad",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TecnicoEspecialidad_Tecnico_IdTecnico",
                        column: x => x.IdTecnico,
                        principalTable: "Tecnico",
                        principalColumn: "IdTecnico",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistorialEstadoActivo",
                columns: table => new
                {
                    IdHistorialEstadoActivo = table.Column<int>(type: "int", nullable: false),
                    IdActivo = table.Column<int>(type: "int", nullable: false),
                    IdEstadoAnterior = table.Column<int>(type: "int", nullable: false),
                    IdEstadoNuevo = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    Observacion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialEstadoActivo", x => x.IdHistorialEstadoActivo);
                    table.ForeignKey(
                        name: "FK_HistorialEstadoActivo_Activo_IdActivo",
                        column: x => x.IdActivo,
                        principalTable: "Activo",
                        principalColumn: "IdActivo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialEstadoActivo_EstadoActivo_IdEstadoAnterior",
                        column: x => x.IdEstadoAnterior,
                        principalTable: "EstadoActivo",
                        principalColumn: "IdEstadoActivo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialEstadoActivo_EstadoActivo_IdEstadoNuevo",
                        column: x => x.IdEstadoNuevo,
                        principalTable: "EstadoActivo",
                        principalColumn: "IdEstadoActivo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialEstadoActivo_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LecturaUsoActivo",
                columns: table => new
                {
                    IdLecturaUsoActivo = table.Column<int>(type: "int", nullable: false),
                    IdActivo = table.Column<int>(type: "int", nullable: false),
                    IdUsuarioRegistro = table.Column<int>(type: "int", nullable: false),
                    FechaLectura = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    HorasAcumuladas = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LecturaUsoActivo", x => x.IdLecturaUsoActivo);
                    table.ForeignKey(
                        name: "FK_LecturaUsoActivo_Activo_IdActivo",
                        column: x => x.IdActivo,
                        principalTable: "Activo",
                        principalColumn: "IdActivo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LecturaUsoActivo_Usuario_IdUsuarioRegistro",
                        column: x => x.IdUsuarioRegistro,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenMantenimiento",
                columns: table => new
                {
                    IdOrdenMantenimiento = table.Column<int>(type: "int", nullable: false),
                    IdActivo = table.Column<int>(type: "int", nullable: false),
                    IdTipoMantenimiento = table.Column<int>(type: "int", nullable: false),
                    IdEstadoOrden = table.Column<int>(type: "int", nullable: false),
                    IdUsuarioSolicitante = table.Column<int>(type: "int", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Diagnostico = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Prioridad = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaSolicitud = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    FechaProgramada = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaCierre = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CostoTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenMantenimiento", x => x.IdOrdenMantenimiento);
                    table.ForeignKey(
                        name: "FK_OrdenMantenimiento_Activo_IdActivo",
                        column: x => x.IdActivo,
                        principalTable: "Activo",
                        principalColumn: "IdActivo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenMantenimiento_EstadoOrden_IdEstadoOrden",
                        column: x => x.IdEstadoOrden,
                        principalTable: "EstadoOrden",
                        principalColumn: "IdEstadoOrden",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenMantenimiento_TipoMantenimiento_IdTipoMantenimiento",
                        column: x => x.IdTipoMantenimiento,
                        principalTable: "TipoMantenimiento",
                        principalColumn: "IdTipoMantenimiento",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenMantenimiento_Usuario_IdUsuarioSolicitante",
                        column: x => x.IdUsuarioSolicitante,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistorialEstadoOrden",
                columns: table => new
                {
                    IdHistorialEstadoOrden = table.Column<int>(type: "int", nullable: false),
                    IdOrdenMantenimiento = table.Column<int>(type: "int", nullable: false),
                    IdEstadoAnterior = table.Column<int>(type: "int", nullable: false),
                    IdEstadoNuevo = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    Observacion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialEstadoOrden", x => x.IdHistorialEstadoOrden);
                    table.ForeignKey(
                        name: "FK_HistorialEstadoOrden_EstadoOrden_IdEstadoAnterior",
                        column: x => x.IdEstadoAnterior,
                        principalTable: "EstadoOrden",
                        principalColumn: "IdEstadoOrden",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialEstadoOrden_EstadoOrden_IdEstadoNuevo",
                        column: x => x.IdEstadoNuevo,
                        principalTable: "EstadoOrden",
                        principalColumn: "IdEstadoOrden",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialEstadoOrden_OrdenMantenimiento_IdOrdenMantenimiento",
                        column: x => x.IdOrdenMantenimiento,
                        principalTable: "OrdenMantenimiento",
                        principalColumn: "IdOrdenMantenimiento",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialEstadoOrden_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenTecnico",
                columns: table => new
                {
                    IdOrdenMantenimiento = table.Column<int>(type: "int", nullable: false),
                    IdTecnico = table.Column<int>(type: "int", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    HorasTrabajadas = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TarifaHoraAplicada = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenTecnico", x => new { x.IdOrdenMantenimiento, x.IdTecnico });
                    table.ForeignKey(
                        name: "FK_OrdenTecnico_OrdenMantenimiento_IdOrdenMantenimiento",
                        column: x => x.IdOrdenMantenimiento,
                        principalTable: "OrdenMantenimiento",
                        principalColumn: "IdOrdenMantenimiento",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenTecnico_Tecnico_IdTecnico",
                        column: x => x.IdTecnico,
                        principalTable: "Tecnico",
                        principalColumn: "IdTecnico",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RepuestoPendienteOrden",
                columns: table => new
                {
                    IdRepuestoPendienteOrden = table.Column<int>(type: "int", nullable: false),
                    IdOrdenMantenimiento = table.Column<int>(type: "int", nullable: false),
                    IdRepuesto = table.Column<int>(type: "int", nullable: false),
                    CantidadPendiente = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FechaSolicitud = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    Estado = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepuestoPendienteOrden", x => x.IdRepuestoPendienteOrden);
                    table.ForeignKey(
                        name: "FK_RepuestoPendienteOrden_OrdenMantenimiento_IdOrdenMantenimiento",
                        column: x => x.IdOrdenMantenimiento,
                        principalTable: "OrdenMantenimiento",
                        principalColumn: "IdOrdenMantenimiento",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepuestoPendienteOrden_Repuesto_IdRepuesto",
                        column: x => x.IdRepuesto,
                        principalTable: "Repuesto",
                        principalColumn: "IdRepuesto",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RepuestosUtilizados",
                columns: table => new
                {
                    IdRepuestosUtilizados = table.Column<int>(type: "int", nullable: false),
                    IdOrdenMantenimiento = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    CostoTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepuestosUtilizados", x => x.IdRepuestosUtilizados);
                    table.ForeignKey(
                        name: "FK_RepuestosUtilizados_OrdenMantenimiento_IdOrdenMantenimiento",
                        column: x => x.IdOrdenMantenimiento,
                        principalTable: "OrdenMantenimiento",
                        principalColumn: "IdOrdenMantenimiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetalleRepuestoOrden",
                columns: table => new
                {
                    IdDetalleRepuestoOrden = table.Column<int>(type: "int", nullable: false),
                    IdRepuestosUtilizados = table.Column<int>(type: "int", nullable: false),
                    IdRepuesto = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CostoUnitarioAplicado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FechaUso = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleRepuestoOrden", x => x.IdDetalleRepuestoOrden);
                    table.ForeignKey(
                        name: "FK_DetalleRepuestoOrden_Repuesto_IdRepuesto",
                        column: x => x.IdRepuesto,
                        principalTable: "Repuesto",
                        principalColumn: "IdRepuesto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetalleRepuestoOrden_RepuestosUtilizados_IdRepuestosUtilizados",
                        column: x => x.IdRepuestosUtilizados,
                        principalTable: "RepuestosUtilizados",
                        principalColumn: "IdRepuestosUtilizados",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Activo_Codigo",
                table: "Activo",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Activo_IdCategoriaActivo",
                table: "Activo",
                column: "IdCategoriaActivo");

            migrationBuilder.CreateIndex(
                name: "IX_Activo_IdEstadoActivo",
                table: "Activo",
                column: "IdEstadoActivo");

            migrationBuilder.CreateIndex(
                name: "IX_Activo_Nombre",
                table: "Activo",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaActivo_Nombre",
                table: "CategoriaActivo",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleRepuestoOrden_IdRepuesto",
                table: "DetalleRepuestoOrden",
                column: "IdRepuesto");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleRepuestoOrden_IdRepuestosUtilizados",
                table: "DetalleRepuestoOrden",
                column: "IdRepuestosUtilizados");

            migrationBuilder.CreateIndex(
                name: "IX_Especialidad_Nombre",
                table: "Especialidad",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EstadoActivo_Nombre",
                table: "EstadoActivo",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EstadoOrden_Nombre",
                table: "EstadoOrden",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadoActivo_IdActivo",
                table: "HistorialEstadoActivo",
                column: "IdActivo");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadoActivo_IdEstadoAnterior",
                table: "HistorialEstadoActivo",
                column: "IdEstadoAnterior");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadoActivo_IdEstadoNuevo",
                table: "HistorialEstadoActivo",
                column: "IdEstadoNuevo");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadoActivo_IdUsuario",
                table: "HistorialEstadoActivo",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadoOrden_IdEstadoAnterior",
                table: "HistorialEstadoOrden",
                column: "IdEstadoAnterior");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadoOrden_IdEstadoNuevo",
                table: "HistorialEstadoOrden",
                column: "IdEstadoNuevo");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadoOrden_IdOrdenMantenimiento",
                table: "HistorialEstadoOrden",
                column: "IdOrdenMantenimiento");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadoOrden_IdUsuario",
                table: "HistorialEstadoOrden",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_LecturaUsoActivo_IdActivo",
                table: "LecturaUsoActivo",
                column: "IdActivo");

            migrationBuilder.CreateIndex(
                name: "IX_LecturaUsoActivo_IdUsuarioRegistro",
                table: "LecturaUsoActivo",
                column: "IdUsuarioRegistro");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenMantenimiento_Codigo",
                table: "OrdenMantenimiento",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenMantenimiento_IdActivo",
                table: "OrdenMantenimiento",
                column: "IdActivo");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenMantenimiento_IdEstadoOrden",
                table: "OrdenMantenimiento",
                column: "IdEstadoOrden");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenMantenimiento_IdTipoMantenimiento",
                table: "OrdenMantenimiento",
                column: "IdTipoMantenimiento");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenMantenimiento_IdUsuarioSolicitante",
                table: "OrdenMantenimiento",
                column: "IdUsuarioSolicitante");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenTecnico_IdTecnico",
                table: "OrdenTecnico",
                column: "IdTecnico");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedor_Correo",
                table: "Proveedor",
                column: "Correo");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedor_Nombre",
                table: "Proveedor",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_Repuesto_Codigo",
                table: "Repuesto",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Repuesto_Nombre",
                table: "Repuesto",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_RepuestoPendienteOrden_IdOrdenMantenimiento",
                table: "RepuestoPendienteOrden",
                column: "IdOrdenMantenimiento");

            migrationBuilder.CreateIndex(
                name: "IX_RepuestoPendienteOrden_IdRepuesto",
                table: "RepuestoPendienteOrden",
                column: "IdRepuesto");

            migrationBuilder.CreateIndex(
                name: "IX_RepuestoProveedor_IdProveedor",
                table: "RepuestoProveedor",
                column: "IdProveedor");

            migrationBuilder.CreateIndex(
                name: "IX_RepuestosUtilizados_IdOrdenMantenimiento",
                table: "RepuestosUtilizados",
                column: "IdOrdenMantenimiento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rol_Nombre",
                table: "Rol",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tecnico_Correo",
                table: "Tecnico",
                column: "Correo");

            migrationBuilder.CreateIndex(
                name: "IX_Tecnico_Identificacion",
                table: "Tecnico",
                column: "Identificacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TecnicoEspecialidad_IdEspecialidad",
                table: "TecnicoEspecialidad",
                column: "IdEspecialidad");

            migrationBuilder.CreateIndex(
                name: "IX_TipoMantenimiento_IdEspecialidadRequerida",
                table: "TipoMantenimiento",
                column: "IdEspecialidadRequerida");

            migrationBuilder.CreateIndex(
                name: "IX_TipoMantenimiento_Nombre",
                table: "TipoMantenimiento",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_IdRol",
                table: "Usuario",
                column: "IdRol");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Login",
                table: "Usuario",
                column: "Login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetalleRepuestoOrden");

            migrationBuilder.DropTable(
                name: "HistorialEstadoActivo");

            migrationBuilder.DropTable(
                name: "HistorialEstadoOrden");

            migrationBuilder.DropTable(
                name: "LecturaUsoActivo");

            migrationBuilder.DropTable(
                name: "OrdenTecnico");

            migrationBuilder.DropTable(
                name: "RepuestoPendienteOrden");

            migrationBuilder.DropTable(
                name: "RepuestoProveedor");

            migrationBuilder.DropTable(
                name: "TecnicoEspecialidad");

            migrationBuilder.DropTable(
                name: "RepuestosUtilizados");

            migrationBuilder.DropTable(
                name: "Proveedor");

            migrationBuilder.DropTable(
                name: "Repuesto");

            migrationBuilder.DropTable(
                name: "Tecnico");

            migrationBuilder.DropTable(
                name: "OrdenMantenimiento");

            migrationBuilder.DropTable(
                name: "Activo");

            migrationBuilder.DropTable(
                name: "EstadoOrden");

            migrationBuilder.DropTable(
                name: "TipoMantenimiento");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "CategoriaActivo");

            migrationBuilder.DropTable(
                name: "EstadoActivo");

            migrationBuilder.DropTable(
                name: "Especialidad");

            migrationBuilder.DropTable(
                name: "Rol");
        }
    }
}
