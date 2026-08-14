using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Core.Application.ViewModels.Usuario
{
    public class ReenviarActivacionViewModel
    {
        [Required(ErrorMessage = "El nombre de usuario es requerido.")]
        [DataType(DataType.Text)]
        public required string NombreUsuario { get; set; }
    }
}