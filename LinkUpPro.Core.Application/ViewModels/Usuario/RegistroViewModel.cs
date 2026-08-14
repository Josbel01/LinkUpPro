using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Core.Application.ViewModels.Usuario
{
    public class RegistroViewModel
    {
        [Required(ErrorMessage = "El nombre es requerido.")]
        [DataType(DataType.Text)]
        public required string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es requerido.")]
        [DataType(DataType.Text)]
        public required string Apellido { get; set; }

        [Required(ErrorMessage = "El teléfono es requerido.")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(809|829|849)-\d{3}-\d{4}$",
            ErrorMessage = "Debe ingresar un número telefónico válido de República Dominicana.")]
        public required string Telefono { get; set; }

        [Required(ErrorMessage = "El correo electrónico es requerido.")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo electrónico válido.")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es requerido.")]
        [DataType(DataType.Text)]
        public required string NombreUsuario { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida.")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public required string Password { get; set; }

        [Required(ErrorMessage = "Debe confirmar la contraseña.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "La contraseña y su confirmación no coinciden.")]
        public required string ConfirmarPassword { get; set; }

        [Required(ErrorMessage = "La foto de perfil es requerida.")]
        [DataType(DataType.Upload)]
        public IFormFile? FotoPerfilFile { get; set; }
    }
}