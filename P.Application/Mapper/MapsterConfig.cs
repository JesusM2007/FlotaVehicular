using P.Domain.DTO;
using P.Domain.Entities;
using Mapster;

namespace P.Application.Mapper
{
    public static class MapsterConfig
    {
        public static void Configure()
        {
            TypeAdapterConfig<Usuario, UsuarioDto>.NewConfig()
                .Map(dest => dest.IdUsuario, src => src.IdUsuario)
                .Map(dest => dest.IdRol, src => src.IdRol)
                .Map(dest => dest.NombreCompleto, src => src.NombreCompleto)
                .Map(dest => dest.Login, src => src.Login)
                .Map(dest => dest.RolNombre, src => src.Rol.Nombre)
                .Map(dest => dest.Activo, src => src.Activo)
                .Map(dest => dest.FechaCreacion, src => src.FechaCreacion);

            TypeAdapterConfig<Rol, RolDto>.NewConfig()
                .Map(dest => dest.IdRol, src => src.IdRol)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion);

            TypeAdapterConfig<Activo, ActivoDto>.NewConfig()
                .Map(dest => dest.IdActivo, src => src.IdActivo)
                .Map(dest => dest.IdCategoriaActivo, src => src.IdCategoriaActivo)
                .Map(dest => dest.IdEstadoActivo, src => src.IdEstadoActivo)
                .Map(dest => dest.Codigo, src => src.Codigo)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion)
                .Map(dest => dest.FechaAdquisicion, src => src.FechaAdquisicion)
                .Map(dest => dest.CostoReferencia, src => src.CostoReferencia)
                .Map(dest => dest.ImagenUrl, src => src.ImagenUrl)
                .Map(dest => dest.Marca, src => src.Marca)
                .Map(dest => dest.Modelo, src => src.Modelo)
                .Map(dest => dest.NumeroSerie, src => src.NumeroSerie)
                .Map(dest => dest.Ubicacion, src => src.Ubicacion)
                .Map(dest => dest.Criticidad, src => src.Criticidad)
                .Map(dest => dest.HorasUsoUltimoPreventivo, src => src.HorasUsoUltimoPreventivo)
                .Map(dest => dest.IntervaloMantenimientoHoras, src => src.IntervaloMantenimientoHoras);

