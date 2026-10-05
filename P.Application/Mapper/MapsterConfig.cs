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
        }
    }
}
