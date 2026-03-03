using System.Diagnostics;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.AppWeb.Models;
using Veterinaria.BLL.Service.InterfacesService;
using Veterinaria.Models;

namespace Veterinaria.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMascotaService _masServ;

        public HomeController(IMascotaService masServ)
        {
            _masServ = masServ;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Index", "Citas");
        }
        [HttpGet]
        public async Task<IActionResult> ListaMascotas()
        {
            IQueryable<Mascota> queryMascota = await _masServ.GetAll();
            List<ViewModelMascota> listaMascotas = queryMascota
                                            .Select(m => new ViewModelMascota()
                                            {
                                                NombreCliente=m.IdClienteNavigation.NombreCleinte,
                                                NombreMascota=m.NombreMascota,
                                                EspecieMascota=m.EspecieMascota,
                                                RazaMascota=m.RazaMascota,
                                                FechaNacimientoMascota=m.FechaNacimientoMascota.Value.ToString("dd/MM/yyyy"),
                                                SexoMascota=m.SexoMascota
                                            }).ToList();
            return StatusCode(StatusCodes.Status200OK, listaMascotas);
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] ViewModelMascota model)
        {
            var fechaParseada = DateTime.ParseExact(model.FechaNacimientoMascota, "dd/MM/yyyy", CultureInfo.CreateSpecificCulture("es-CO"));
            Mascota newMascota = new Mascota()
            {
                IdCliente=1,
                NombreMascota=model.NombreMascota,
                EspecieMascota=model.EspecieMascota,
                RazaMascota=model.RazaMascota,
                FechaNacimientoMascota =DateOnly.FromDateTime(fechaParseada),
                SexoMascota= model.SexoMascota
            };
            bool respuesta = await _masServ.Insert(newMascota);

            return StatusCode(StatusCodes.Status200OK, new { valor = respuesta });
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ViewModelMascota model)
        {
            var fechaParseada = DateTime.ParseExact(model.FechaNacimientoMascota, "dd/MM/yyyy", CultureInfo.CreateSpecificCulture("es-CO"));
            Mascota newMascota = new Mascota()
            {
                IdCliente=1,
                NombreMascota=model.NombreMascota,
                EspecieMascota=model.EspecieMascota,
                RazaMascota=model.RazaMascota,
                FechaNacimientoMascota =DateOnly.FromDateTime(fechaParseada),
                SexoMascota= model.SexoMascota
            };
            bool respuesta = await _masServ.Update(newMascota);

            return StatusCode(StatusCodes.Status200OK, new { valor = respuesta });
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            
            bool respuesta = await _masServ.Delete(id);

            return StatusCode(StatusCodes.Status200OK, new { valor = respuesta });
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
