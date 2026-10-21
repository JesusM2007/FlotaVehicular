using P.Domain.DTO;
using P.Domain.Entities;
using Mapster;

namespace P.Application.Mapper
{
    public static class MapsterConfig
    {
        public static int AntiguedadAnios(DateTime fechaAdquisicion)
        {
            var hoy = DateTime.Today;
            var anios = hoy.Year - fechaAdquisicion.Year;
            if (fechaAdquisicion.Date.AddYears(anios) > hoy)
                anios--;
            return Math.Max(anios, 0);
        }

        /// <summary>
        /// Campo calculado del modulo G (rubros G7): dias completos transcurridos
        /// desde la fecha de solicitud hasta hoy. No se persiste: se deriva al mapear.
        /// Se encapsula en un metodo para que la regla este en un solo lugar y sea
        /// facil de explicar y de probar en la defensa.
        /// </summary>
        public static int DiasTranscurridos(DateTime fechaSolicitud)
        {
            // Las fechas se guardan en UTC (UtcNow) pero las del seeder son naive y
            // representan hora local. Se normaliza a local antes de comparar, o el
            // calculo sale corrido segun el desfase de zona horaria del servidor.
            var referencia = fechaSolicitud.Kind == DateTimeKind.Utc
                ? fechaSolicitud.ToLocalTime()
                : fechaSolicitud;

            var dias = (int)(DateTime.Now.Date - referencia.Date).TotalDays;

            // Una orden no puede tener días negativos: si la fecha es futura, es 0.
            return Math.Max(dias, 0);
        }

        public static void Configure()
        {
            TypeAdapterConfig<RepuestoGuardarDto, Repuesto>.NewConfig()
                .Ignore(d => d.IdRepuesto)
                .Ignore(d => d.RepuestoProveedores)
                .Ignore(d => d.DetallesRepuestoOrden)
                .Ignore(d => d.RepuestosPendientesOrden);

            TypeAdapterConfig<ProveedorGuardarDto, Proveedor>.NewConfig()
                .Ignore(d => d.IdProveedor)
                .Ignore(d => d.RepuestoProveedores);

            TypeAdapterConfig<RepuestoProveedor, ProveedorComparacionDto>.NewConfig()
                .Map(d => d.NombreProveedor, s => s.Proveedor.Nombre)
                .Ignore(d => d.Posicion)
                .Ignore(d => d.Puntaje);

            TypeAdapterConfig<TecnicoGuardarDto, Tecnico>.NewConfig()
                .Ignore(d => d.IdTecnico)
                .Ignore(d => d.TecnicoEspecialidades)
                .Ignore(d => d.OrdenTecnicos);

            TypeAdapterConfig<EspecialidadGuardarDto, Especialidad>.NewConfig()
                .Ignore(d => d.IdEspecialidad)
                .Ignore(d => d.TecnicoEspecialidades)
                .Ignore(d => d.TiposMantenimiento);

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
                .Map(dest => dest.AntiguedadAnios, src => AntiguedadAnios(src.FechaAdquisicion))
                .Ignore(dest => dest.CantidadOrdenes) // Conteo agrupado en SQL.
                .Map(dest => dest.NombreEstado, src => src.EstadoActivo.Nombre);

            TypeAdapterConfig<CategoriaActivo, CategoriaEnActivoDto>.NewConfig();
            TypeAdapterConfig<OrdenMantenimiento, OrdenEnActivoDto>.NewConfig()
                .Map(dest => dest.TipoMantenimiento, src => src.TipoMantenimiento.Nombre)
                .Map(dest => dest.Estado, src => src.EstadoOrden.Nombre);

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
                .Map(dest => dest.AntiguedadAnios, src => AntiguedadAnios(src.FechaAdquisicion))
                .Map(dest => dest.Categoria, src => src.CategoriaActivo)
                .Map(dest => dest.Ordenes, src => src.OrdenesMantenimiento.OrderByDescending(orden => orden.FechaSolicitud))
                .Ignore(dest => dest.CantidadOrdenes) // Conteo en SQL, también en el detalle.
                .Map(dest => dest.NombreEstado, src => src.EstadoActivo.Nombre);

            // ActivoGuardarDto -> Activo (alta y edicion): el cliente no define id, estado, baja ni navegaciones.
            TypeAdapterConfig<ActivoGuardarDto, Activo>.NewConfig()
                .Map(dest => dest.FechaAdquisicion, src => src.FechaAdquisicion!.Value)
                .Ignore(dest => dest.IdActivo)
                .Ignore(dest => dest.IdEstadoActivo)
                .Ignore(dest => dest.Eliminado)
                .Ignore(dest => dest.FechaBaja)
                .Ignore(dest => dest.ImagenUrl) // La imagen se administra por el endpoint multipart.
                .Ignore(dest => dest.CategoriaActivo)
                .Ignore(dest => dest.EstadoActivo)
                .Ignore(dest => dest.LecturasUsoActivo)
                .Ignore(dest => dest.OrdenesMantenimiento)
                .Ignore(dest => dest.HistorialesEstadoActivo);

            // =====================================================================
            // MODULO D - CATEGORIA DE ACTIVO
            // =====================================================================
            TypeAdapterConfig<CategoriaActivo, CategoriaActivoListDto>.NewConfig()
                .Map(dest => dest.IdCategoriaActivo, src => src.IdCategoriaActivo)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion)
                .Map(dest => dest.IntervaloMantenimientoHoras, src => src.IntervaloMantenimientoHoras)
                .Map(dest => dest.MargenAvisoHoras, src => src.MargenAvisoHoras)
                .Ignore(dest => dest.CantidadActivos); // COUNT en SQL, asignado por el servicio.

