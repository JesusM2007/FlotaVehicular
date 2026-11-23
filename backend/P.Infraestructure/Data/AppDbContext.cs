using Microsoft.EntityFrameworkCore;
using P.Domain.Entities;
using P.Infraestructure.Data.Seed;

namespace P.Infraestructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<CategoriaActivo> CategoriaActivo { get; set; }
    public DbSet<Activo> Activo { get; set; }
    public DbSet<LecturaUsoActivo> LecturaUsoActivo { get; set; }
    public DbSet<EstadoActivo> EstadoActivo { get; set; }
    public DbSet<Tecnico> Tecnico { get; set; }
    public DbSet<Especialidad> Especialidad { get; set; }
    public DbSet<TecnicoEspecialidad> TecnicoEspecialidad { get; set; }
    public DbSet<Repuesto> Repuesto { get; set; }
    public DbSet<Proveedor> Proveedor { get; set; }
    public DbSet<RepuestoProveedor> RepuestoProveedor { get; set; }
    public DbSet<TipoMantenimiento> TipoMantenimiento { get; set; }
    public DbSet<OrdenMantenimiento> OrdenMantenimiento { get; set; }
    public DbSet<OrdenTecnico> OrdenTecnico { get; set; }
    public DbSet<RepuestosUtilizados> RepuestosUtilizados { get; set; }
    public DbSet<DetalleRepuestoOrden> DetalleRepuestoOrden { get; set; }
    public DbSet<RepuestoPendienteOrden> RepuestoPendienteOrden { get; set; }
    public DbSet<EstadoOrden> EstadoOrden { get; set; }
    public DbSet<Rol> Rol { get; set; }
    public DbSet<Usuario> Usuario { get; set; }
    public DbSet<HistorialEstadoActivo> HistorialEstadoActivo { get; set; }
    public DbSet<HistorialEstadoOrden> HistorialEstadoOrden { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // CategoriaActivo
        modelBuilder.Entity<CategoriaActivo>(entity =>
        {
            entity.HasKey(e => e.IdCategoriaActivo);
            entity.HasIndex(e => e.Nombre).IsUnique();
            entity.Property(e => e.IdCategoriaActivo).ValueGeneratedNever();
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.IntervaloMantenimientoKilometros).HasPrecision(18, 2);
            entity.Property(e => e.MargenAvisoKilometros).HasPrecision(18, 2);
        });

        // Activo
        modelBuilder.Entity<Activo>(entity =>
        {
            entity.HasKey(e => e.IdActivo);
            entity.HasIndex(e => e.Codigo).IsUnique();
            entity.HasIndex(e => e.Nombre);
            entity.Property(e => e.IdActivo).ValueGeneratedNever();
            entity.Property(e => e.Codigo).HasMaxLength(50);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.ImagenUrl).HasMaxLength(2048);
            entity.Property(e => e.Marca).HasMaxLength(80);
            entity.Property(e => e.Modelo).HasMaxLength(80);
            entity.HasIndex(e => e.Placa).IsUnique();
            entity.Property(e => e.Placa).HasMaxLength(20);
            entity.HasIndex(e => e.Vin).IsUnique();
            // Se conserva longitud de base de datos compatible con el antiguo número de serie.
            // El DTO limita nuevos VIN al estándar de 17 caracteres.
            entity.Property(e => e.Vin).HasMaxLength(100);
            entity.Property(e => e.TipoCombustible).HasMaxLength(20);
            entity.Property(e => e.Ubicacion).HasMaxLength(200);
            entity.Property(e => e.Criticidad).HasMaxLength(30);
            entity.Property(e => e.CostoReferencia).HasPrecision(18, 2);
            entity.Property(e => e.KilometrajeUltimoPreventivo).HasPrecision(18, 2);
            entity.Property(e => e.IntervaloMantenimientoKilometros).HasPrecision(18, 2);
            entity.Property(e => e.FechaAdquisicion).HasColumnType("date");
            entity.Property(e => e.FechaBaja).IsRequired(false);

            entity.HasOne(d => d.CategoriaActivo)
                .WithMany(p => p.Activos)
                .HasForeignKey(d => d.IdCategoriaActivo)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EstadoActivo)
                .WithMany(p => p.Activos)
                .HasForeignKey(d => d.IdEstadoActivo)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // LecturaUsoActivo
        modelBuilder.Entity<LecturaUsoActivo>(entity =>
        {
            entity.HasKey(e => e.IdLecturaUsoActivo);
            entity.Property(e => e.IdLecturaUsoActivo).ValueGeneratedNever();
            entity.Property(e => e.KilometrajeAcumulado).HasPrecision(18, 2);
            entity.Property(e => e.FechaLectura).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Activo)
                .WithMany(p => p.LecturasUsoActivo)
                .HasForeignKey(d => d.IdActivo)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.UsuarioRegistro)
                .WithMany(p => p.LecturasUsoRegistradas)
                .HasForeignKey(d => d.IdUsuarioRegistro)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // EstadoActivo
        modelBuilder.Entity<EstadoActivo>(entity =>
        {
            entity.HasKey(e => e.IdEstadoActivo);
            entity.HasIndex(e => e.Nombre).IsUnique();
            entity.Property(e => e.IdEstadoActivo).ValueGeneratedNever();
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        // Tecnico
        modelBuilder.Entity<Tecnico>(entity =>
        {
            entity.HasKey(e => e.IdTecnico);
            entity.HasIndex(e => e.Identificacion).IsUnique();
            entity.HasIndex(e => e.Correo);
            entity.Property(e => e.IdTecnico).ValueGeneratedNever();
            entity.Property(e => e.Identificacion).HasMaxLength(30);
            entity.Property(e => e.NombreCompleto).HasMaxLength(150);
            entity.Property(e => e.Telefono).HasMaxLength(20);
            entity.Property(e => e.Correo).HasMaxLength(100);
            entity.Property(e => e.TarifaHora).HasPrecision(18, 2);
        });

        // Especialidad
        modelBuilder.Entity<Especialidad>(entity =>
        {
            entity.HasKey(e => e.IdEspecialidad);
            entity.HasIndex(e => e.Nombre).IsUnique();
            entity.Property(e => e.IdEspecialidad).ValueGeneratedNever();
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
        });

        // TecnicoEspecialidad: clave compuesta
        modelBuilder.Entity<TecnicoEspecialidad>(entity =>
        {
            entity.HasKey(e => new { e.IdTecnico, e.IdEspecialidad });
            entity.Property(e => e.NivelCertificacion).HasMaxLength(100);
            entity.Property(e => e.FechaObtencion).HasColumnType("date");

            entity.HasOne(d => d.Tecnico)
                .WithMany(p => p.TecnicoEspecialidades)
                .HasForeignKey(d => d.IdTecnico)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Especialidad)
                .WithMany(p => p.TecnicoEspecialidades)
                .HasForeignKey(d => d.IdEspecialidad)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Repuesto
        modelBuilder.Entity<Repuesto>(entity =>
        {
            entity.HasKey(e => e.IdRepuesto);
            entity.HasIndex(e => e.Codigo).IsUnique();
            entity.HasIndex(e => e.Nombre);
            entity.Property(e => e.IdRepuesto).ValueGeneratedNever();
            entity.Property(e => e.Codigo).HasMaxLength(50);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.UnidadMedida).HasMaxLength(30);
            entity.Property(e => e.StockActual).HasPrecision(18, 2);
            entity.Property(e => e.StockMinimo).HasPrecision(18, 2);
        });

        // Proveedor
        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.IdProveedor);
            entity.HasIndex(e => e.Nombre);
            entity.HasIndex(e => e.Correo);
            entity.Property(e => e.IdProveedor).ValueGeneratedNever();
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.Contacto).HasMaxLength(150);
            entity.Property(e => e.Telefono).HasMaxLength(20);
            entity.Property(e => e.Correo).HasMaxLength(100);
            entity.Property(e => e.Direccion).HasMaxLength(250);
            entity.Property(e => e.CondicionesGenerales).HasMaxLength(1000);
        });

        // RepuestoProveedor: clave compuesta
        modelBuilder.Entity<RepuestoProveedor>(entity =>
        {
            entity.HasKey(e => new { e.IdRepuesto, e.IdProveedor });
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.PrecioOfrecido).HasPrecision(18, 2);

            entity.HasOne(d => d.Repuesto)
                .WithMany(p => p.RepuestoProveedores)
                .HasForeignKey(d => d.IdRepuesto)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Proveedor)
                .WithMany(p => p.RepuestoProveedores)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // TipoMantenimiento
        modelBuilder.Entity<TipoMantenimiento>(entity =>
        {
            entity.HasKey(e => e.IdTipoMantenimiento);
            entity.HasIndex(e => e.Nombre);
            entity.Property(e => e.IdTipoMantenimiento).ValueGeneratedNever();
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Modalidad).HasMaxLength(20);

            entity.HasOne(d => d.EspecialidadRequerida)
                .WithMany(p => p.TiposMantenimiento)
                .HasForeignKey(d => d.IdEspecialidadRequerida)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // OrdenMantenimiento
        modelBuilder.Entity<OrdenMantenimiento>(entity =>
        {
            entity.HasKey(e => e.IdOrdenMantenimiento);
            entity.HasIndex(e => e.Codigo).IsUnique();
            entity.Property(e => e.IdOrdenMantenimiento).ValueGeneratedNever();
            entity.Property(e => e.Codigo).HasMaxLength(50);
            entity.Property(e => e.Motivo).HasMaxLength(2000);
            entity.Property(e => e.Diagnostico).HasMaxLength(2000).IsRequired(false);
            entity.Property(e => e.Prioridad).HasMaxLength(30);
            entity.Property(e => e.CostoTotal).HasPrecision(18, 2);
            entity.Property(e => e.FechaSolicitud).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.FechaProgramada).IsRequired(false);
            entity.Property(e => e.FechaCierre).IsRequired(false);

            entity.HasOne(d => d.Activo)
                .WithMany(p => p.OrdenesMantenimiento)
                .HasForeignKey(d => d.IdActivo)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.TipoMantenimiento)
                .WithMany(p => p.OrdenesMantenimiento)
                .HasForeignKey(d => d.IdTipoMantenimiento)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EstadoOrden)
                .WithMany(p => p.OrdenesMantenimiento)
                .HasForeignKey(d => d.IdEstadoOrden)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.UsuarioSolicitante)
                .WithMany(p => p.OrdenesSolicitadas)
                .HasForeignKey(d => d.IdUsuarioSolicitante)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // OrdenTecnico: clave compuesta
        modelBuilder.Entity<OrdenTecnico>(entity =>
        {
            entity.HasKey(e => new { e.IdOrdenMantenimiento, e.IdTecnico });
            entity.Property(e => e.HorasTrabajadas).HasPrecision(18, 2);
            entity.Property(e => e.TarifaHoraAplicada).HasPrecision(18, 2);
            entity.Property(e => e.FechaAsignacion).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.OrdenMantenimiento)
                .WithMany(p => p.OrdenTecnicos)
                .HasForeignKey(d => d.IdOrdenMantenimiento)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Tecnico)
                .WithMany(p => p.OrdenTecnicos)
                .HasForeignKey(d => d.IdTecnico)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // RepuestosUtilizados: una cabecera de repuestos por orden
        modelBuilder.Entity<RepuestosUtilizados>(entity =>
        {
            entity.HasKey(e => e.IdRepuestosUtilizados);
            entity.Property(e => e.IdRepuestosUtilizados).ValueGeneratedNever();
            entity.Property(e => e.CostoTotal).HasPrecision(18, 2);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.OrdenMantenimiento)
                .WithOne(p => p.RepuestosUtilizados)
                .HasForeignKey<RepuestosUtilizados>(d => d.IdOrdenMantenimiento)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // DetalleRepuestoOrden
        modelBuilder.Entity<DetalleRepuestoOrden>(entity =>
        {
            entity.HasKey(e => e.IdDetalleRepuestoOrden);
            entity.Property(e => e.IdDetalleRepuestoOrden).ValueGeneratedNever();
            entity.Property(e => e.Cantidad).HasPrecision(18, 2);
            entity.Property(e => e.CostoUnitarioAplicado).HasPrecision(18, 2);
            entity.Property(e => e.FechaUso).HasDefaultValueSql("(sysdatetime())");

            // Subtotal se calcula en la entidad: Cantidad * CostoUnitarioAplicado.
            entity.Ignore(e => e.Subtotal);

            entity.HasOne(d => d.RepuestosUtilizados)
                .WithMany(p => p.DetallesRepuestoOrden)
                .HasForeignKey(d => d.IdRepuestosUtilizados)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Repuesto)
                .WithMany(p => p.DetallesRepuestoOrden)
                .HasForeignKey(d => d.IdRepuesto)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // RepuestoPendienteOrden
        modelBuilder.Entity<RepuestoPendienteOrden>(entity =>
        {
            entity.HasKey(e => e.IdRepuestoPendienteOrden);
            entity.Property(e => e.IdRepuestoPendienteOrden).ValueGeneratedNever();
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.CantidadPendiente).HasPrecision(18, 2);
            entity.Property(e => e.FechaSolicitud).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.OrdenMantenimiento)
                .WithMany(p => p.RepuestosPendientesOrden)
                .HasForeignKey(d => d.IdOrdenMantenimiento)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Repuesto)
                .WithMany(p => p.RepuestosPendientesOrden)
                .HasForeignKey(d => d.IdRepuesto)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // EstadoOrden
        modelBuilder.Entity<EstadoOrden>(entity =>
        {
            entity.HasKey(e => e.IdEstadoOrden);
            entity.HasIndex(e => e.Nombre).IsUnique();
            entity.Property(e => e.IdEstadoOrden).ValueGeneratedNever();
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        // Rol
        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol);
            entity.HasIndex(e => e.Nombre).IsUnique();
            entity.Property(e => e.IdRol).ValueGeneratedNever();
            entity.Property(e => e.Nombre).HasMaxLength(30);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
        });

        // Usuario
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario);
            entity.HasIndex(e => e.Login).IsUnique();
            entity.Property(e => e.IdUsuario).ValueGeneratedNever();
            entity.Property(e => e.NombreCompleto).HasMaxLength(150);
            entity.Property(e => e.Login).HasMaxLength(50);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.FechaUltimoAcceso).IsRequired(false);

            entity.HasOne(d => d.Rol)
                .WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // HistorialEstadoActivo
        modelBuilder.Entity<HistorialEstadoActivo>(entity =>
        {
            entity.HasKey(e => e.IdHistorialEstadoActivo);
            entity.Property(e => e.IdHistorialEstadoActivo).ValueGeneratedNever();
            entity.Property(e => e.Observacion).HasMaxLength(1000).IsRequired(false);
            entity.Property(e => e.FechaCambio).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Activo)
                .WithMany(p => p.HistorialesEstadoActivo)
                .HasForeignKey(d => d.IdActivo)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EstadoAnterior)
                .WithMany(p => p.HistorialesComoEstadoAnterior)
                .HasForeignKey(d => d.IdEstadoAnterior)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EstadoNuevo)
                .WithMany(p => p.HistorialesComoEstadoNuevo)
                .HasForeignKey(d => d.IdEstadoNuevo)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Usuario)
                .WithMany(p => p.HistorialesEstadoActivo)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.OrdenMantenimiento)
                .WithMany(p => p.HistorialesEstadoActivoCausados)
                .HasForeignKey(d => d.IdOrdenMantenimiento)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // HistorialEstadoOrden
        modelBuilder.Entity<HistorialEstadoOrden>(entity =>
        {
            entity.HasKey(e => e.IdHistorialEstadoOrden);
            entity.Property(e => e.IdHistorialEstadoOrden).ValueGeneratedNever();
            entity.Property(e => e.Observacion).HasMaxLength(1000).IsRequired(false);
            entity.Property(e => e.FechaCambio).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.OrdenMantenimiento)
                .WithMany(p => p.HistorialesEstadoOrden)
                .HasForeignKey(d => d.IdOrdenMantenimiento)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EstadoAnterior)
                .WithMany(p => p.HistorialesComoEstadoAnterior)
                .HasForeignKey(d => d.IdEstadoAnterior)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EstadoNuevo)
                .WithMany(p => p.HistorialesComoEstadoNuevo)
                .HasForeignKey(d => d.IdEstadoNuevo)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Usuario)
                .WithMany(p => p.HistorialesEstadoOrden)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed maestro de catálogos estáticos (HasData). Datos dinámicos: UseSeeding (MasterSeeder).
        modelBuilder.SeedCatalogs();
    }
}
