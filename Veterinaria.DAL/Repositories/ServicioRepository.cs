using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.DAL.DataContext;
using Veterinaria.Models;

namespace Veterinaria.DAL.Repositories
{
    public class ServicioRepository : IGenericRepository<Servicio>
    {
        private readonly CitasVeterinariaContext _context;
        public ServicioRepository(CitasVeterinariaContext context)
        {
            _context = context;
        }
        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IQueryable<Servicio>> GetAll()
        {
            try
            {
                IQueryable<Servicio> queryServicio = _context.Servicios;
                return queryServicio;
            }
            catch { return null; }
        }

        public async Task<Servicio> GetID(int id)
        {
            try
            {
                return await _context.Servicios.FindAsync(id);
            }
            catch { return null; }
        }

        public Task<bool> Insert(Servicio model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Update(Servicio model)
        {
            throw new NotImplementedException();
        }
    }
}
