using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;



namespace LinkUpPro.Core.Application.ViewModels.Perfil
{
    public class PerfilViewModel
    {
        // Solo lectura
        public string? NombreUsuario { get; set; }
        public string? Email { get; set; }
        public string? FotoPerfilActual { get; set; }

        // Editables
        [Required(ErrorMessage = "Debe ingresar su nombre.")]
        [DataType(DataType.Text)]
        public required string Nombre { get; set; }

        [Required(ErrorMessage = "Debe ingresar su apellido.")]
        [DataType(DataType.Text)]
        public required string Apellido { get; set; }

        [Required(ErrorMessage = "Debe ingresar un número telefónico válido de República Dominicana.")]
        [RegularExpression(@"^(809|829|849)-\d{3}-\d{4}$",
            ErrorMessage = "Debe ingresar un número telefónico válido de República Dominicana.")]
        public required string Telefono { get; set; }

        [DataType(DataType.Upload)]
        public IFormFile? NuevaFoto { get; set; }

        // Cambio de contraseña (opcional)
        [DataType(DataType.Password)]
        public string? PasswordActual { get; set; }

        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public string? NuevoPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare(nameof(NuevoPassword),
            ErrorMessage = "La nueva contraseña y su confirmación no coinciden.")]
        public string? ConfirmarPassword { get; set; }
    }
}