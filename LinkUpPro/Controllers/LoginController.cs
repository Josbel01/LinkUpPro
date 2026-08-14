using LinkUpPro.Core.Application.DTOs.Usuario;
using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Application.ViewModels.Usuario;
using LinkUpPro.Helpers;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Controllers
{
    public class LoginController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly UserManager<AppUser> _userManager;



        public LoginController(
            IAccountService accountService,
            UserManager<AppUser> userManager)
            
        {
            _accountService = accountService;
            _userManager = userManager;
            
        }

       

        // ──────────────────────────────────────────
        // LOGIN
        // ──────────────────────────────────────────
        [AllowAnonymous]
        public async Task<IActionResult> Index(bool inactividad = false)
        {
            var userSession = await _userManager.GetUserAsync(User);
            if (userSession != null)
                return RedirectToRoute(new { controller = "Home", action = "Index" });

            if (inactividad)
                TempData["MensajeInactividad"] =
                    "Su sesión finalizó por inactividad. " +
                    "Inicie sesión nuevamente para continuar.";

            return View(new LoginViewModel { NombreUsuario = "", Password = "" });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel vm)
        {
            var userSession = await _userManager.GetUserAsync(User);
            if (userSession != null)
                return RedirectToRoute(new { controller = "Home", action = "Index" });

            if (!ModelState.IsValid)
            {
                vm.Password = "";
                return View(vm);
            }

            var response = await _accountService.AutenticarAsync(new LoginDto
            {
                NombreUsuario = vm.NombreUsuario,
                Password = vm.Password
            }, vm.MantenerSesion);

            if (response.HasError)
            {
                foreach (var error in response.Errors)
                    ModelState.AddModelError("loginValidation", error);
                vm.Password = "";
                return View(vm);
            }

            HttpContext.Session.SetString("MantenerSesion",
                vm.MantenerSesion ? "true" : "false");
            HttpContext.Session.SetString("UltimaActividad",
                DateTime.UtcNow.ToString("O"));

            return RedirectToRoute(new { controller = "Home", action = "Index" });
        }


        // ──────────────────────────────────────────
        // LOGOUT
        // ──────────────────────────────────────────

        public async Task<IActionResult> CerrarSesion()
        {
            await _accountService.CerrarSesionAsync();
            return RedirectToRoute(new { controller = "Login", action = "Index" });
        }

        // ──────────────────────────────────────────
        // REGISTRO
        // ──────────────────────────────────────────

        [AllowAnonymous]
        public IActionResult Registro()
        {
            return View(new RegistroViewModel
            {
                Nombre = "",
                Apellido = "",
                Telefono = "",
                Email = "",
                NombreUsuario = "",
                Password = "",
                ConfirmarPassword = ""
            });
        }



        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            // Validar foto de perfil
            if (vm.FotoPerfilFile == null)
            {
                ModelState.AddModelError("FotoPerfilFile", "La foto de perfil es requerida.");
                return View(vm);
            }

            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(vm.FotoPerfilFile.FileName).ToLower();
            if (!extensionesPermitidas.Contains(extension))
            {
                ModelState.AddModelError("FotoPerfilFile", "El archivo seleccionado no tiene un formato de imagen válido.");
                return View(vm);
            }

            if (vm.FotoPerfilFile.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("FotoPerfilFile", "La imagen seleccionada no puede superar los 5 MB.");
                return View(vm);
            }

            string origin = $"{Request.Scheme}://{Request.Host}";

            var dto = new GuardarUsuarioDto
            {
                Id = "",
                Nombre = vm.Nombre.Trim(),
                Apellido = vm.Apellido.Trim(),
                Telefono = vm.Telefono.Trim(),
                Email = vm.Email.Trim(),
                NombreUsuario = vm.NombreUsuario.Trim(),
                Password = vm.Password,
                FotoPerfil = null
            };

            var response = await _accountService.RegistrarUsuarioAsync(dto, origin);

            if (response.HasError)
            {
                foreach (var error in response.Errors)
                {
                    ModelState.AddModelError("registroValidation", error);
                }
                return View(vm);
            }


            // Guardar foto de perfil
            if (!string.IsNullOrWhiteSpace(response.Id))
            {
                try
                {
                    string? fotoPath = await Helpers.FileManager.UploadAsync(
    vm.FotoPerfilFile, response.Id, "Usuarios");

                    if (!string.IsNullOrWhiteSpace(fotoPath))
                    {
                        dto.Id = response.Id;
                        dto.FotoPerfil = fotoPath;
                        await _accountService.ActualizarPerfilAsync(dto);
                    }
                }
                catch (Exception ex)
                {
                    // Si falla la foto, el usuario ya fue creado — continuar sin foto
                    _ = ex;
                }
            }

            TempData["Mensaje"] = "Su cuenta fue creada correctamente. Hemos enviado un enlace de activación a su correo electrónico.";
            return RedirectToRoute(new { controller = "Login", action = "Confirmacion" });
        }

        // ──────────────────────────────────────────
        // CONFIRMAR CUENTA (activación por token)
        // ──────────────────────────────────────────

        [AllowAnonymous]
        public async Task<IActionResult> ConfirmarCuenta(string userId, string token)
        {
            string mensaje = await _accountService.ConfirmarCuentaAsync(userId, token);
            return View("ConfirmarCuenta", mensaje);
        }

        // ──────────────────────────────────────────
        // REENVIAR ACTIVACIÓN
        // ──────────────────────────────────────────

        [AllowAnonymous]
        public IActionResult ReenviarActivacion()
        {
            return View(new ReenviarActivacionViewModel { NombreUsuario = "" });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReenviarActivacion(ReenviarActivacionViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            string origin = $"{Request.Scheme}://{Request.Host}";

            await _accountService.ReenviarActivacionAsync(new ReenviarActivacionDto
            {
                NombreUsuario = vm.NombreUsuario.Trim(),
                Origin = origin
            });

            TempData["Mensaje"] = "Si la cuenta existe y todavía no ha sido activada, recibirá un nuevo enlace de activación.";
            return RedirectToRoute(new { controller = "Login", action = "Confirmacion" });
        }

        // ──────────────────────────────────────────
        // SOLICITAR RESET DE CONTRASEÑA
        // ──────────────────────────────────────────

        [AllowAnonymous]
        public IActionResult SolicitarReset()
        {
            return View(new SolicitarResetViewModel { NombreUsuario = "" });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SolicitarReset(SolicitarResetViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            string origin = $"{Request.Scheme}://{Request.Host}";

            await _accountService.SolicitarRestablecimientoAsync(new SolicitarResetDto
            {
                NombreUsuario = vm.NombreUsuario.Trim(),
                Origin = origin
            });

            TempData["Mensaje"] = "Si el nombre de usuario corresponde a una cuenta registrada, recibirá un enlace para restablecer su contraseña.";
            return RedirectToRoute(new { controller = "Login", action = "Confirmacion" });
        }

        // ──────────────────────────────────────────
        // NUEVA CONTRASEÑA (desde el enlace del correo)
        // ──────────────────────────────────────────

        [AllowAnonymous]
        public IActionResult NuevaPassword(string userId, string token)
        {
            return View(new NuevaPasswordViewModel
            {
                UsuarioId = userId,
                Token = token,
                NuevoPassword = "",
                ConfirmarPassword = ""
            });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NuevaPassword(NuevaPasswordViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var response = await _accountService.RestablecerPasswordAsync(new ResetPasswordDto
            {
                UsuarioId = vm.UsuarioId,
                Token = vm.Token,
                NuevoPassword = vm.NuevoPassword
            });

            if (response.HasError)
            {
                foreach (var error in response.Errors)
                {
                    ModelState.AddModelError("resetValidation", error);
                }
                return View(vm);
            }

            TempData["Mensaje"] = "Su contraseña fue restablecida correctamente. Ya puede iniciar sesión.";
            return RedirectToRoute(new { controller = "Login", action = "Confirmacion" });
        }

        // ──────────────────────────────────────────
        // PANTALLA GENÉRICA DE CONFIRMACIÓN
        // ──────────────────────────────────────────

        [AllowAnonymous]
        public IActionResult Confirmacion()
        {
            return View();
        }

        // ──────────────────────────────────────────
        // ACCESO DENEGADO
        // ──────────────────────────────────────────

        [AllowAnonymous]
        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }
}