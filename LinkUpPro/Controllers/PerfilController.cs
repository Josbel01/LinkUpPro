using Azure;
using LinkUpPro.Core.Application.DTOs.Usuario;
using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Application.ViewModels.Perfil;
using LinkUpPro.Helpers;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Controllers
{
    [Authorize]
    public class PerfilController : BaseController
    {
        private readonly IAccountService _accountService;
        private readonly INotificacionService _notificacionService;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
       

        public PerfilController(
         IAccountService accountService,
         INotificacionService notificacionService,
         UserManager<AppUser> userManager,
         SignInManager<AppUser> signInManager)
         
        {
            _accountService = accountService;
            _notificacionService = notificacionService;
            _userManager = userManager;
            _signInManager = signInManager;
            SetServices(notificacionService, userManager);
        }

        // ──────────────────────────────────────────
        // INDEX — Ver y editar perfil
        // ──────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var vm = new PerfilViewModel
            {
                Nombre = user.Nombre,
                Apellido = user.Apellido,
                Telefono = user.PhoneNumber ?? "",
                NombreUsuario = user.UserName,
                Email = user.Email,
                FotoPerfilActual = user.FotoPerfil
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(PerfilViewModel vm)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            vm.NombreUsuario = user.UserName;
            vm.Email = user.Email;
            vm.FotoPerfilActual = user.FotoPerfil;

            // Validar foto
            if (vm.NuevaFoto != null)
            {
                var ext = Path.GetExtension(vm.NuevaFoto.FileName).ToLower();
                if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(ext))
                    ModelState.AddModelError("NuevaFoto",
                        "El archivo seleccionado no tiene un formato de imagen válido.");
                else if (vm.NuevaFoto.Length > 5 * 1024 * 1024)
                    ModelState.AddModelError("NuevaFoto",
                        "La imagen seleccionada no puede superar los 5 MB.");
            }

            // Validar cambio de contraseña
            bool cambiarPassword = !string.IsNullOrWhiteSpace(vm.PasswordActual)
                || !string.IsNullOrWhiteSpace(vm.NuevoPassword)
                || !string.IsNullOrWhiteSpace(vm.ConfirmarPassword);

            if (cambiarPassword)
            {
                if (string.IsNullOrWhiteSpace(vm.PasswordActual)
                    || string.IsNullOrWhiteSpace(vm.NuevoPassword)
                    || string.IsNullOrWhiteSpace(vm.ConfirmarPassword))
                {
                    ModelState.AddModelError("PasswordActual",
                        "Para cambiar su contraseña debe completar todos los campos.");
                }
                else if (vm.NuevoPassword != vm.ConfirmarPassword)
                {
                    ModelState.AddModelError("ConfirmarPassword",
                        "La nueva contraseña y su confirmación no coinciden.");
                }
                else if (vm.NuevoPassword == vm.PasswordActual)
                {
                    ModelState.AddModelError("NuevoPassword",
                        "La nueva contraseña debe ser diferente de la contraseña actual.");
                }
                else
                {
                    bool passwordValido = await _userManager.CheckPasswordAsync(
                        user, vm.PasswordActual);
                    if (!passwordValido)
                        ModelState.AddModelError("PasswordActual",
                            "La contraseña actual es incorrecta.");
                }
            }

            if (!ModelState.IsValid) return View(vm);

            // Subir foto si se seleccionó una nueva
            string? nuevaFotoPath = user.FotoPerfil;
            if (vm.NuevaFoto != null)
            {
                try
                {
                    string? fotoGuardada = await Helpers.FileManager.UploadAsync(
                    vm.NuevaFoto, user.Id, "Usuarios", true, user.FotoPerfil);

                    if (!string.IsNullOrWhiteSpace(fotoGuardada))
                        nuevaFotoPath = fotoGuardada;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("",
                        "Error al subir foto: " + ex.Message);
                    return View(vm);
                }
            }

            // Actualizar perfil
            var updateResult = await _accountService.ActualizarPerfilAsync(
                new Core.Application.DTOs.Usuario.GuardarUsuarioDto
                {
                    Id = user.Id,
                    Nombre = vm.Nombre.Trim(),
                    Apellido = vm.Apellido.Trim(),
                    NombreUsuario = user.UserName ?? "",
                    Email = user.Email ?? "",
                    Password = "",
                    Telefono = vm.Telefono.Trim(),
                    FotoPerfil = nuevaFotoPath
                });

            if (updateResult.HasError)
            {
                foreach (var e in updateResult.Errors)
                    ModelState.AddModelError("", e);
                return View(vm);
            }

            // Cambiar contraseña si se solicitó
            if (cambiarPassword && !string.IsNullOrWhiteSpace(vm.NuevoPassword))
            {
                var pwResult = await _accountService.CambiarPasswordAsync(
                    new Core.Application.DTOs.Usuario.CambiarPasswordDto
                    {
                        UsuarioId = user.Id,
                        PasswordActual = vm.PasswordActual!,
                        NuevoPassword = vm.NuevoPassword
                    });

                if (pwResult.HasError)
                {
                    foreach (var e in pwResult.Errors)
                        ModelState.AddModelError("", e);
                    return View(vm);
                }

                await _signInManager.SignOutAsync();
                TempData["Mensaje"] =
                    "Su perfil y contraseña fueron actualizados. " +
                    "Inicie sesión nuevamente.";
                return RedirectToRoute(new { controller = "Login", action = "Confirmacion" });
            }

            TempData["Exito"] = "Su perfil fue actualizado correctamente.";
            return RedirectToRoute(new { controller = "Perfil", action = "Index" });
        }

    }


}

    