using AutoCareIdentity.Services;
using AutoCareIdentity.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AutoCareIdentity.Controllers
{
    public class CuentaController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IEmailService _emailService;

        public CuentaController(IAuthService authService, IEmailService emailService)
        {
            _authService = authService;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Registro() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (exito, errores) = await _authService.RegistrarClienteAsync(model);
            if (!exito)
            {
                foreach (var err in errores) ModelState.AddModelError(string.Empty, err);
                return View(model);
            }

            TempData["Mensaje"] = "Cuenta creada exitosamente. Ya puede iniciar sesión.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (exito, _, mensaje) = await _authService.LoginAsync(model);
            if (!exito)
            {
                ModelState.AddModelError(string.Empty, mensaje);
                return View(model);
            }

            return RedirectToAction("Perfil");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult OlvidePassword() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> OlvidePassword(RecuperarPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var token = await _authService.GenerarTokenRecuperacionAsync(model.Email);
            if (token != null)
            {
                var enlace = Url.Action("RestablecerPassword", "Cuenta",
                    new { token, email = model.Email }, Request.Scheme);

                string html = $@"
                    <h2>AutoCare Pro - Recuperación de Cuenta</h2>
                    <p>Haga clic en el siguiente enlace para restablecer su contraseña (válido por 15 minutos):</p>
                    <p><a href='{enlace}'>Restablecer mi contraseña</a></p>";

                await _emailService.EnviarCorreoAsync(model.Email, "Recuperación de contraseña - AutoCare Pro", html);
            }

            // Mensaje genérico por seguridad para no revelar si el correo existe
            TempData["Mensaje"] = "Si el correo está registrado, recibirá un enlace de recuperación en su bandeja de entrada.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult RestablecerPassword(string token, string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
                return RedirectToAction("Login");

            return View(new RestablecerPasswordViewModel { Token = token, Email = email });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RestablecerPassword(RestablecerPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (exito, errores) = await _authService.RestablecerPasswordAsync(model);
            if (!exito)
            {
                foreach (var err in errores) ModelState.AddModelError(string.Empty, err);
                return View(model);
            }

            TempData["Mensaje"] = "Contraseña actualizada correctamente. Inicie sesión con su nueva clave.";
            return RedirectToAction("Login");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Perfil()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var user = await _authService.ObtenerPerfilAsync(userId);
            ViewBag.Usuario = user;
            return View(new CambiarPasswordViewModel());
        }

        [Authorize]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarPassword(CambiarPasswordViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            ViewBag.Usuario = await _authService.ObtenerPerfilAsync(userId);

            if (!ModelState.IsValid) return View("Perfil", model);

            var (exito, errores) = await _authService.CambiarPasswordAsync(userId, model);
            if (!exito)
            {
                foreach (var err in errores) ModelState.AddModelError(string.Empty, err);
                return View("Perfil", model);
            }

            TempData["Mensaje"] = "Contraseña modificada exitosamente.";
            return RedirectToAction("Perfil");
        }

        [HttpGet]
        public IActionResult AccesoDenegado() => View();
    }
}