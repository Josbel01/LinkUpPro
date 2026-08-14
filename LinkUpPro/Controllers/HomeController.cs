using LinkUpPro.Core.Application.DTOs.Comentario;
using LinkUpPro.Core.Application.DTOs.Usuario;
using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Application.Services;
using LinkUpPro.Core.Application.ViewModels.Publicacion;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Helpers;
using LinkUpPro.Infrastructure.Identity.Entities;
using LinkUpPro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;



namespace LinkUpPro.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly IPublicacionService _publicacionService;
        private readonly IComentarioService _comentarioService;
        private readonly IReaccionService _reaccionService;
        private readonly IAccountService _accountService;
        private readonly INotificacionService _notificacionService;
        private readonly UserManager<AppUser> _userManager;
        private readonly IAmistadService _amistadService;


        // HomeController
        

        public HomeController(
            IPublicacionService publicacionService,
            IComentarioService comentarioService,
            IReaccionService reaccionService,
            IAccountService accountService,
            INotificacionService notificacionService,
            IAmistadService amistadService,
            UserManager<AppUser> userManager)
           
        {
            _publicacionService = publicacionService;
            _comentarioService = comentarioService;
            _reaccionService = reaccionService;
            _accountService = accountService;
            _notificacionService = notificacionService;
            _amistadService = amistadService;
            _userManager = userManager;
            SetServices(notificacionService, userManager);
        }


        public async Task<IActionResult> Index(FiltroPublicacionViewModel? filtro)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToRoute(new { controller = "Login", action = "Index" });

            filtro ??= new FiltroPublicacionViewModel();

            // Obtener publicaciones del usuario
            var publicaciones = await _publicacionService.GetByUsuarioIdAsync(user.Id);

            // Aplicar filtros
            if (!string.IsNullOrWhiteSpace(filtro.TextoBusqueda))
            {
                var texto = filtro.TextoBusqueda.Trim().ToLower();
                publicaciones = publicaciones
                    .Where(p => p.Contenido.ToLower().Contains(texto))
                    .ToList();
            }

            
            if (filtro.TipoContenidoFiltro.HasValue)
            {
                publicaciones = publicaciones
                    .Where(p => p.TipoContenido == filtro.TipoContenidoFiltro.Value)
                    .ToList();
            }

            if (filtro.FechaDesde.HasValue)
            {
                publicaciones = publicaciones
                    .Where(p => p.FechaCreacion.Date >= filtro.FechaDesde.Value.Date)
                    .ToList();
            }

            if (filtro.FechaHasta.HasValue)
            {
                publicaciones = publicaciones
                    .Where(p => p.FechaCreacion.Date <= filtro.FechaHasta.Value.Date)
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(filtro.EstadoEdicion))
            {
                if (filtro.EstadoEdicion == "editadas")
                    publicaciones = publicaciones.Where(p => p.FechaModificacion.HasValue).ToList();
                else if (filtro.EstadoEdicion == "no_editadas")
                    publicaciones = publicaciones.Where(p => !p.FechaModificacion.HasValue).ToList();
            }

            // Validar fechas
            if (filtro.FechaDesde.HasValue && filtro.FechaHasta.HasValue
                && filtro.FechaDesde.Value > filtro.FechaHasta.Value)
            {
                ModelState.AddModelError("fechas", "La fecha inicial no puede ser posterior a la fecha final.");
            }

            // Construir ViewModels
            var vms = new List<PublicacionViewModel>();
            foreach (var pub in publicaciones)
            {
                var vm = await BuildPublicacionViewModel(pub, user.Id, user.UserName ?? "", user.FotoPerfil);
                vms.Add(vm);
            }

            filtro.Publicaciones = vms;
            return View(filtro);
        }

        // ──────────────────────────────────────────
        // CREAR PUBLICACIÓN
        // ──────────────────────────────────────────
        public IActionResult Crear()
        {
            return View(new GuardarPublicacionViewModel
            {
                Contenido = "",
                TipoContenido = TipoContenido.Imagen,
                Privacidad = Privacidad.SoloAmigos,
                PermiteComentarios = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(GuardarPublicacionViewModel vm)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToRoute(new { controller = "Login", action = "Index" });

            // Validar multimedia
            if (vm.TipoContenido == TipoContenido.Imagen)
            {
                if (vm.ImagenFile == null)
                {
                    ModelState.AddModelError("ImagenFile", "Debe seleccionar una imagen para crear la publicación.");
                }
                else
                {
                    var ext = Path.GetExtension(vm.ImagenFile.FileName).ToLower();
                    if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(ext))
                        ModelState.AddModelError("ImagenFile", "El archivo seleccionado no tiene un formato de imagen válido.");
                    else if (vm.ImagenFile.Length > 5 * 1024 * 1024)
                        ModelState.AddModelError("ImagenFile", "La imagen seleccionada no puede superar los 5 MB.");
                }
            }
            else if (vm.TipoContenido == TipoContenido.VideoYoutube)
            {
                if (string.IsNullOrWhiteSpace(vm.EnlaceYouTube) || ExtractYouTubeId(vm.EnlaceYouTube) == null)
                    ModelState.AddModelError("EnlaceYouTube", "Debe ingresar un enlace válido de YouTube.");
            }

            if (!ModelState.IsValid) return View(vm);

            string? imagenPath = null;
            if (vm.TipoContenido == TipoContenido.Imagen && vm.ImagenFile != null)
            {
                imagenPath = await Helpers.FileManager.UploadAsync(vm.ImagenFile, user.Id, "Publicaciones");
            }

            await _publicacionService.GuardarAsync(new Core.Application.DTOs.Publicacion.GuardarPublicacionDto
            {
                Id = 0,
                UsuarioId = user.Id,
                Contenido = vm.Contenido.Trim(),
                TipoContenido = vm.TipoContenido,
                ImagenPath = imagenPath,
                EnlaceYouTube = vm.TipoContenido == TipoContenido.VideoYoutube ? vm.EnlaceYouTube : null,
                Privacidad = vm.Privacidad,
                PermiteComentarios = vm.PermiteComentarios
            });

            TempData["Exito"] = "La publicación fue creada correctamente.";
            return RedirectToRoute(new { controller = "Home", action = "Index" });
        }




        // ──────────────────────────────────────────
        // EDITAR PUBLICACIÓN
        // ──────────────────────────────────────────
        public async Task<IActionResult> Editar(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToRoute(new { controller = "Login", action = "Index" });

            var pub = await _publicacionService.GetByIdActivaAsync(id);
            if (pub == null || pub.UsuarioId != user.Id)
            {
                TempData["Error"] = "No posee permisos para editar esta publicación.";
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            return View(new GuardarPublicacionViewModel
            {
                Contenido = pub.Contenido,
                TipoContenido = pub.TipoContenido,
                ImagenPathActual = pub.ImagenPath,
                EnlaceYouTube = pub.EnlaceYouTube,
                Privacidad = pub.Privacidad,
                PermiteComentarios = pub.PermiteComentarios
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, GuardarPublicacionViewModel vm)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToRoute(new { controller = "Login", action = "Index" });

            var pub = await _publicacionService.GetByIdActivaAsync(id);
            if (pub == null || pub.UsuarioId != user.Id)
            {
                TempData["Error"] = "No posee permisos para editar esta publicación.";
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            // Validar multimedia
            if (vm.TipoContenido == TipoContenido.Imagen)
            {
                if (vm.ImagenFile == null && string.IsNullOrWhiteSpace(vm.ImagenPathActual))
                {
                    ModelState.AddModelError("ImagenFile", "Debe seleccionar una imagen.");
                }
                else if (vm.ImagenFile != null)
                {
                    var ext = Path.GetExtension(vm.ImagenFile.FileName).ToLower();
                    if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(ext))
                        ModelState.AddModelError("ImagenFile", "El archivo seleccionado no tiene un formato de imagen válido.");
                    else if (vm.ImagenFile.Length > 5 * 1024 * 1024)
                        ModelState.AddModelError("ImagenFile", "La imagen no puede superar los 5 MB.");
                }
            }
            else if (vm.TipoContenido == TipoContenido.VideoYoutube)
            {
                if (string.IsNullOrWhiteSpace(vm.EnlaceYouTube) || ExtractYouTubeId(vm.EnlaceYouTube) == null)
                    ModelState.AddModelError("EnlaceYouTube", "Debe ingresar un enlace válido de YouTube.");
            }

            if (!ModelState.IsValid) return View(vm);

            string? imagenPath = pub.ImagenPath;
            if (vm.TipoContenido == TipoContenido.Imagen && vm.ImagenFile != null)
            {
                imagenPath = await Helpers.FileManager.UploadAsync(vm.ImagenFile, user.Id, "Publicaciones", true, pub.ImagenPath);
            }
            else if (vm.TipoContenido == TipoContenido.VideoYoutube)
            {
                imagenPath = null;
            }

            await _publicacionService.ActualizarAsync(new Core.Application.DTOs.Publicacion.GuardarPublicacionDto
            {
                Id = id,
                UsuarioId = user.Id,
                Contenido = vm.Contenido.Trim(),
                TipoContenido = vm.TipoContenido,
                ImagenPath = imagenPath,
                EnlaceYouTube = vm.TipoContenido == TipoContenido.VideoYoutube ? vm.EnlaceYouTube : null,
                Privacidad = vm.Privacidad,
                PermiteComentarios = vm.PermiteComentarios
            });

            TempData["Exito"] = "La publicación fue actualizada correctamente.";
            return RedirectToRoute(new { controller = "Home", action = "Index" });
        }

        // ──────────────────────────────────────────
        // ELIMINAR PUBLICACIÓN
        // ──────────────────────────────────────────
        public async Task<IActionResult> Eliminar(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToRoute(new { controller = "Login", action = "Index" });

            var pub = await _publicacionService.GetByIdActivaAsync(id);
            if (pub == null || pub.UsuarioId != user.Id)
            {
                TempData["Error"] = "No posee permisos para eliminar esta publicación.";
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            return View(pub);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToRoute(new { controller = "Login", action = "Index" });

            var result = await _publicacionService.EliminarLogicoAsync(id, user.Id);
            if (!result)
            {
                TempData["Error"] = "No posee permisos para eliminar esta publicación.";
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            TempData["Exito"] = "La publicación fue eliminada correctamente.";
            return RedirectToRoute(new { controller = "Home", action = "Index" });
        }

        // ──────────────────────────────────────────
        // COMENTARIOS
        // ──────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Comentar(int publicacionId, string contenido, int? comentarioPadreId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToRoute(new { controller = "Login", action = "Index" });

            var pub = await _publicacionService.GetByIdActivaAsync(publicacionId);
            if (pub == null) return RedirectToRoute(new { controller = "Home", action = "Index" });

            // Validar acceso (propiedad o amistad)
            var amigosIds = await _amistadService.ObtenerAmigosIdsAsync(user.Id);
            var (tieneAcceso, _) = await _publicacionService.ValidarAccesoAsync(
                publicacionId, user.Id, amigosIds);

            if (!tieneAcceso)
                return RedirectToRoute(new { controller = "Home", action = "Index" });

            if (!string.IsNullOrWhiteSpace(contenido) && contenido.Trim().Length <= 500)
            {
                if (pub.PermiteComentarios)
                {
                    var comentario = await _comentarioService.GuardarAsync(new GuardarComentarioDto
                    {
                        Id = 0,
                        UsuarioId = user.Id,
                        PublicacionId = publicacionId,
                        ComentarioPadreId = comentarioPadreId,
                        Contenido = contenido.Trim()
                    });

                    if (comentario != null)
                    {
                        if (comentarioPadreId.HasValue)
                        {
                            var comentarioPadre = await _comentarioService.GetById(comentarioPadreId.Value);
                            if (comentarioPadre != null)
                            {
                                await _notificacionService.GenerarNotificacionRespuestaAsync(
                                    user.Id, comentario.Id, comentarioPadre.UsuarioId, publicacionId);
                            }
                        }
                        else
                        {
                            await _notificacionService.GenerarNotificacionComentarioAsync(
                                user.Id, publicacionId, pub.UsuarioId);
                        }
                    }
                }
            }

            return RedirectToRoute(new { controller = "Home", action = "Index" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarComentario(int comentarioId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToRoute(new { controller = "Login", action = "Index" });

            await _comentarioService.EliminarLogicoAsync(comentarioId, user.Id);
            return RedirectToRoute(new { controller = "Home", action = "Index" });
        }

        // ──────────────────────────────────────────
        // EDITAR COMENTARIO
        // ──────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarComentario(int comentarioId, string contenido)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            if (string.IsNullOrWhiteSpace(contenido) || contenido.Trim().Length > 500)
                return RedirectToRoute(new { controller = "Home", action = "Index" });

            var comentario = await _comentarioService.GetById(comentarioId);
            if (comentario == null || comentario.UsuarioId != user.Id)
            {
                TempData["Error"] = "No posee permisos para editar este contenido.";
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            await _comentarioService.ActualizarAsync(new GuardarComentarioDto
            {
                Id = comentarioId,
                UsuarioId = user.Id,
                PublicacionId = comentario.PublicacionId,
                ComentarioPadreId = comentario.ComentarioPadreId,
                Contenido = contenido.Trim()
            });

            return RedirectToRoute(new { controller = "Home", action = "Index" });
        }

        // ──────────────────────────────────────────
        // REACCIONES
        // ──────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reaccionar(int publicacionId, TipoReaccion tipo)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToRoute(new { controller = "Login", action = "Index" });

            var pub = await _publicacionService.GetByIdActivaAsync(publicacionId);
            if (pub == null) return RedirectToRoute(new { controller = "Home", action = "Index" });

            var amigosIds = await _amistadService.ObtenerAmigosIdsAsync(user.Id);
            var (tieneAcceso, _) = await _publicacionService.ValidarAccesoAsync(
                publicacionId, user.Id, amigosIds);

            if (!tieneAcceso)
                return RedirectToRoute(new { controller = "Home", action = "Index" });

            await _reaccionService.RegistrarOActualizarAsync(user.Id, publicacionId, tipo);
            await _notificacionService.GenerarNotificacionReaccionAsync(
                user.Id, publicacionId, pub.UsuarioId);

            return RedirectToRoute(new { controller = "Home", action = "Index" });
        }

        // ──────────────────────────────────────────
        // ERROR
        // ──────────────────────────────────────────
        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        // ──────────────────────────────────────────
        // HELPERS PRIVADOS
        // ──────────────────────────────────────────
        private async Task<PublicacionViewModel> BuildPublicacionViewModel(
            Core.Application.DTOs.Publicacion.PublicacionDto pub,
            string currentUserId,
            string currentUserName,
            string? currentUserFoto)
        {
            var comentariosDtos = await _comentarioService.GetByPublicacionIdAsync(pub.Id);
            var reaccionActual = await _reaccionService.GetByUsuarioYPublicacionAsync(currentUserId, pub.Id);
            var meGusta = await _reaccionService.ContarMeGustaAsync(pub.Id);
            var noMeGusta = await _reaccionService.ContarNoMeGustaAsync(pub.Id);

            // Obtener datos de autores de comentarios
            var autorIds = comentariosDtos.Select(c => c.UsuarioId).Distinct().ToList();
            var autores = await _accountService.ObtenerUsuariosPorIdsAsync(autorIds);
            var autoresDict = autores.ToDictionary(a => a.Id);

            // Construir árbol de comentarios
            var comentariosVM = BuildComentarioTree(comentariosDtos, autoresDict, null);

            return new PublicacionViewModel
            {
                Id = pub.Id,
                UsuarioId = pub.UsuarioId,
                Contenido = pub.Contenido,
                TipoContenido = pub.TipoContenido,
                ImagenPath = pub.ImagenPath,
                EnlaceYouTube = pub.EnlaceYouTube,
                // ← Esta línea es clave
                VideoId = pub.EnlaceYouTube != null ? ExtractYouTubeId(pub.EnlaceYouTube) : null,
                Privacidad = pub.Privacidad,
                PermiteComentarios = pub.PermiteComentarios,
                FechaCreacion = pub.FechaCreacion,
                FechaModificacion = pub.FechaModificacion,
                NombreUsuario = currentUserName,
                FotoPerfil = currentUserFoto,
                TotalMeGusta = meGusta,
                TotalNoMeGusta = noMeGusta,
                ReaccionActual = reaccionActual,
                Comentarios = comentariosVM
            };
        }

        private List<ComentarioViewModel> BuildComentarioTree(
            List<Core.Application.DTOs.Comentario.ComentarioDto> todos,
            Dictionary<string, UsuarioDto> autores,
            int? padreId)
        {
            return todos
                .Where(c => c.ComentarioPadreId == padreId)
                .Select(c =>
                {
                    autores.TryGetValue(c.UsuarioId, out var autor);
                    return new ComentarioViewModel
                    {
                        Id = c.Id,
                        UsuarioId = c.UsuarioId,
                        PublicacionId = c.PublicacionId,
                        ComentarioPadreId = c.ComentarioPadreId,
                        Contenido = c.Eliminado ? "Este comentario fue eliminado." : c.Contenido,
                        FechaCreacion = c.FechaCreacion,
                        FechaModificacion = c.FechaModificacion,
                        Eliminado = c.Eliminado,
                        NombreUsuario = autor?.NombreUsuario,
                        FotoPerfil = autor?.FotoPerfil,
                        Respuestas = BuildComentarioTree(todos, autores, c.Id)
                    };
                }).ToList();
        }

        private static string? ExtractYouTubeId(string url)
        {
            try
            {
                var uri = new Uri(url);
                if (uri.Host.Contains("youtu.be"))
                    return uri.AbsolutePath.TrimStart('/');

                var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
                return query["v"];
            }
            catch { return null; }
        }



        // ──────────────────────────────────────────
        // VER PUBLICACIÓN INDIVIDUAL (acceso directo por URL)
        // ──────────────────────────────────────────
        public async Task<IActionResult> Ver(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToRoute(new { controller = "Login", action = "Index" });

            var pub = await _publicacionService.GetByIdActivaAsync(id);
            if (pub == null)
            {
                TempData["Error"] = "Esta publicación ya no se encuentra disponible.";
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            var amigosIds = await _amistadService.ObtenerAmigosIdsAsync(user.Id);
            var (tieneAcceso, mensaje) = await _publicacionService.ValidarAccesoAsync(
                id, user.Id, amigosIds);

            if (!tieneAcceso)
            {
                TempData["Error"] = mensaje;
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            // Determinar a qué Home redirigir según el contexto
            if (pub.UsuarioId == user.Id)
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            else
                return RedirectToRoute(new { controller = "Amigos", action = "Index" });
        }


    }
}