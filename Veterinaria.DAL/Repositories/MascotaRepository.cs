using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.DAL.DataContext;
using Veterinaria.Models;

namespace Veterinaria.DAL.Repositories
{
    public class MascotaRepository : IGenericRepository<Mascota>
    {
        private readonly CitasVeterinariaContext _context;
        public MascotaRepository(CitasVeterinariaContext context)
        {
            _context = context;
        }
        public async Task<bool> Delete(string id)
        {
            try
            {
                Mascota mascota = _context.Mascota.First(idm => idm.IdMascota.ToString() == id);
                _context.Remove(mascota);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<IQueryable<Mascota>> GetAll()
        {
            try
            {
                IQueryable<Mascota> queryMascota = _context.Mascota.Include(idm => idm.IdClienteNavigation);
                return queryMascota;
            }
            catch { return null; }
        }

        public async Task<Mascota> GetID(string id)
        {
            try
            {
                return await _context.Mascota.FindAsync(id);
            }
            catch { return null; }
        }

        public async Task<bool> Insert(Mascota model)
        {
            try
            {
                _context.Mascota.Add(model);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> Update(Mascota model)
        {
            try
            {
                _context.Mascota.Update(model);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }
    }
}
