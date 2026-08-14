namespace LinkUpPro.Core.Application.DTOs.Usuario
{
    public class GuardarUsuarioDto
    {
        public required string Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public required string NombreUsuario { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public string? Telefono { get; set; }
        public string? FotoPerfil { get; set; }
    }
}