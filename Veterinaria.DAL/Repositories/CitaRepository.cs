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
    public class CitaRepository : IGenericRepository<Cita>
    {
        private readonly CitasVeterinariaContext _context;
        public CitaRepository(CitasVeterinariaContext context)
        {
            _context = context;
        }
        public async Task<bool> Delete(string id)
        {
            try
            {
                Cita cita_id = _context.Cita.First(cid => cid.IdCita.ToString() == id);
                _context.Remove(cita_id);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<IQueryable<Cita>> GetAll()
        {
            try
            {
                IQueryable<Cita> query_cita = _context.Cita.Include(idm => idm.IdMascotaNavigation).Include(idv => idv.IdVeterinarioNavigation).Include(ids => ids.IdServicioNavigation).Include(ide => ide.IdEstadoCitaNavigation);
                return query_cita;
            }
            catch { return null; }
        }

        public async Task<Cita> GetID(string id)
        {
            try
            {
                return await _context.Cita.FindAsync(id);
            }
            catch { return null; }
        }

        public async Task<bool> Insert(Cita model)
        {
            try
            {
                _context.Cita.Add(model);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> Update(Cita model)
        {
            try
            {
                _context.Cita.Update(model);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }
    }
}
