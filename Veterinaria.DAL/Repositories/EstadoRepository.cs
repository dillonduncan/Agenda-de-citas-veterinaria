using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.DAL.DataContext;
using Veterinaria.Models;

namespace Veterinaria.DAL.Repositories
{
    public class EstadoRepository : IGenericRepository<Estado>
    {
        private readonly CitasVeterinariaContext _context;
        public EstadoRepository(CitasVeterinariaContext context)
        {
            _context = context;
        }
        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IQueryable<Estado>> GetAll()
        {
            try
            {
                IQueryable<Estado> queryEstado = _context.Estados;
                return queryEstado;
            }
            catch { return null; }
        }

        public async Task<Estado> GetID(int id)
        {
            try
            {
                return await _context.Estados.FindAsync(id);
            }
            catch { return null; }
        }

        public Task<bool> Insert(Estado model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Update(Estado model)
        {
            throw new NotImplementedException();
        }
    }
}
