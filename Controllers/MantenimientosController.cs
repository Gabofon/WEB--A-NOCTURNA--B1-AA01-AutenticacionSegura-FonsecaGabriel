using AutoCareIdentity.Models;
using AutoCareIdentity.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AutoCareIdentity.Controllers
{
    public class MantenimientosController : Controller
    {
        private readonly IMantenimientoService _service;

        public MantenimientosController(IMantenimientoService service) => _service = service;

        private void CargarCombos(int? idVehiculoSeleccionado = null, int? idTipoSeleccionado = null)
        {
            var vehiculos = _service.ObtenerCatalogoVehiculos();
            var tipos = _service.ObtenerCatalogoTipos();

            ViewBag.Vehiculos = new SelectList(vehiculos, "Id", "DescripcionCombo", idVehiculoSeleccionado);
            ViewBag.TiposMantenimiento = new SelectList(tipos, "Id", "Nombre", idTipoSeleccionado);
        }

        // LISTADO PRINCIPAL
        [HttpGet]
        public IActionResult Index()
        {
            var lista = _service.ListarMantenimientos();
            return View(lista);
        }

        // CREAR (GET)
        [HttpGet]
        public IActionResult Crear()
        {
            CargarCombos();
            return View(new Mantenimiento());
        }

        // CREAR (POST)
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Crear(Mantenimiento model)
        {
            if (!ModelState.IsValid)
            {
                CargarCombos(model.IdVehiculo, model.IdTipoMantenimiento);
                return View(model);
            }

            var (exito, mensaje) = _service.RegistrarMantenimiento(model);
            if (!exito)
            {
                ModelState.AddModelError(string.Empty, mensaje);
                CargarCombos(model.IdVehiculo, model.IdTipoMantenimiento);
                return View(model);
            }

            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }

        // EDITAR (GET)
        [HttpGet]
        public IActionResult Editar(int id)
        {
            var mantenimiento = _service.ObtenerMantenimiento(id);
            if (mantenimiento == null)
            {
                TempData["Error"] = "No se encontró el mantenimiento solicitado.";
                return RedirectToAction(nameof(Index));
            }

            CargarCombos(mantenimiento.IdVehiculo, mantenimiento.IdTipoMantenimiento);
            return View(mantenimiento);
        }

        // EDITAR (POST)
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Editar(Mantenimiento model)
        {
            if (!ModelState.IsValid)
            {
                CargarCombos(model.IdVehiculo, model.IdTipoMantenimiento);
                return View(model);
            }

            var (exito, mensaje) = _service.ActualizarMantenimiento(model);
            if (!exito)
            {
                ModelState.AddModelError(string.Empty, mensaje);
                CargarCombos(model.IdVehiculo, model.IdTipoMantenimiento);
                return View(model);
            }

            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }

        // CAMBIAR ESTADO RÁPIDO DESDE EL LISTADO
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, string nuevoEstado)
        {
            var (exito, mensaje) = _service.CambiarEstado(id, nuevoEstado);
            TempData[exito ? "Mensaje" : "Error"] = mensaje;
            return RedirectToAction(nameof(Index));
        }

        // ELIMINAR
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            var (exito, mensaje) = _service.EliminarMantenimiento(id);
            TempData[exito ? "Mensaje" : "Error"] = mensaje;
            return RedirectToAction(nameof(Index));
        }
    }
}