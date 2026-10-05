using System;
using System.Collections.Generic;
using System.Text;

namespace P.Domain.DTO
{
    public record class RolDto
    {
        public int IdRol { get; set; }
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; } = null!;

    }
}
