using AutoCareIdentity.Data;
using AutoCareIdentity.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutoCareIdentity.Services
{
    public interface IAuthService
    {
        Task<(bool Exito, IEnumerable<string> Errores)> RegistrarClienteAsync(RegistroViewModel model);
        Task<(bool Exito, bool Bloqueado, string Mensaje)> LoginAsync(LoginViewModel model);
        Task LogoutAsync();
        Task<string?> GenerarTokenRecuperacionAsync(string email);
        Task<(bool Exito, IEnumerable<string> Errores)> RestablecerPasswordAsync(RestablecerPasswordViewModel model);
        Task<(bool Exito, IEnumerable<string> Errores)> CambiarPasswordAsync(string userId, CambiarPasswordViewModel model);
        Task<ApplicationUser?> ObtenerPerfilAsync(string userId);
        Task<List<UsuarioAdminViewModel>> ListarUsuariosAsync();
        Task<(bool Exito, string Mensaje)> CambiarRolAsync(string targetUserId, string nuevoRol);
        Task<(bool Exito, string Mensaje)> AlternarEstadoUsuarioAsync(string targetUserId);
    }

    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<(bool Exito, IEnumerable<string> Errores)> RegistrarClienteAsync(RegistroViewModel model)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email.Trim().ToLower(),
                Email = model.Email.Trim().ToLower(),
                NombreCompleto = model.NombreCompleto.Trim(),
                Activo = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return (false, result.Errors.Select(e => e.Description));

            // Todo registro público recibe exclusivamente rol Cliente
            await _userManager.AddToRoleAsync(user, "Cliente");
            return (true, Array.Empty<string>());
        }

        public async Task<(bool Exito, bool Bloqueado, string Mensaje)> LoginAsync(LoginViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email.Trim().ToLower());
            if (user == null || !user.Activo)
                return (false, false, "Credenciales inválidas o cuenta no disponible.");

            // lockoutOnFailure: true activa el bloqueo temporal por intentos fallidos
            var result = await _signInManager.PasswordSignInAsync(
                user, model.Password, isPersistent: model.Recordarme, lockoutOnFailure: true);

            if (result.Succeeded)
                return (true, false, "Bienvenido");

            if (result.IsLockedOut)
                return (false, true, "Cuenta bloqueada temporalmente por múltiples intentos fallidos. Intente en unos minutos.");

            return (false, false, "Credenciales inválidas o cuenta no disponible.");
        }

        public async Task LogoutAsync() => await _signInManager.SignOutAsync();

        public async Task<string?> GenerarTokenRecuperacionAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email.Trim().ToLower());
            if (user == null || !user.Activo) return null;
            return await _userManager.GeneratePasswordResetTokenAsync(user);
        }

        public async Task<(bool Exito, IEnumerable<string> Errores)> RestablecerPasswordAsync(RestablecerPasswordViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email.Trim().ToLower());
            if (user == null)
                return (false, new[] { "No se pudo restablecer la contraseña." });

            // Identity invalida automáticamente el token tras un uso exitoso
            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NuevaPassword);
            return result.Succeeded
                ? (true, Array.Empty<string>())
                : (false, result.Errors.Select(e => e.Description));
        }

        public async Task<(bool Exito, IEnumerable<string> Errores)> CambiarPasswordAsync(string userId, CambiarPasswordViewModel model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return (false, new[] { "Usuario no encontrado." });

            var result = await _userManager.ChangePasswordAsync(user, model.PasswordActual, model.NuevaPassword);
            return result.Succeeded
                ? (true, Array.Empty<string>())
                : (false, result.Errors.Select(e => e.Description));
        }

        public async Task<ApplicationUser?> ObtenerPerfilAsync(string userId) =>
            await _userManager.FindByIdAsync(userId);

        public async Task<List<UsuarioAdminViewModel>> ListarUsuariosAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var lista = new List<UsuarioAdminViewModel>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                lista.Add(new UsuarioAdminViewModel
                {
                    Id = u.Id,
                    NombreCompleto = u.NombreCompleto,
                    Email = u.Email!,
                    Rol = roles.FirstOrDefault() ?? "Cliente",
                    Activo = u.Activo
                });
            }
            return lista;
        }

        private async Task<bool> EsUltimoAdminActivoAsync(ApplicationUser user)
        {
            if (!await _userManager.IsInRoleAsync(user, "Administrador") || !user.Activo)
                return false;

            var admins = await _userManager.GetUsersInRoleAsync("Administrador");
            return admins.Count(a => a.Activo) <= 1;
        }

        public async Task<(bool Exito, string Mensaje)> CambiarRolAsync(string targetUserId, string nuevoRol)
        {
            if (nuevoRol != "Administrador" && nuevoRol != "Cliente")
                return (false, "Rol no válido.");

            var user = await _userManager.FindByIdAsync(targetUserId);
            if (user == null) return (false, "Usuario no encontrado.");

            if (nuevoRol == "Cliente" && await EsUltimoAdminActivoAsync(user))
                return (false, "Operación denegada: No se puede quitar privilegios al último Administrador activo.");

            var rolesActuales = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, rolesActuales);
            await _userManager.AddToRoleAsync(user, nuevoRol);

            // Actualiza el SecurityStamp para forzar revalidación de cookies si estaba conectado
            await _userManager.UpdateSecurityStampAsync(user);
            return (true, "Rol actualizado correctamente.");
        }

        public async Task<(bool Exito, string Mensaje)> AlternarEstadoUsuarioAsync(string targetUserId)
        {
            var user = await _userManager.FindByIdAsync(targetUserId);
            if (user == null) return (false, "Usuario no encontrado.");

            if (user.Activo && await EsUltimoAdminActivoAsync(user))
                return (false, "Operación denegada: No se puede deshabilitar al último Administrador activo.");

            user.Activo = !user.Activo;
            await _userManager.UpdateAsync(user);
            await _userManager.UpdateSecurityStampAsync(user);
            return (true, user.Activo ? "Cuenta habilitada." : "Cuenta deshabilitada.");
        }
    }
}