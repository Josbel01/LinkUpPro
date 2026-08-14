using LinkUpPro.Core.Domain.Common.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Core.Application.ViewModels.Publicacion
{
    public class GuardarPublicacionViewModel
    {
        [Required(ErrorMessage = "Debe ingresar el contenido de la publicación.")]
        [MaxLength(1000, ErrorMessage = "El contenido no puede superar los 1,000 caracteres.")]
        public required string Contenido { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el tipo de contenido.")]
        public TipoContenido TipoContenido { get; set; }

        public IFormFile? ImagenFile { get; set; }
        public string? ImagenPathActual { get; set; }

        public string? EnlaceYouTube { get; set; }

        [Required(ErrorMessage = "Debe seleccionar la privacidad.")]
        public Privacidad Privacidad { get; set; } = Privacidad.SoloAmigos;

        public bool PermiteComentarios { get; set; } = true;
    }
}