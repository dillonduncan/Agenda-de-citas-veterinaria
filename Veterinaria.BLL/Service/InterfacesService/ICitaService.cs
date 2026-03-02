using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.Models;

namespace Veterinaria.BLL.Service.InterfacesService
{
    public interface ICitaService
    {
        Task<bool> Insert(Cita model);
        Task<bool> Update(Cita model);
        Task<bool> Delete(string id);
        Task<Cita> GetID(string id);
        Task<IQueryable<Cita>> GetAll();
        Task<IQueryable<Cita>> GetCitaForIdMascota(string id_mascota);
        Task<IQueryable<Cita>> GetCitaForIdCliente(string id_cliente); 
        Task<IQueryable<Cita>> GetCitaForIdVeterinario(string id_veterinario);
        Task<IQueryable<Cita>> GetCitaForEspecialidad(string especialidad);
    }
}