            TypeAdapterConfig<CategoriaActivo, CategoriaActivoDetailDto>.NewConfig()
                .Map(dest => dest.IdCategoriaActivo, src => src.IdCategoriaActivo)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion)
                .Map(dest => dest.IntervaloMantenimientoHoras, src => src.IntervaloMantenimientoHoras)
                .Map(dest => dest.MargenAvisoHoras, src => src.MargenAvisoHoras)
                .Ignore(dest => dest.CantidadActivos) // Lo obtiene el repositorio mediante COUNT en SQL.
                .Map(dest => dest.Activos,
                    src => src.Activos
                        .OrderBy(a => a.Codigo)
                        .Select(a => new ActivoEnCategoriaDto
                        {
                            Codigo = a.Codigo,
                            Nombre = a.Nombre,
                            Estado = a.EstadoActivo.Nombre
                        }).ToList());

            TypeAdapterConfig<CategoriaActivoCreateDto, CategoriaActivo>.NewConfig()
                .Map(dest => dest.Nombre, src => src.Nombre.Trim())
                .Ignore(dest => dest.IdCategoriaActivo)
                .Ignore(dest => dest.Activos);

            TypeAdapterConfig<CategoriaActivoUpdateDto, CategoriaActivo>.NewConfig()
                .Map(dest => dest.Nombre, src => src.Nombre.Trim())
                .Ignore(dest => dest.IdCategoriaActivo)
                .Ignore(dest => dest.Activos);

