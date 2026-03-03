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
    public class EstadoService : IEstadoService
    {
        private readonly IGenericRepository<Estado> _estrep;
        public EstadoService(IGenericRepository<Estado> estrep)
        {
            _estrep = estrep;
        }
        public Task<IQueryable<Estado>> GetAll()
        {
            return _estrep.GetAll();
        }

        public Task<Estado> GetID(int id)
        {
            return _estrep.GetID(id);
        }
    }
}
