using System.ComponentModel.DataAnnotations;

namespace AutoCareIdentity.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un vehículo.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un vehículo válido.")]
        public int IdVehiculo { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de mantenimiento.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un tipo de mantenimiento válido.")]
        public int IdTipoMantenimiento { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La hora es obligatoria.")]
        [DataType(DataType.Time)]
        public TimeSpan Hora { get; set; } = new TimeSpan(9, 0, 0);

        [Required(ErrorMessage = "El kilometraje es obligatorio.")]
        [Range(0, 2000000, ErrorMessage = "El kilometraje no puede ser negativo.")]
        public int Kilometraje { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un estado.")]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(300, ErrorMessage = "Máximo 300 caracteres.")]
        public string? Observaciones { get; set; }

        // Propiedades de lectura (JOIN para mostrar nombres/placas en el listado)
        public string PlacaVehiculo { get; set; } = string.Empty;
        public string VehiculoDetalle { get; set; } = string.Empty;
        public string NombreTipoMantenimiento { get; set; } = string.Empty;
    }
}