            TypeAdapterConfig<Activo, ActivoEnCategoriaDto>.NewConfig()
                .Map(dest => dest.Codigo, src => src.Codigo)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Estado, src => src.EstadoActivo.Nombre);

            TypeAdapterConfig<Especialidad, EspecialidadDto>.NewConfig()
                .Map(dest => dest.IdEspecialidad, src => src.IdEspecialidad)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Descripcion, src => src.Descripcion);

            TypeAdapterConfig<Especialidad, EspecialidadDetailDto>.NewConfig()
                .Map(dest => dest.Tecnicos, src => src.TecnicoEspecialidades.OrderBy(te => te.Tecnico.NombreCompleto));
            TypeAdapterConfig<TecnicoEspecialidad, TecnicoEnEspecialidadDto>.NewConfig()
                .Map(dest => dest.NombreCompleto, src => src.Tecnico.NombreCompleto)
                .Map(dest => dest.Disponible, src => src.Tecnico.Disponible);
            TypeAdapterConfig<EspecialidadCreateDto, Especialidad>.NewConfig()
                .Ignore(dest => dest.IdEspecialidad, dest => dest.TecnicoEspecialidades, dest => dest.TiposMantenimiento);
            TypeAdapterConfig<EspecialidadUpdateDto, Especialidad>.NewConfig()
                .Ignore(dest => dest.IdEspecialidad, dest => dest.TecnicoEspecialidades, dest => dest.TiposMantenimiento);
            TypeAdapterConfig<TecnicoCreateDto, Tecnico>.NewConfig()
                .Ignore(dest => dest.IdTecnico, dest => dest.TecnicoEspecialidades, dest => dest.OrdenTecnicos);
            TypeAdapterConfig<TecnicoUpdateDto, Tecnico>.NewConfig()
                .Ignore(dest => dest.IdTecnico, dest => dest.TecnicoEspecialidades, dest => dest.OrdenTecnicos);
            TypeAdapterConfig<TecnicoEspecialidadCreateDto, TecnicoEspecialidad>.NewConfig()
                .Map(dest => dest.FechaObtencion, src => src.FechaObtencion!.Value.Date)
                .Ignore(dest => dest.IdTecnico, dest => dest.Tecnico, dest => dest.Especialidad);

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

            // =====================================================================
            // MODULO G - ORDEN DE MANTENIMIENTO (alcance reducido del Avance 1)
            // Escalares con el mismo nombre se copian solos; se mapean los nombres
            // aplanados de las relaciones y el campo calculado de dias transcurridos.
            // No se mapean Diagnostico, FechaCierre ni CostoTotal: son del Avance 2.
            // =====================================================================
            TypeAdapterConfig<OrdenMantenimiento, OrdenMantenimientoListDto>.NewConfig()
                .Map(dest => dest.CodigoActivo, src => src.Activo.Codigo)
                .Map(dest => dest.NombreActivo, src => src.Activo.Nombre)
                .Map(dest => dest.EstadoActivo, src => src.Activo.EstadoActivo.Nombre)
                .Map(dest => dest.CategoriaActivo, src => src.Activo.CategoriaActivo.Nombre)
                .Map(dest => dest.NombreTipoMantenimiento, src => src.TipoMantenimiento.Nombre)
                .Map(dest => dest.NombreEstadoOrden, src => src.EstadoOrden.Nombre)
                .Map(dest => dest.NombreUsuarioSolicitante, src => src.UsuarioSolicitante.NombreCompleto)
                // Campo calculado (G7): no es columna, se deriva al mapear.
                .Map(dest => dest.DiasTranscurridos, src => DiasTranscurridos(src.FechaSolicitud));

            TypeAdapterConfig<OrdenMantenimiento, OrdenMantenimientoDetailDto>.NewConfig()
                .Map(dest => dest.IdOrdenMantenimiento, src => src.IdOrdenMantenimiento)
                .Map(dest => dest.IdActivo, src => src.IdActivo)
                .Map(dest => dest.IdTipoMantenimiento, src => src.IdTipoMantenimiento)
                .Map(dest => dest.IdEstadoOrden, src => src.IdEstadoOrden)
                .Map(dest => dest.IdUsuarioSolicitante, src => src.IdUsuarioSolicitante)
                .Map(dest => dest.Codigo, src => src.Codigo)
                .Map(dest => dest.Motivo, src => src.Motivo)
                .Map(dest => dest.Prioridad, src => src.Prioridad)
                .Map(dest => dest.FechaSolicitud, src => src.FechaSolicitud)
                .Map(dest => dest.FechaProgramada, src => src.FechaProgramada)
                // Rubro G6: el activo con id, codigo, nombre, estado actual y categoria.
                .Map(dest => dest.CodigoActivo, src => src.Activo.Codigo)
                .Map(dest => dest.NombreActivo, src => src.Activo.Nombre)
                .Map(dest => dest.EstadoActivo, src => src.Activo.EstadoActivo.Nombre)
                .Map(dest => dest.IdCategoriaActivo, src => src.Activo.IdCategoriaActivo)
                .Map(dest => dest.CategoriaActivo, src => src.Activo.CategoriaActivo.Nombre)
                .Map(dest => dest.NombreTipoMantenimiento, src => src.TipoMantenimiento.Nombre)
                .Map(dest => dest.NombreEstadoOrden, src => src.EstadoOrden.Nombre)
                .Map(dest => dest.NombreUsuarioSolicitante, src => src.UsuarioSolicitante.NombreCompleto)
                // Campo calculado (G7): no es columna, se deriva al mapear.
                .Map(dest => dest.DiasTranscurridos, src => DiasTranscurridos(src.FechaSolicitud));

            // DTO de entrada -> entidad. Se ignoran explicitamente los campos que el
            // cliente NO controla (rubro G10): el estado lo pone el servicio siempre en
            // "Solicitada" y el codigo correlativo tambien.
            TypeAdapterConfig<OrdenMantenimientoCreateDto, OrdenMantenimiento>.NewConfig()
                .Ignore(dest => dest.IdOrdenMantenimiento)      // lo calcula el repositorio (Max + 1)
                .Ignore(dest => dest.Codigo)                     // lo arma el servicio (ORD-AAAA-NNNN)
                .Ignore(dest => dest.IdEstadoOrden)              // lo fuerza el servicio en "Solicitada"
                .Ignore(dest => dest.IdUsuarioSolicitante)       // lo resuelve el servicio
                .Ignore(dest => dest.CostoTotal)                 // costo total: Avance 2
                .Ignore(dest => dest.Diagnostico)                // maquina de estados: Avance 2
                .Ignore(dest => dest.FechaCierre)               // cierre: Avance 2
                .Ignore(dest => dest.Activo)                     // basta con IdActivo
                .Ignore(dest => dest.TipoMantenimiento)          // basta con IdTipoMantenimiento
                .Ignore(dest => dest.EstadoOrden)               // lo define el servicio
                .Ignore(dest => dest.UsuarioSolicitante)         // lo define el servicio
                .Ignore(dest => dest.OrdenTecnicos)              // asignacion de tecnicos: Avance 2
                .Ignore(dest => dest.RepuestosUtilizados)        // repuestos utilizados: Avance 2
                .Ignore(dest => dest.RepuestosPendientesOrden)  // espera de repuesto: Avance 2
                .Ignore(dest => dest.HistorialesEstadoOrden);    // historial automatico: Avance 2


            TypeAdapterConfig<Proveedor, ProveedorDto>.NewConfig()
                .Map(dest => dest.IdProveedor, src => src.IdProveedor)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Contacto, src => src.Contacto)
                .Map(dest => dest.Telefono, src => src.Telefono)
                .Map(dest => dest.Correo, src => src.Correo)
                .Map(dest => dest.Direccion, src => src.Direccion)
                .Map(dest => dest.CondicionesGenerales, src => src.CondicionesGenerales);

            TypeAdapterConfig<Proveedor, ProveedorDetailDto>.NewConfig()
                .Map(dest => dest.Repuestos, src => src.RepuestoProveedores.OrderBy(rp => rp.Repuesto.Codigo));
            TypeAdapterConfig<RepuestoProveedor, RepuestoEnProveedorDto>.NewConfig()
                .Map(dest => dest.Codigo, src => src.Repuesto.Codigo)
                .Map(dest => dest.Nombre, src => src.Repuesto.Nombre);
            TypeAdapterConfig<RepuestoCreateDto, Repuesto>.NewConfig()
                .Ignore(dest => dest.IdRepuesto, dest => dest.RepuestoProveedores, dest => dest.DetallesRepuestoOrden, dest => dest.RepuestosPendientesOrden);
            TypeAdapterConfig<RepuestoUpdateDto, Repuesto>.NewConfig()
                .Ignore(dest => dest.IdRepuesto, dest => dest.RepuestoProveedores, dest => dest.DetallesRepuestoOrden, dest => dest.RepuestosPendientesOrden);
            TypeAdapterConfig<ProveedorCreateDto, Proveedor>.NewConfig()
                .Ignore(dest => dest.IdProveedor, dest => dest.RepuestoProveedores);
            TypeAdapterConfig<ProveedorUpdateDto, Proveedor>.NewConfig()
                .Ignore(dest => dest.IdProveedor, dest => dest.RepuestoProveedores);
            TypeAdapterConfig<RepuestoProveedorCreateDto, RepuestoProveedor>.NewConfig()
                .Map(dest => dest.Descripcion, src => src.Descripcion ?? "")
                .Ignore(dest => dest.IdRepuesto, dest => dest.Repuesto, dest => dest.Proveedor);

            // Repuesto -> RepuestoListDto (listas): escalares + campo calculado por el mapper.
            TypeAdapterConfig<Repuesto, RepuestoListDto>.NewConfig()
                .Map(dest => dest.CantidadFaltante, src => Math.Max(0m, src.StockMinimo - src.StockActual))
                .Ignore(dest => dest.CantidadProveedores) // Conteo agrupado en SQL.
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
                .Map(dest => dest.CantidadFaltante, src => Math.Max(0m, src.StockMinimo - src.StockActual))
                .Ignore(dest => dest.CantidadProveedores) // Conteo agrupado en SQL.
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

            
            
            // El conteo se obtiene agrupado en SQL, igual que en Activos y Categorías.
            TypeAdapterConfig<Tecnico, TecnicoListDto>.NewConfig()
                .Ignore(dest => dest.CantidadEspecialidades);

            // Tecnico -> TecnicoDetailDto (detalle): escalares + especialidades anidadas.
            // La tabla intermedia TecnicoEspecialidad no se expone: se conserva su Nivel y Fecha.
            TypeAdapterConfig<Tecnico, TecnicoDetailDto>.NewConfig()
                .Ignore(dest => dest.CantidadEspecialidades)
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
                        FechaObtencion = te.FechaObtencion,
                        AntiguedadAnios = AntiguedadAnios(te.FechaObtencion)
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
