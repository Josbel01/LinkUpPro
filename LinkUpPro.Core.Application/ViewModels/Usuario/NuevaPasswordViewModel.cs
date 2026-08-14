using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Core.Application.ViewModels.Usuario
{
    public class NuevaPasswordViewModel
    {
        [Required]
        public required string UsuarioId { get; set; }

        [Required]
        public required string Token { get; set; }

        [Required(ErrorMessage = "La nueva contraseña es requerida.")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public required string NuevoPassword { get; set; }

        [Required(ErrorMessage = "Debe confirmar la contraseña.")]
        [DataType(DataType.Password)]
        [Compare(nameof(NuevoPassword), ErrorMessage = "La contraseña y su confirmación no coinciden.")]
        public required string ConfirmarPassword { get; set; }
    }
}