using AutoCareIdentity.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoCareIdentity.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly IAuthService _authService;

        public AdminController(IAuthService authService) => _authService = authService;

        [HttpGet]
        public async Task<IActionResult> Usuarios()
        {
            var usuarios = await _authService.ListarUsuariosAsync();
            return View(usuarios);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarRol(string userId, string nuevoRol)
        {
            var (exito, mensaje) = await _authService.CambiarRolAsync(userId, nuevoRol);
            TempData[exito ? "Mensaje" : "Error"] = mensaje;
            return RedirectToAction("Usuarios");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AlternarEstado(string userId)
        {
            var (exito, mensaje) = await _authService.AlternarEstadoUsuarioAsync(userId);
            TempData[exito ? "Mensaje" : "Error"] = mensaje;
            return RedirectToAction("Usuarios");
        }
    }
}

