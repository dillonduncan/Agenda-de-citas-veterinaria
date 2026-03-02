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
    public class MascotaService : IMascotaService
    {
        private readonly IGenericRepository<Mascota> _mascotarep;
        public MascotaService(IGenericRepository<Mascota> mascotarep)
        {
            _mascotarep = mascotarep;
        }
        public Task<bool> Delete(string id)
        {
            return _mascotarep.Delete(id);
        }

        public Task<IQueryable<Mascota>> GetAll()
        {
            return _mascotarep.GetAll();
        }

        public async Task<IQueryable<Mascota>> GetAllForCliente(string idCliente)
        {
            try
            {
                IQueryable<Mascota> query_mascota = await _mascotarep.GetAll();
                IQueryable<Mascota> mascotas = query_mascota.Where(idm => idm.IdCliente.ToString() == idCliente);
                return mascotas;
            }
            catch { return null; }
        }

        public Task<Mascota> GetID(string id)
        {
            return _mascotarep.GetID(id);
        }

        public Task<bool> Insert(Mascota model)
        {
            return _mascotarep.Insert(model);
        }

        public Task<bool> Update(Mascota model)
        {
            return _mascotarep.Update(model);
        }
    }
}
