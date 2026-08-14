using LinkUpPro.Core.Application.DTOs.Email;
using LinkUpPro.Core.Application.DTOs.Usuario;
using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace LinkUpPro.Infrastructure.Identity.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailService _emailService;

        public AccountService(UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        public async Task<LoginResponseDto> AutenticarAsync(LoginDto dto, bool mantenerSesion)
        {
            LoginResponseDto response = new()
            {
                Id = "",
                NombreUsuario = "",
                Nombre = "",
                Apellido = "",
                FotoPerfil = null,
                HasError = false,
                Errors = []
            };

            var user = await _userManager.FindByNameAsync(dto.NombreUsuario);

            if (user == null)
            {
                response.HasError = true;
                response.Errors.Add("El nombre de usuario o la contraseña son incorrectos.");
                return response;
            }

            if (!user.EmailConfirmed)
            {
                response.HasError = true;
                response.Errors.Add("Su cuenta se encuentra inactiva. Debe activarla mediante el enlace enviado a su correo electrónico.");
                return response;
            }

            // Verificar si está bloqueado
            if (await _userManager.IsLockedOutAsync(user))
            {
                response.HasError = true;
                response.Errors.Add("La cuenta se encuentra bloqueada temporalmente debido a varios intentos fallidos. Inténtelo nuevamente en 15 minutos o restablezca su contraseña.");
                return response;
            }

            // Verificar contraseña
            var passwordCorrecto = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!passwordCorrecto)
            {
                // Registrar intento fallido
                await _userManager.AccessFailedAsync(user);

                if (await _userManager.IsLockedOutAsync(user))
                {
                    response.HasError = true;
                    response.Errors.Add("La cuenta se encuentra bloqueada temporalmente debido a varios intentos fallidos. Inténtelo nuevamente en 15 minutos o restablezca su contraseña.");
                }
                else
                {
                    response.HasError = true;
                    response.Errors.Add("El nombre de usuario o la contraseña son incorrectos.");
                }
                return response;
            }

            // Resetear intentos fallidos al lograr autenticación exitosa
            await _userManager.ResetAccessFailedCountAsync(user);

            // Sign in con isPersistent controlado
            await _signInManager.SignInAsync(user, isPersistent: mantenerSesion);

            response.Id = user.Id;
            response.NombreUsuario = user.UserName ?? "";
            response.Nombre = user.Nombre;
            response.Apellido = user.Apellido;
            response.FotoPerfil = user.FotoPerfil;

            return response;
        }

        public async Task CerrarSesionAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<RegistroResponseDto> RegistrarUsuarioAsync(GuardarUsuarioDto dto, string origin)
        {
            RegistroResponseDto response = new()
            {
                Id = "",
                NombreUsuario = "",
                HasError = false,
                Errors = []
            };

            var userMismoNombre = await _userManager.FindByNameAsync(dto.NombreUsuario);
            if (userMismoNombre != null)
            {
                response.HasError = true;
                response.Errors.Add("Este nombre de usuario ya se encuentra registrado.");
                return response;
            }

            var userMismoEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (userMismoEmail != null)
            {
                response.HasError = true;
                response.Errors.Add("Este correo electrónico ya se encuentra registrado.");
                return response;
            }

            AppUser user = new()
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Email = dto.Email,
                UserName = dto.NombreUsuario,
                PhoneNumber = dto.Telefono,
                FotoPerfil = dto.FotoPerfil,
                EmailConfirmed = false
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (result.Succeeded)
            {
                string verificationUri = await GetVerificationEmailUri(user, origin);

                // Email en background — no bloquea ni mata el proceso si falla
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendAsync(new EmailRequestDto()
                        {
                            To = dto.Email,
                            Subject = "Activación de cuenta — LinkUp Pro",
                            HtmlBody = $@"
                            <h2>¡Bienvenido a LinkUp Pro!</h2>
                            <p>Para activar tu cuenta, haz clic en el siguiente enlace:</p>
                            <a href='{verificationUri}'>Activar cuenta</a>
                            <p>Este enlace es válido por 24 horas y solo puede usarse una vez.</p>"
                        });
                    }
                    catch { }
                });

                response.Id = user.Id;
                response.NombreUsuario = user.UserName ?? "";
                return response;
            }
            else
            {
                response.HasError = true;
                response.Errors.AddRange(result.Errors.Select(e => e.Description).ToList());
                return response;
            }
        }

        public async Task<UsuarioResponseDto> ActualizarPerfilAsync(GuardarUsuarioDto dto)
        {
            UsuarioResponseDto response = new() { HasError = false, Errors = [] };

            var user = await _userManager.FindByIdAsync(dto.Id);
            if (user == null)
            {
                response.HasError = true;
                response.Errors.Add("No se encontró el usuario.");
                return response;
            }

            user.Nombre = dto.Nombre;
            user.Apellido = dto.Apellido;
            user.PhoneNumber = dto.Telefono;

            if (!string.IsNullOrWhiteSpace(dto.FotoPerfil))
            {
                user.FotoPerfil = dto.FotoPerfil;
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                response.HasError = true;
                response.Errors.AddRange(result.Errors.Select(e => e.Description).ToList());
            }

            return response;
        }

        public async Task<UsuarioResponseDto> CambiarPasswordAsync(CambiarPasswordDto dto)
        {
            UsuarioResponseDto response = new() { HasError = false, Errors = [] };

            var user = await _userManager.FindByIdAsync(dto.UsuarioId);
            if (user == null)
            {
                response.HasError = true;
                response.Errors.Add("No se encontró el usuario.");
                return response;
            }

            var passwordValido = await _userManager.CheckPasswordAsync(user, dto.PasswordActual);
            if (!passwordValido)
            {
                response.HasError = true;
                response.Errors.Add("La contraseña actual es incorrecta.");
                return response;
            }

            if (dto.PasswordActual == dto.NuevoPassword)
            {
                response.HasError = true;
                response.Errors.Add("La nueva contraseña debe ser diferente de la contraseña actual.");
                return response;
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, dto.NuevoPassword);
            if (!result.Succeeded)
            {
                response.HasError = true;
                response.Errors.AddRange(result.Errors.Select(e => e.Description).ToList());
                return response;
            }

            await _userManager.UpdateSecurityStampAsync(user);

            return response;
        }

        public async Task<UsuarioResponseDto> SolicitarRestablecimientoAsync(SolicitarResetDto dto)
        {
            UsuarioResponseDto response = new() { HasError = false, Errors = [] };

            var user = await _userManager.FindByNameAsync(dto.NombreUsuario);
            if (user != null)
            {
                string resetUri = await GetResetPasswordUri(user, dto.Origin);
                string emailTo = user.Email ?? "";

                // Email en background — no bloquea ni mata el proceso si falla
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendAsync(new EmailRequestDto()
                        {
                            To = emailTo,
                            Subject = "Restablecer contraseña — LinkUp Pro",
                            HtmlBody = $@"
                                <h2>Restablecer contraseña</h2>
                                <p>Haz clic en el siguiente enlace para restablecer tu contraseña:</p>
                                <a href='{resetUri}'>Restablecer contraseña</a>
                                <p>Este enlace es válido por 1 hora y solo puede usarse una vez.</p>
                                <p>Si no solicitaste esto, ignora este mensaje.</p>"
                        });
                    }
                    catch { }
                });
            }

            return response;
        }

        public async Task<UsuarioResponseDto> RestablecerPasswordAsync(ResetPasswordDto dto)
        {
            UsuarioResponseDto response = new() { HasError = false, Errors = [] };

            var user = await _userManager.FindByIdAsync(dto.UsuarioId);
            if (user == null)
            {
                response.HasError = true;
                response.Errors.Add("El enlace para restablecer la contraseña no es válido o ya fue utilizado.");
                return response;
            }

            var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(dto.Token));
            var result = await _userManager.ResetPasswordAsync(user, token, dto.NuevoPassword);
            if (!result.Succeeded)
            {
                response.HasError = true;
                response.Errors.Add("El enlace para restablecer la contraseña no es válido o ya fue utilizado.");
                return response;
            }

            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);
            await _userManager.UpdateSecurityStampAsync(user);

            return response;
        }

        public async Task<string> ConfirmarCuentaAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return "El enlace de activación no es válido o ya fue utilizado.";
            }

            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (result.Succeeded)
            {
                return "Su cuenta fue activada correctamente. Ya puede iniciar sesión.";
            }
            else
            {
                return "El enlace de activación no es válido o ya fue utilizado.";
            }
        }

        public async Task<UsuarioResponseDto> ReenviarActivacionAsync(ReenviarActivacionDto dto)
        {
            UsuarioResponseDto response = new() { HasError = false, Errors = [] };

            var user = await _userManager.FindByNameAsync(dto.NombreUsuario);

            if (user != null && !user.EmailConfirmed)
            {
                // Verificar cooldown de 5 minutos usando SecurityStamp como timestamp
                // Usamos un claim personalizado guardado en el usuario
                var lastSent = await _userManager.GetAuthenticationTokenAsync(
                    user, "LinkUpPro", "LastActivationEmail");

                if (!string.IsNullOrEmpty(lastSent))
                {
                    if (DateTime.TryParse(lastSent, out var ultima))
                    {
                        if ((DateTime.UtcNow - ultima).TotalMinutes < 5)
                        {
                            // Silencioso — no revela que existe el cooldown
                            return response;
                        }
                    }
                }

                // Guardar timestamp del envío
                await _userManager.SetAuthenticationTokenAsync(
                    user, "LinkUpPro", "LastActivationEmail",
                    DateTime.UtcNow.ToString("O"));

                string verificationUri = await GetVerificationEmailUri(user, dto.Origin);
                string emailTo = user.Email ?? "";

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendAsync(new EmailRequestDto()
                        {
                            To = emailTo,
                            Subject = "Reenvío de activación — LinkUp Pro",
                            HtmlBody = $@"
                        <h2>Activar cuenta LinkUp Pro</h2>
                        <p>Haz clic en el siguiente enlace para activar tu cuenta:</p>
                        <a href='{verificationUri}'>Activar cuenta</a>
                        <p>Este enlace es válido por 24 horas y solo puede usarse una vez.</p>"
                        });
                    }
                    catch { }
                });
            }

            return response;
        }
        public async Task<UsuarioDto?> ObtenerPorIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return null;
            return MapToDto(user);
        }

        public async Task<UsuarioDto?> ObtenerPorNombreUsuarioAsync(string nombreUsuario)
        {
            var user = await _userManager.FindByNameAsync(nombreUsuario);
            if (user == null) return null;
            return MapToDto(user);
        }

        public async Task<List<UsuarioDto>> ObtenerTodosActivosAsync()
        {
            var users = await _userManager.Users
                .Where(u => u.EmailConfirmed)
                .ToListAsync();

            return users.Select(MapToDto).ToList();
        }

        public async Task<List<UsuarioDto>> ObtenerUsuariosPorIdsAsync(List<string> ids)
        {
            var users = await _userManager.Users
                .Where(u => ids.Contains(u.Id))
                .ToListAsync();

            return users.Select(MapToDto).ToList();
        }

        #region Private methods

        private UsuarioDto MapToDto(AppUser user)
        {
            return new UsuarioDto
            {
                Id = user.Id,
                Nombre = user.Nombre,
                Apellido = user.Apellido,
                NombreUsuario = user.UserName ?? "",
                Email = user.Email ?? "",
                Telefono = user.PhoneNumber,
                FotoPerfil = user.FotoPerfil,
                Activo = user.EmailConfirmed
            };
        }

        private async Task<string> GetVerificationEmailUri(AppUser user, string origin)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var route = "Login/ConfirmarCuenta";
            var completeUrl = new Uri(string.Concat(origin, "/", route));
            var verificationUri = QueryHelpers.AddQueryString(completeUrl.ToString(), "userId", user.Id);
            verificationUri = QueryHelpers.AddQueryString(verificationUri, "token", token);
            return verificationUri;
        }

        private async Task<string> GetResetPasswordUri(AppUser user, string origin)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var route = "Login/NuevaPassword";
            var completeUrl = new Uri(string.Concat(origin, "/", route));
            var resetUri = QueryHelpers.AddQueryString(completeUrl.ToString(), "userId", user.Id);
            resetUri = QueryHelpers.AddQueryString(resetUri, "token", token);
            return resetUri;
        }

        #endregion
    }
}