using LinkUpPro.Core.Application.ViewModels.Publicacion;

namespace LinkUpPro.Core.Application.ViewModels.Amigos
{
    public class PerfilAmigoViewModel
    {
        public required string Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public required string NombreUsuario { get; set; }
        public string? FotoPerfil { get; set; }
        public int AmigosEnComun { get; set; }
        public List<PublicacionViewModel> Publicaciones { get; set; } = [];
    }
}