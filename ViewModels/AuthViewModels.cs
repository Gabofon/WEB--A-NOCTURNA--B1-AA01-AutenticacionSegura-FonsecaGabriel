using System.ComponentModel.DataAnnotations;

namespace AutoCareIdentity.ViewModels
{
    public class RegistroViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio"), EmailAddress(ErrorMessage = "Correo inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria"), DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Mínimo 8 caracteres")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme su contraseña"), DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool Recordarme { get; set; }
    }

    public class RecuperarPasswordViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class RestablecerPasswordViewModel
    {
        [Required] public string Token { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), MinLength(8)]
        public string NuevaPassword { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare("NuevaPassword", ErrorMessage = "No coinciden")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }

    public class CambiarPasswordViewModel
    {
        [Required, DataType(DataType.Password)]
        public string PasswordActual { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), MinLength(8)]
        public string NuevaPassword { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare("NuevaPassword", ErrorMessage = "No coinciden")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }

    public class UsuarioAdminViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}