using LinkUpPro.Core.Application.DTOs.Comentario;
using LinkUpPro.Core.Application.DTOs.Usuario;
using LinkUpPro.Core.Application.Interfaces.Services;
using LinkUpPro.Core.Application.ViewModels.Amigos;
using LinkUpPro.Core.Application.ViewModels.Publicacion;
using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Controllers
{
    [Authorize]
    public class AmigosController : BaseController
    {
        private readonly IAmistadService _amistadService;
        private readonly IPublicacionService _publicacionService;
        private readonly IComentarioService _comentarioService;
        private readonly IReaccionService _reaccionService;
        private readonly IAccountService _accountService;
        private readonly INotificacionService _notificacionService;
        private readonly UserManager<AppUser> _userManager;

        public AmigosController(
            IAmistadService amistadService,
            IPublicacionService publicacionService,
            IComentarioService comentarioService,
            IReaccionService reaccionService,
            IAccountService accountService,
            INotificacionService notificacionService,
            UserManager<AppUser> userManager)
        {
            _amistadService = amistadService;
            _publicacionService = publicacionService;
            _comentarioService = comentarioService;
            _reaccionService = reaccionService;
            _accountService = accountService;
            _notificacionService = notificacionService;
            _userManager = userManager;
            SetServices(notificacionService, userManager, null);
        }

        public async Task<IActionResult> Index(AmigosIndexViewModel? filtro)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            filtro ??= new AmigosIndexViewModel();

            // Obtener IDs de amigos activos
            var amigosIds = await _amistadService.ObtenerAmigosIdsAsync(user.Id);

            // Obtener datos de amigos activos
            var amigosData = await _accountService.ObtenerUsuariosPorIdsAsync(amigosIds);
            var amigosActivos = amigosData.Where(a => a.Activo).ToList();
            var amigosActivosIds = amigosActivos.Select(a => a.Id).ToList();

            // Resumen
            filtro.TotalAmigos = amigosActivos.Count;

            // Feed de publicaciones de amigos
            var todasPublicaciones = await _publicacionService
                .GetPublicacionesActivasDeAmigosAsync(user.Id, amigosActivosIds);

            filtro.PublicacionesDisponibles = todasPublicaciones.Count;

            // Aplicar filtros al feed
            var pubsFiltradas = todasPublicaciones.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(filtro.TextoBusqueda))
                pubsFiltradas = pubsFiltradas.Where(p =>
                    p.Contenido.ToLower().Contains(filtro.TextoBusqueda.Trim().ToLower()));

            if (!string.IsNullOrWhiteSpace(filtro.AmigoFiltroId))
                pubsFiltradas = pubsFiltradas.Where(p => p.UsuarioId == filtro.AmigoFiltroId);

            if (filtro.TipoContenidoFiltro.HasValue)
                pubsFiltradas = pubsFiltradas.Where(p =>
                    (int)p.TipoContenido == filtro.TipoContenidoFiltro.Value);

            if (filtro.FechaDesde.HasValue)
                pubsFiltradas = pubsFiltradas.Where(p =>
                    p.FechaCreacion.Date >= filtro.FechaDesde.Value.Date);

            if (filtro.FechaHasta.HasValue)
                pubsFiltradas = pubsFiltradas.Where(p =>
                    p.FechaCreacion.Date <= filtro.FechaHasta.Value.Date);

            if (!string.IsNullOrWhiteSpace(filtro.EstadoEdicion))
            {
                if (filtro.EstadoEdicion == "editadas")
                    pubsFiltradas = pubsFiltradas.Where(p => p.FechaModificacion.HasValue);
                else if (filtro.EstadoEdicion == "no_editadas")
                    pubsFiltradas = pubsFiltradas.Where(p => !p.FechaModificacion.HasValue);
            }

            if (filtro.FechaDesde.HasValue && filtro.FechaHasta.HasValue
                && filtro.FechaDesde > filtro.FechaHasta)
            {
                ModelState.AddModelError("fechas",
                    "La fecha inicial no puede ser posterior a la fecha final.");
            }

            // Construir ViewModels del feed
            var autoresIds = pubsFiltradas.Select(p => p.UsuarioId).Distinct().ToList();
            var autoresData = await _accountService.ObtenerUsuariosPorIdsAsync(autoresIds);
            var autoresDict = autoresData.ToDictionary(a => a.Id);

            var pubsVMs = new List<PublicacionViewModel>();
            foreach (var pub in pubsFiltradas)
            {
                autoresDict.TryGetValue(pub.UsuarioId, out var autor);
                var vm = await BuildPublicacionViewModel(pub, user.Id, autor);
                pubsVMs.Add(vm);
            }
            filtro.PublicacionesAmigos = pubsVMs;

            // Listado de amigos con búsqueda
            var amistades = await _amistadService.ObtenerAmigosIdsAsync(user.Id);
            var amigosList = new List<AmigoItemViewModel>();

            foreach (var amigoId in amistades)
            {
                var amigoData = amigosData.FirstOrDefault(a => a.Id == amigoId);
                if (amigoData == null || !amigoData.Activo) continue;

                if (!string.IsNullOrWhiteSpace(filtro.BusquedaAmigo))
                {
                    var busq = filtro.BusquedaAmigo.Trim().ToLower();
                    if (!amigoData.Nombre.ToLower().Contains(busq) &&
                        !amigoData.Apellido.ToLower().Contains(busq) &&
                        !amigoData.NombreUsuario.ToLower().Contains(busq))
                        continue;
                }

                var amistadDto = await _amistadService.ObtenerAmistadAsync(user.Id, amigoId);
                int enComun = await _amistadService.ContarAmigosEnComunAsync(user.Id, amigoId);

                amigosList.Add(new AmigoItemViewModel
                {
                    Id = amigoData.Id,
                    Nombre = amigoData.Nombre,
                    Apellido = amigoData.Apellido,
                    NombreUsuario = amigoData.NombreUsuario,
                    FotoPerfil = amigoData.FotoPerfil,
                    AmigosEnComun = enComun,
                    AmistadId = amistadDto?.Id ?? 0
                });
            }

            filtro.Amigos = amigosList.OrderBy(a => a.Nombre).ThenBy(a => a.Apellido).ToList();
            filtro.AmigosParaFiltro = amigosActivos;

            return View(filtro);
        }

        // ──────────────────────────────────────────
        // PERFIL DE AMIGO
        // ──────────────────────────────────────────
        public async Task<IActionResult> Perfil(string id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            // Validar amistad activa
            bool sonAmigos = await _amistadService.SonAmigosAsync(user.Id, id);
            if (!sonAmigos)
            {
                TempData["Error"] = "No posee permisos para visualizar el perfil de este usuario.";
                return RedirectToRoute(new { controller = "Amigos", action = "Index" });
            }

            var amigoData = await _accountService.ObtenerPorIdAsync(id);
            if (amigoData == null || !amigoData.Activo)
            {
                TempData["Error"] = "No posee permisos para visualizar el perfil de este usuario.";
                return RedirectToRoute(new { controller = "Amigos", action = "Index" });
            }

            // Publicaciones del amigo visibles
            var publicaciones = await _publicacionService
                .GetPublicacionesActivasDeAmigosAsync(user.Id, new List<string> { id });

            var pubsVMs = new List<PublicacionViewModel>();
            foreach (var pub in publicaciones)
            {
                var vm = await BuildPublicacionViewModel(pub, user.Id, amigoData);
                pubsVMs.Add(vm);
            }

            int enComun = await _amistadService.ContarAmigosEnComunAsync(user.Id, id);

            var vm2 = new PerfilAmigoViewModel
            {
                Id = amigoData.Id,
                Nombre = amigoData.Nombre,
                Apellido = amigoData.Apellido,
                NombreUsuario = amigoData.NombreUsuario,
                FotoPerfil = amigoData.FotoPerfil,
                AmigosEnComun = enComun,
                Publicaciones = pubsVMs
            };

            return View(vm2);
        }

        // ──────────────────────────────────────────
        // ELIMINAR AMIGO
        // ──────────────────────────────────────────
        public async Task<IActionResult> EliminarAmigo(int amistadId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var amistad = await _amistadService.ObtenerAmistadAsync(user.Id, "");

            // Obtener la amistad por ID
            ViewBag.AmistadId = amistadId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarAmigoConfirmado(int amistadId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var result = await _amistadService.EliminarAmistadAsync(amistadId, user.Id);
            if (!result)
            {
                TempData["Error"] = "La amistad seleccionada ya no se encuentra disponible.";
            }
            else
            {
                TempData["Exito"] = "La amistad fue eliminada correctamente.";
            }

            return RedirectToRoute(new { controller = "Amigos", action = "Index" });
        }

        // ──────────────────────────────────────────
        // INTERACCIONES EN PUBLICACIONES DE AMIGOS
        // ──────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Comentar(
     int publicacionId, string contenido, int? comentarioPadreId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var pub = await _publicacionService.GetByIdActivaAsync(publicacionId);
            if (pub == null)
                return RedirectToRoute(new { controller = "Amigos", action = "Index" });

            var amigosIds = await _amistadService.ObtenerAmigosIdsAsync(user.Id);
            var (tieneAcceso, _) = await _publicacionService.ValidarAccesoAsync(
                publicacionId, user.Id, amigosIds);

            if (!tieneAcceso)
                return RedirectToRoute(new { controller = "Amigos", action = "Index" });

            if (!string.IsNullOrWhiteSpace(contenido) &&
                contenido.Trim().Length <= 500 && pub.PermiteComentarios)
            {
                var comentario = await _comentarioService.GuardarAsync(
                    new Core.Application.DTOs.Comentario.GuardarComentarioDto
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
                        var padre = await _comentarioService.GetById(comentarioPadreId.Value);
                        if (padre != null)
                            await _notificacionService.GenerarNotificacionRespuestaAsync(
                                user.Id, comentario.Id, padre.UsuarioId, publicacionId);
                    }
                    else
                    {
                        await _notificacionService.GenerarNotificacionComentarioAsync(
                            user.Id, publicacionId, pub.UsuarioId);
                    }
                }
            }

            return RedirectToRoute(new { controller = "Amigos", action = "Index" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reaccionar(int publicacionId, TipoReaccion tipo)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToRoute(new { controller = "Login", action = "Index" });

            var pub = await _publicacionService.GetByIdActivaAsync(publicacionId);
            if (pub == null) return RedirectToRoute(new { controller = "Amigos", action = "Index" });

            var amigosIds = await _amistadService.ObtenerAmigosIdsAsync(user.Id);
            var (tieneAcceso, _) = await _publicacionService.ValidarAccesoAsync(
                publicacionId, user.Id, amigosIds);

            if (!tieneAcceso) return RedirectToRoute(new { controller = "Amigos", action = "Index" });

            await _reaccionService.RegistrarOActualizarAsync(user.Id, publicacionId, tipo);
            await _notificacionService.GenerarNotificacionReaccionAsync(
                user.Id, publicacionId, pub.UsuarioId);

            return RedirectToRoute(new { controller = "Amigos", action = "Index" });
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
                return RedirectToRoute(new { controller = "Amigos", action = "Index" });

            var comentario = await _comentarioService.GetById(comentarioId);
            if (comentario == null || comentario.UsuarioId != user.Id)
            {
                TempData["Error"] = "No posee permisos para editar este contenido.";
                return RedirectToRoute(new { controller = "Amigos", action = "Index" });
            }

            await _comentarioService.ActualizarAsync(new GuardarComentarioDto
            {
                Id = comentarioId,
                UsuarioId = user.Id,
                PublicacionId = comentario.PublicacionId,
                ComentarioPadreId = comentario.ComentarioPadreId,
                Contenido = contenido.Trim()
            });

            return RedirectToRoute(new { controller = "Amigos", action = "Index" });
        }

        // ──────────────────────────────────────────
        // HELPER PRIVADO
        // ──────────────────────────────────────────
        private async Task<PublicacionViewModel> BuildPublicacionViewModel(
            Core.Application.DTOs.Publicacion.PublicacionDto pub,
            string currentUserId,
            UsuarioDto? autor)
        {
            var comentariosDtos = await _comentarioService.GetByPublicacionIdAsync(pub.Id);
            var reaccionActual = await _reaccionService
                .GetByUsuarioYPublicacionAsync(currentUserId, pub.Id);
            var meGusta = await _reaccionService.ContarMeGustaAsync(pub.Id);
            var noMeGusta = await _reaccionService.ContarNoMeGustaAsync(pub.Id);

            var autorIds = comentariosDtos.Select(c => c.UsuarioId).Distinct().ToList();
            var autoresComentarios = await _accountService.ObtenerUsuariosPorIdsAsync(autorIds);
            var autoresDict = autoresComentarios.ToDictionary(a => a.Id);

            var comentariosVM = BuildComentarioTree(comentariosDtos, autoresDict, null);

            return new PublicacionViewModel
            {
                Id = pub.Id,
                UsuarioId = pub.UsuarioId,
                Contenido = pub.Contenido,
                TipoContenido = pub.TipoContenido,
                ImagenPath = pub.ImagenPath,
                EnlaceYouTube = pub.EnlaceYouTube,
                VideoId = pub.EnlaceYouTube != null ? ExtractYouTubeId(pub.EnlaceYouTube) : null,
                Privacidad = pub.Privacidad,
                PermiteComentarios = pub.PermiteComentarios,
                FechaCreacion = pub.FechaCreacion,
                FechaModificacion = pub.FechaModificacion,
                NombreUsuario = autor?.NombreUsuario,
                NombreCompleto = autor != null ? $"{autor.Nombre} {autor.Apellido}" : null,
                FotoPerfil = autor?.FotoPerfil,
                TotalMeGusta = meGusta,
                TotalNoMeGusta = noMeGusta,
                ReaccionActual = reaccionActual,
                Comentarios = comentariosVM
            };
        }

        private List<ComentarioViewModel> BuildComentarioTree(
            List<Core.Application.DTOs.Comentario.ComentarioDto> todos,
            Dictionary<string, Core.Application.DTOs.Usuario.UsuarioDto> autores,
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
    }
}