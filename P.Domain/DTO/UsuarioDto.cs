namespace P.Domain.DTO
{
    public record class UsuarioDto
    {
        public int IdUsuario { get; set; }
        public int IdRol { get; set; }
        public string NombreCompleto { get; set; } = null!;
        public string Login { get; set; } = null!;
        public string RolNombre { get; set; } = null!;
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
