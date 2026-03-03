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
    public class VeterinarioService : IVeterinarioService
    {
        private readonly IGenericRepository<Veterinario> _veterep;
        public VeterinarioService(IGenericRepository<Veterinario> veterep)
        {
            _veterep = veterep;
        }
        public Task<IQueryable<Veterinario>> GetAll()
        {
            return _veterep.GetAll();
        }

        public Task<Veterinario> GetID(int id)
        {
            return _veterep.GetID(id);
        }
    }
}