            TypeAdapterConfig<CategoriaActivo, CategoriaActivoDto>.NewConfig()
                .Map(dest => dest.IdCategoriaActivo, src => src.IdCategoriaActivo)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion)
                .Map(dest => dest.IntervaloMantenimientoHoras, src => src.IntervaloMantenimientoHoras)
                .Map(dest => dest.MargenAvisoHoras, src => src.MargenAvisoHoras);

            TypeAdapterConfig<DetalleRepuestoOrden, DetalleRepuestoOrdenDto>.NewConfig()
                .Map(dest => dest.IdDetalleRepuestoOrden, src => src.IdDetalleRepuestoOrden)
                .Map(dest => dest.IdRepuestosUtilizados, src => src.IdRepuestosUtilizados)
                .Map(dest => dest.IdRepuesto, src => src.IdRepuesto)
                .Map(dest => dest.Cantidad, src => src.Cantidad)
                .Map(dest => dest.CostoUnitarioAplicado, src => src.CostoUnitarioAplicado)
                .Map(dest => dest.FechaUso, src => src.FechaUso)
                .Map(dest => dest.Subtotal, src => src.Subtotal);

            TypeAdapterConfig<Especialidad, EspecialidadDto>.NewConfig()
                .Map(dest => dest.IdEspecialidad, src => src.IdEspecialidad)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion);

            TypeAdapterConfig<EstadoActivo, EstadoActivoDto>.NewConfig()
                .Map(dest => dest.IdEstadoActivo, src => src.IdEstadoActivo)
                .Map(dest => dest.Nombre, src => src.Nombre);

            TypeAdapterConfig<EstadoOrden, EstadoOrdenDto>.NewConfig()
                .Map(dest => dest.IdEstadoOrden, src => src.IdEstadoOrden)
                .Map(dest => dest.Nombre, src => src.Nombre);

            TypeAdapterConfig<HistorialEstadoActivo, HistorialEstadoActivoDto>.NewConfig()
                .Map(dest => dest.IdHistorialEstadoActivo, src => src.IdHistorialEstadoActivo)
                .Map(dest => dest.IdActivo, src => src.IdActivo)
                .Map(dest => dest.IdEstadoAnterior, src => src.IdEstadoAnterior)
                .Map(dest => dest.IdEstadoNuevo, src => src.IdEstadoNuevo)
                .Map(dest => dest.IdUsuario, src => src.IdUsuario)
                .Map(dest => dest.FechaCambio, src => src.FechaCambio)
                .Map(dest => dest.Observacion, src => src.Observacion);

            TypeAdapterConfig<HistorialEstadoOrden, HistorialEstadoOrdenDto>.NewConfig()
                .Map(dest => dest.IdHistorialEstadoOrden, src => src.IdHistorialEstadoOrden)
                .Map(dest => dest.IdOrdenMantenimiento, src => src.IdOrdenMantenimiento)
                .Map(dest => dest.IdEstadoAnterior, src => src.IdEstadoAnterior)
                .Map(dest => dest.IdEstadoNuevo, src => src.IdEstadoNuevo)
                .Map(dest => dest.IdUsuario, src => src.IdUsuario)
                .Map(dest => dest.FechaCambio, src => src.FechaCambio)
                .Map(dest => dest.Observacion, src => src.Observacion);

            TypeAdapterConfig<LecturaUsoActivo, LecturaUsoActivoDto>.NewConfig()
                .Map(dest => dest.IdLecturaUsoActivo, src => src.IdLecturaUsoActivo)
                .Map(dest => dest.IdActivo, src => src.IdActivo)
                .Map(dest => dest.IdUsuarioRegistro, src => src.IdUsuarioRegistro)
                .Map(dest => dest.FechaLectura, src => src.FechaLectura)
                .Map(dest => dest.HorasAcumuladas, src => src.HorasAcumuladas);

            TypeAdapterConfig<OrdenMantenimiento, OrdenMantenimientoDto>.NewConfig()
                .Map(dest => dest.IdOrdenMantenimiento, src => src.IdOrdenMantenimiento)
                .Map(dest => dest.IdActivo, src => src.IdActivo)
                .Map(dest => dest.IdTipoMantenimiento, src => src.IdTipoMantenimiento)
                .Map(dest => dest.IdEstadoOrden, src => src.IdEstadoOrden)
                .Map(dest => dest.IdUsuarioSolicitante, src => src.IdUsuarioSolicitante)
                .Map(dest => dest.Codigo, src => src.Codigo)
                .Map(dest => dest.Motivo, src => src.Motivo)
                .Map(dest => dest.Diagnostico, src => src.Diagnostico)
                .Map(dest => dest.Prioridad, src => src.Prioridad)
                .Map(dest => dest.FechaSolicitud, src => src.FechaSolicitud)
                .Map(dest => dest.FechaProgramada, src => src.FechaProgramada)
                .Map(dest => dest.FechaCierre, src => src.FechaCierre)
                .Map(dest => dest.CostoTotal, src => src.CostoTotal);

            TypeAdapterConfig<OrdenTecnico, OrdenTecnicoDto>.NewConfig()
                .Map(dest => dest.IdOrdenMantenimiento, src => src.IdOrdenMantenimiento)
                .Map(dest => dest.IdTecnico, src => src.IdTecnico)
                .Map(dest => dest.FechaAsignacion, src => src.FechaAsignacion)
                .Map(dest => dest.HorasTrabajadas, src => src.HorasTrabajadas)
                .Map(dest => dest.TarifaHoraAplicada, src => src.TarifaHoraAplicada);

            TypeAdapterConfig<Proveedor, ProveedorDto>.NewConfig()
                .Map(dest => dest.IdProveedor, src => src.IdProveedor)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Contacto, src => src.Contacto)
                .Map(dest => dest.Telefono, src => src.Telefono)
                .Map(dest => dest.Correo, src => src.Correo)
                .Map(dest => dest.Direccion, src => src.Direccion)
                .Map(dest => dest.CondicionesGenerales, src => src.CondicionesGenerales);

            TypeAdapterConfig<Repuesto, RepuestoDto>.NewConfig()
                .Map(dest => dest.IdRepuesto, src => src.IdRepuesto)
                .Map(dest => dest.Codigo, src => src.Codigo)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion)
                .Map(dest => dest.UnidadMedida, src => src.UnidadMedida)
                .Map(dest => dest.StockActual, src => src.StockActual)
                .Map(dest => dest.StockMinimo, src => src.StockMinimo);

            TypeAdapterConfig<RepuestoPendienteOrden, RepuestoPendienteOrdenDto>.NewConfig()
                .Map(dest => dest.IdRepuestoPendienteOrden, src => src.IdRepuestoPendienteOrden)
                .Map(dest => dest.IdOrdenMantenimiento, src => src.IdOrdenMantenimiento)
                .Map(dest => dest.IdRepuesto, src => src.IdRepuesto)
                .Map(dest => dest.CantidadPendiente, src => src.CantidadPendiente)
                .Map(dest => dest.FechaSolicitud, src => src.FechaSolicitud)
                .Map(dest => dest.Estado, src => src.Estado);

            TypeAdapterConfig<RepuestoProveedor, RepuestoProveedorDto>.NewConfig()
                .Map(dest => dest.IdRepuesto, src => src.IdRepuesto)
                .Map(dest => dest.IdProveedor, src => src.IdProveedor)
                .Map(dest => dest.PrecioOfrecido, src => src.PrecioOfrecido)
                .Map(dest => dest.TiempoEntregaDias, src => src.TiempoEntregaDias)
                .Map(dest => dest.Descripcion, src => src.Descripcion);

            TypeAdapterConfig<RepuestosUtilizados, RepuestosUtilizadosDto>.NewConfig()
                .Map(dest => dest.IdRepuestosUtilizados, src => src.IdRepuestosUtilizados)
                .Map(dest => dest.IdOrdenMantenimiento, src => src.IdOrdenMantenimiento)
                .Map(dest => dest.FechaRegistro, src => src.FechaRegistro)
                .Map(dest => dest.CostoTotal, src => src.CostoTotal);

            TypeAdapterConfig<Tecnico, TecnicoDto>.NewConfig()
                .Map(dest => dest.IdTecnico, src => src.IdTecnico)
                .Map(dest => dest.Identificacion, src => src.Identificacion)
                .Map(dest => dest.NombreCompleto, src => src.NombreCompleto)
                .Map(dest => dest.Telefono, src => src.Telefono)
                .Map(dest => dest.Correo, src => src.Correo)
                .Map(dest => dest.Disponible, src => src.Disponible)
                .Map(dest => dest.TarifaHora, src => src.TarifaHora)
                .Map(dest => dest.Activo, src => src.Activo);

            TypeAdapterConfig<TecnicoEspecialidad, TecnicoEspecialidadDto>.NewConfig()
                .Map(dest => dest.IdTecnico, src => src.IdTecnico)
                .Map(dest => dest.IdEspecialidad, src => src.IdEspecialidad)
                .Map(dest => dest.NivelCertificacion, src => src.NivelCertificacion)
                .Map(dest => dest.FechaObtencion, src => src.FechaObtencion);

            TypeAdapterConfig<TipoMantenimiento, TipoMantenimientoDto>.NewConfig()
                .Map(dest => dest.IdTipoMantenimiento, src => src.IdTipoMantenimiento)
                .Map(dest => dest.IdEspecialidadRequerida, src => src.IdEspecialidadRequerida)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion)
                .Map(dest => dest.Modalidad, src => src.Modalidad);
        }
    }
}
