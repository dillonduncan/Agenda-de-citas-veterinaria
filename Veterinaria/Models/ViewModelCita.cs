using Microsoft.AspNetCore.Mvc.Rendering;
using Veterinaria.Models;

namespace Veterinaria.AppWeb.Models
{
    public class ViewModelCita
    {
        public Cita Cita { get; set; } = new Cita();

        // Listas para los Dropdowns
        public IEnumerable<SelectListItem>? Mascotas { get; set; }
        public IEnumerable<SelectListItem>? Veterinarios { get; set; }
        public IEnumerable<SelectListItem>? Servicios { get; set; }
        public IEnumerable<SelectListItem>? Estados { get; set; }
    }
}
