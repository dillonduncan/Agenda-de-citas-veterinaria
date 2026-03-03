using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Veterinaria.AppWeb.Models;
using Veterinaria.BLL.Service.InterfacesService;
using Veterinaria.DAL.DataContext;

namespace Veterinaria.AppWeb.Controllers
{
    public class CitasController : Controller
    {
        private readonly ICitaService _citaService;
        private readonly IMascotaService _mascotaService; // Asumo que tienes estos servicios
        private readonly IVeterinarioService _vetService;
        private readonly IServiciosService _servService;
        private readonly IEstadoService _estadoService;

        public CitasController(ICitaService citaService, IMascotaService mascotaService,
                               IVeterinarioService vetService, IServiciosService servService,
                               IEstadoService estadoService)
        {
            _citaService = citaService;
            _mascotaService = mascotaService;
            _vetService = vetService;
            _servService = servService;
            _estadoService = estadoService;
        }

        // LISTADO
        public async Task<IActionResult> Index()
        {
            // Asegúrate de que el servicio incluya las navegaciones para ver nombres en la tabla
            var citas = await _citaService.GetAll();
            return View(citas);
        }

        // CREAR: GET /Citas/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new ViewModelCita
            {
                Mascotas = (await _mascotaService.GetAll()).Select(m => new SelectListItem { Value = m.IdMascota.ToString(), Text = m.NombreMascota }),
                Veterinarios = (await _vetService.GetAll()).Select(v => new SelectListItem { Value = v.IdVeterinario.ToString(), Text = v.NombreVeterinario }),
                Servicios = (await _servService.GetAll()).Select(s => new SelectListItem { Value = s.IdServicio.ToString(), Text = s.NombreServicio }),
                Estados = (await _estadoService.GetAll()).Select(e => new SelectListItem { Value = e.IdEstado.ToString(), Text = e.NombreEstado })
            };
            return View(viewModel);
        }

        // CREAR: POST /Citas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ViewModelCita model)
        {
            if (ModelState.IsValid)
            {
                await _citaService.Insert(model.Cita);
                return RedirectToAction(nameof(Index));
            }
            // Si falla, recargar las listas
            return View(model);
        }

        // GET: Citas/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var cita = await _citaService.GetID(id);
            if (cita == null) return NotFound();

            var viewModel = new ViewModelCita { Cita = cita };
            await CargarCatalogos(viewModel); // Método privado para no repetir código

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_EditPartial", viewModel);
            }

            return View(viewModel);
        }

        // POST: Citas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ViewModelCita model)
        {
            if (id != model.Cita.IdCita) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _citaService.Update(model.Cita);

                    // Si es AJAX y todo salió bien, podemos avisar al cliente que recargue
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = true, message = "Cita actualizada correctamente" });
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                }
            }

            // Si falló el ModelState o hubo excepción, recargar listas para el Modal/Vista
            await CargarCatalogos(model);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_EditPartial", model);
            }

            return View(model);
        }

        // MÉTODO PRIVADO PARA LLENAR LOS DROPDOWNS
        private async Task CargarCatalogos(ViewModelCita model)
        {
            model.Mascotas = (await _mascotaService.GetAll())
                .Select(m => new SelectListItem { Value = m.IdMascota.ToString(), Text = m.NombreMascota });

            model.Veterinarios = (await _vetService.GetAll())
                .Select(v => new SelectListItem { Value = v.IdVeterinario.ToString(), Text = v.NombreVeterinario });

            model.Servicios = (await _servService.GetAll())
                .Select(s => new SelectListItem { Value = s.IdServicio.ToString(), Text = s.NombreServicio });

            model.Estados = (await _estadoService.GetAll())
                .Select(e => new SelectListItem { Value = e.IdEstado.ToString(), Text = e.NombreEstado });
        }

        // POST: Citas/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var cita = await _citaService.GetID(id);
                if (cita == null)
                    return Json(new { success = false, message = "No encontrada" });

                await _citaService.Delete(id);

                return Json(new { success = true });
            }
            catch
            {
                return Json(new { success = false, message = "Error al eliminar" });
            }
        }
    }

}

