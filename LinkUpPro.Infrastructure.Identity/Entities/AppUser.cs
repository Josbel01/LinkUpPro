using Microsoft.AspNetCore.Identity;

namespace LinkUpPro.Infrastructure.Identity.Entities
{
    public class AppUser : IdentityUser
    {
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public string? FotoPerfil { get; set; }
    }
}