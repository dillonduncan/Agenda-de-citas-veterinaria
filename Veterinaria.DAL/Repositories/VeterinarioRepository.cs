using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.DAL.DataContext;
using Veterinaria.Models;

namespace Veterinaria.DAL.Repositories
{
    public class VeterinarioRepository : IGenericRepository<Veterinario>
    {
        private readonly CitasVeterinariaContext _context;
        public VeterinarioRepository(CitasVeterinariaContext context)
        {
            _context = context;
        }
        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IQueryable<Veterinario>> GetAll()
        {
            try
            {
                IQueryable<Veterinario> queryVeterinario = _context.Veterinarios;
                return queryVeterinario;
            }
            catch { return null; }
        }

        public async Task<Veterinario> GetID(int id)
        {
            try
            {
                return await _context.Veterinarios.FindAsync(id);
            }
            catch { return null; }
        }

        public Task<bool> Insert(Veterinario model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Update(Veterinario model)
        {
            throw new NotImplementedException();
        }
    }
}
