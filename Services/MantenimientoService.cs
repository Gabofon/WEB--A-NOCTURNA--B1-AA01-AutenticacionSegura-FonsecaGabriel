using AutoCareIdentity.Models;
using AutoCareIdentity.Repositories;

namespace AutoCareIdentity.Services
{
    public interface IMantenimientoService
    {
        List<Vehiculo> ObtenerCatalogoVehiculos();
        List<TipoMantenimiento> ObtenerCatalogoTipos();
        List<Mantenimiento> ListarMantenimientos();
        Mantenimiento? ObtenerMantenimiento(int id);
        (bool Exito, string Mensaje) RegistrarMantenimiento(Mantenimiento m);
        (bool Exito, string Mensaje) ActualizarMantenimiento(Mantenimiento m);
        (bool Exito, string Mensaje) EliminarMantenimiento(int id);
        (bool Exito, string Mensaje) CambiarEstado(int id, string nuevoEstado);
    }

    public class MantenimientoService : IMantenimientoService
    {
        private readonly IMantenimientoRepository _repo;
        private static readonly string[] EstadosPermitidos = { "Pendiente", "En Proceso", "Completado" };

        public MantenimientoService(IMantenimientoRepository repo) => _repo = repo;

        public List<Vehiculo> ObtenerCatalogoVehiculos() => _repo.ObtenerVehiculos();
        public List<TipoMantenimiento> ObtenerCatalogoTipos() => _repo.ObtenerTiposMantenimiento();
        public List<Mantenimiento> ListarMantenimientos() => _repo.ListarTodos();
        public Mantenimiento? ObtenerMantenimiento(int id) => _repo.ObtenerPorId(id);

        private (bool Valido, string Error) ValidarReglas(Mantenimiento m)
        {
            if (m.Kilometraje < 0)
                return (false, "El kilometraje no puede ser un valor negativo.");

            if (m.Fecha == default)
                return (false, "Debe ingresar una fecha válida.");

            if (!EstadosPermitidos.Contains(m.Estado))
                return (false, "El estado seleccionado no es válido.");

            if (!_repo.ExisteVehiculo(m.IdVehiculo))
                return (false, "El vehículo seleccionado no existe en la base de datos.");

            if (!_repo.ExisteTipoMantenimiento(m.IdTipoMantenimiento))
                return (false, "El tipo de mantenimiento seleccionado no existe en la base de datos.");

            return (true, string.Empty);
        }

        public (bool Exito, string Mensaje) RegistrarMantenimiento(Mantenimiento m)
        {
            var (valido, error) = ValidarReglas(m);
            if (!valido) return (false, error);

            _repo.Crear(m);
            return (true, "Mantenimiento registrado exitosamente en SQL Server.");
        }

        public (bool Exito, string Mensaje) ActualizarMantenimiento(Mantenimiento m)
        {
            if (_repo.ObtenerPorId(m.Id) == null)
                return (false, "El registro de mantenimiento no existe.");

            var (valido, error) = ValidarReglas(m);
            if (!valido) return (false, error);

            _repo.Actualizar(m);
            return (true, "Mantenimiento actualizado correctamente.");
        }

        public (bool Exito, string Mensaje) EliminarMantenimiento(int id)
        {
            if (_repo.ObtenerPorId(id) == null)
                return (false, "El mantenimiento que intenta eliminar no existe.");

            _repo.Eliminar(id);
            return (true, "Mantenimiento eliminado correctamente.");
        }

        public (bool Exito, string Mensaje) CambiarEstado(int id, string nuevoEstado)
        {
            if (!EstadosPermitidos.Contains(nuevoEstado))
                return (false, "Estado no válido.");

            if (_repo.ObtenerPorId(id) == null)
                return (false, "Mantenimiento no encontrado.");

            _repo.CambiarEstado(id, nuevoEstado);
            return (true, $"Estado actualizado a '{nuevoEstado}'.");
        }
    }
}