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
    public class ServiciosService : IServiciosService
    {
        private readonly IGenericRepository<Servicio> _servrep;
        public ServiciosService(IGenericRepository<Servicio> servrep)
        {
            _servrep = servrep;
        }
        public Task<IQueryable<Servicio>> GetAll()
        {
            return _servrep.GetAll();
        }

        public async Task<Servicio> GetID(int id)
        {
            return await _servrep.GetID(id);
        }
    }
}
