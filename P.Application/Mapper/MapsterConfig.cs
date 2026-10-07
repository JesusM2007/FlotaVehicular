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

            // Activo -> ActivoListDto (listas): los escalares con el mismo nombre se copian solos;
            // solo se mapea lo que viene de las relaciones cargadas con Include.
            TypeAdapterConfig<Activo, ActivoListDto>.NewConfig()
                .Map(dest => dest.NombreCategoria, src => src.CategoriaActivo.Nombre)
                .Map(dest => dest.MargenAvisoHoras, src => src.CategoriaActivo.MargenAvisoHoras)
                .Map(dest => dest.NombreEstado, src => src.EstadoActivo.Nombre);

            // Activo -> ActivoDetailDto (detalle): escalares explicitos como referencia + nombres aplanados.
            TypeAdapterConfig<Activo, ActivoDetailDto>.NewConfig()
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
                .Map(dest => dest.IntervaloMantenimientoHoras, src => src.IntervaloMantenimientoHoras)
                .Map(dest => dest.NombreCategoria, src => src.CategoriaActivo.Nombre)
                .Map(dest => dest.NombreEstado, src => src.EstadoActivo.Nombre);

            TypeAdapterConfig<CategoriaActivo, CategoriaActivoDto>.NewConfig()
                .Map(dest => dest.IdCategoriaActivo, src => src.IdCategoriaActivo)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion)
                .Map(dest => dest.IntervaloMantenimientoHoras, src => src.IntervaloMantenimientoHoras)
                .Map(dest => dest.MargenAvisoHoras, src => src.MargenAvisoHoras);

            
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

            // OrdenMantenimiento -> OrdenMantenimientoListDto (listas): los escalares con el mismo
            // nombre se copian solos; solo se mapean los nombres aplanados de las relaciones.
            TypeAdapterConfig<OrdenMantenimiento, OrdenMantenimientoListDto>.NewConfig()
                .Map(dest => dest.CodigoActivo, src => src.Activo.Codigo)
                .Map(dest => dest.NombreActivo, src => src.Activo.Nombre)
                .Map(dest => dest.NombreTipoMantenimiento, src => src.TipoMantenimiento.Nombre)
                .Map(dest => dest.NombreEstadoOrden, src => src.EstadoOrden.Nombre)
                .Map(dest => dest.NombreUsuarioSolicitante, src => src.UsuarioSolicitante.NombreCompleto);

            // OrdenMantenimiento -> OrdenMantenimientoDetailDto (detalle): escalares + nombres aplanados
            // + colecciones anidadas. La tabla intermedia OrdenTecnico no se expone: se salta hacia Tecnico.
            TypeAdapterConfig<OrdenMantenimiento, OrdenMantenimientoDetailDto>.NewConfig()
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
                .Map(dest => dest.CostoTotal, src => src.CostoTotal)
                .Map(dest => dest.CodigoActivo, src => src.Activo.Codigo)
                .Map(dest => dest.NombreActivo, src => src.Activo.Nombre)
                .Map(dest => dest.NombreTipoMantenimiento, src => src.TipoMantenimiento.Nombre)
                .Map(dest => dest.NombreEstadoOrden, src => src.EstadoOrden.Nombre)
                .Map(dest => dest.NombreUsuarioSolicitante, src => src.UsuarioSolicitante.NombreCompleto)
                .Map(dest => dest.Tecnicos, src => src.OrdenTecnicos
                    .Select(ot => new TecnicoAsignadoDto
                    {
                        IdTecnico = ot.IdTecnico,
                        Identificacion = ot.Tecnico.Identificacion,
                        NombreCompleto = ot.Tecnico.NombreCompleto,
                        Telefono = ot.Tecnico.Telefono,
                        FechaAsignacion = ot.FechaAsignacion,
                        HorasTrabajadas = ot.HorasTrabajadas,
                        TarifaHoraAplicada = ot.TarifaHoraAplicada
                    })
                    .OrderBy(t => t.NombreCompleto).ToList())
                .Map(dest => dest.Repuestos, src => src.RepuestosUtilizados == null
                    ? new List<RepuestoUtilizadoDto>()
                    : src.RepuestosUtilizados.DetallesRepuestoOrden
                        .Select(d => new RepuestoUtilizadoDto
                        {
                            IdDetalleRepuestoOrden = d.IdDetalleRepuestoOrden,
                            IdRepuesto = d.IdRepuesto,
                            CodigoRepuesto = d.Repuesto.Codigo,
                            NombreRepuesto = d.Repuesto.Nombre,
                            Cantidad = d.Cantidad,
                            CostoUnitarioAplicado = d.CostoUnitarioAplicado,
                            FechaUso = d.FechaUso,
                            Subtotal = d.Subtotal
                        })
                        .OrderBy(r => r.NombreRepuesto).ToList())
                .Map(dest => dest.Historial, src => src.HistorialesEstadoOrden
                    .OrderByDescending(h => h.FechaCambio)
                    .Select(h => new EstadoOrdenCambioDto
                    {
                        IdHistorialEstadoOrden = h.IdHistorialEstadoOrden,
                        NombreEstadoAnterior = h.EstadoAnterior == null ? null : h.EstadoAnterior.Nombre,
                        NombreEstadoNuevo = h.EstadoNuevo == null ? null : h.EstadoNuevo.Nombre,
                        FechaCambio = h.FechaCambio,
                        Observacion = h.Observacion
                    }).ToList());

            
            TypeAdapterConfig<Proveedor, ProveedorDto>.NewConfig()
                .Map(dest => dest.IdProveedor, src => src.IdProveedor)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Contacto, src => src.Contacto)
                .Map(dest => dest.Telefono, src => src.Telefono)
                .Map(dest => dest.Correo, src => src.Correo)
                .Map(dest => dest.Direccion, src => src.Direccion)
                .Map(dest => dest.CondicionesGenerales, src => src.CondicionesGenerales);

            // Repuesto -> RepuestoListDto (listas): escalares + campo calculado por el mapper.
            TypeAdapterConfig<Repuesto, RepuestoListDto>.NewConfig()
                .Map(dest => dest.IdRepuesto, src => src.IdRepuesto)
                .Map(dest => dest.Codigo, src => src.Codigo)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion)
                .Map(dest => dest.UnidadMedida, src => src.UnidadMedida)
                .Map(dest => dest.StockActual, src => src.StockActual)
                .Map(dest => dest.StockMinimo, src => src.StockMinimo)
                .Map(dest => dest.StockStatus, src => src.StockActual < src.StockMinimo ? "StockBajo" : "Disponible");

            // Repuesto -> RepuestoDetailDto (detalle): escalares + calculado + proveedores anidados.
            // La tabla intermedia RepuestoProveedor no se expone: se conserva precio y tiempo de entrega.
            TypeAdapterConfig<Repuesto, RepuestoDetailDto>.NewConfig()
                .Map(dest => dest.IdRepuesto, src => src.IdRepuesto)
                .Map(dest => dest.Codigo, src => src.Codigo)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion)
                .Map(dest => dest.UnidadMedida, src => src.UnidadMedida)
                .Map(dest => dest.StockActual, src => src.StockActual)
                .Map(dest => dest.StockMinimo, src => src.StockMinimo)
                .Map(dest => dest.StockStatus, src => src.StockActual < src.StockMinimo ? "StockBajo" : "Disponible")
                .Map(dest => dest.Proveedores, src => src.RepuestoProveedores
                    .Select(rp => new ProveedorRepuestoDto
                    {
                        IdProveedor = rp.IdProveedor,
                        NombreProveedor = rp.Proveedor.Nombre,
                        PrecioOfrecido = rp.PrecioOfrecido,
                        TiempoEntregaDias = rp.TiempoEntregaDias,
                        Descripcion = rp.Descripcion
                    })
                    .OrderBy(p => p.NombreProveedor).ToList());

            TypeAdapterConfig<RepuestoPendienteOrden, RepuestoPendienteOrdenDto>.NewConfig()
                .Map(dest => dest.IdRepuestoPendienteOrden, src => src.IdRepuestoPendienteOrden)
                .Map(dest => dest.IdOrdenMantenimiento, src => src.IdOrdenMantenimiento)
                .Map(dest => dest.IdRepuesto, src => src.IdRepuesto)
                .Map(dest => dest.CantidadPendiente, src => src.CantidadPendiente)
                .Map(dest => dest.FechaSolicitud, src => src.FechaSolicitud)
                .Map(dest => dest.Estado, src => src.Estado);

            
            
            // Tecnico -> TecnicoListDto (listas): todos los campos coinciden por nombre,
            // Mapster los copia por convencion, sin configuracion.

            // Tecnico -> TecnicoDetailDto (detalle): escalares + especialidades anidadas.
            // La tabla intermedia TecnicoEspecialidad no se expone: se conserva su Nivel y Fecha.
            TypeAdapterConfig<Tecnico, TecnicoDetailDto>.NewConfig()
                .Map(dest => dest.IdTecnico, src => src.IdTecnico)
                .Map(dest => dest.Identificacion, src => src.Identificacion)
                .Map(dest => dest.NombreCompleto, src => src.NombreCompleto)
                .Map(dest => dest.Telefono, src => src.Telefono)
                .Map(dest => dest.Correo, src => src.Correo)
                .Map(dest => dest.Disponible, src => src.Disponible)
                .Map(dest => dest.TarifaHora, src => src.TarifaHora)
                .Map(dest => dest.Activo, src => src.Activo)
                .Map(dest => dest.Especialidades, src => src.TecnicoEspecialidades
                    .Select(te => new EspecialidadTecnicoDto
                    {
                        IdEspecialidad = te.IdEspecialidad,
                        NombreEspecialidad = te.Especialidad.Nombre,
                        NivelCertificacion = te.NivelCertificacion,
                        FechaObtencion = te.FechaObtencion
                    })
                    .OrderBy(e => e.NombreEspecialidad).ToList());

            
            TypeAdapterConfig<TipoMantenimiento, TipoMantenimientoDto>.NewConfig()
                .Map(dest => dest.IdTipoMantenimiento, src => src.IdTipoMantenimiento)
                .Map(dest => dest.IdEspecialidadRequerida, src => src.IdEspecialidadRequerida)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion)
                .Map(dest => dest.Modalidad, src => src.Modalidad);
        }
    }
}
