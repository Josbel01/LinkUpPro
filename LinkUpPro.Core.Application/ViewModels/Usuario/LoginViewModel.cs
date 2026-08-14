using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Core.Application.ViewModels.Usuario
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El nombre de usuario es requerido.")]
        [DataType(DataType.Text)]
        public required string NombreUsuario { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida.")]
        [DataType(DataType.Password)]
        public required string Password { get; set; }

        public bool MantenerSesion { get; set; }
    }
}