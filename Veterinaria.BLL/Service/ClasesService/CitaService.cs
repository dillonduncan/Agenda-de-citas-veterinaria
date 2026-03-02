using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.BLL.Service.InterfacesService;
using Veterinaria.DAL.Repositories;
using Veterinaria.Models;

namespace Veterinaria.BLL.Service.ClasesService
{
    public class CitaService : ICitaService
    {
        private readonly IGenericRepository<Cita> _citarep;
        public CitaService(IGenericRepository<Cita> citarep)
        {
            _citarep = citarep;
        }
        public Task<bool> Delete(string id)
        {
            return _citarep.Delete(id.ToString());
        }


        public Task<IQueryable<Cita>> GetAll()
        {
            return _citarep.GetAll();
        }

        public async Task<IQueryable<Cita>> GetCitaForEspecialidad(string especialidad)
        {
            try
            {
                IQueryable<Cita> query_cita = await _citarep.GetAll();
                IQueryable<Cita> cita = query_cita.Where(c => c.IdVeterinarioNavigation.EspecialidadVeterinario.ToLower() == especialidad.ToLower());
                return cita;
            }
            catch { return null; }
        }

        public async Task<IQueryable<Cita>> GetCitaForIdCliente(string id_cliente)
        {
            try
            {
                IQueryable<Cita> query_cita = await _citarep.GetAll();
                IQueryable<Cita> cita = query_cita.Where(c => c.IdMascotaNavigation.IdCliente.ToString() == id_cliente);
                return cita;
            }
            catch { return null; }
        }

        public async Task<IQueryable<Cita>> GetCitaForIdMascota(string id_mascota)
        {
            try
            {
                IQueryable<Cita> query_cita = await _citarep.GetAll();
                IQueryable<Cita> cita = query_cita.Where(c => c.IdMascota.ToString() == id_mascota);
                return cita;
            }
            catch { return null; }
        }

        public async Task<IQueryable<Cita>> GetCitaForIdVeterinario(string id_veterinario)
        {
            try
            {
                IQueryable<Cita> query_cita = await _citarep.GetAll();
                IQueryable<Cita> cita = query_cita.Where(c => c.IdVeterinario.ToString() == id_veterinario);
                return cita;
            }
            catch { return null; }
        }

        public async Task<Cita> GetID(string id)
        {
            return await _citarep.GetID(id);
        }

        public async Task<bool> Insert(Cita model)
        {
            return await _citarep.Insert(model);
        }

        public async Task<bool> Update(Cita model)
        {
            return await _citarep.Update(model);
        }
    }
}
