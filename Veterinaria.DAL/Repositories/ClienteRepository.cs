using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.DAL.DataContext;
using Veterinaria.Models;

namespace Veterinaria.DAL.Repositories
{
    public class ClienteRepository : IGenericRepository<Cliente>
    {
        private readonly CitasVeterinariaContext _context;
        public ClienteRepository(CitasVeterinariaContext context)
        {
            _context = context;
        }
        public async Task<bool> Delete(string id)
        {
            try
            {
                Cliente cliente = _context.Clientes.First(idc => idc.IdCliente.ToString() == id);
                _context.Remove(cliente);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<IQueryable<Cliente>> GetAll()
        {
            try
            {
                IQueryable<Cliente> query_cliente = _context.Clientes;
                return query_cliente;
            }
            catch { return null; }
        }

        public async Task<Cliente> GetID(string id)
        {
            try
            {
                return await _context.Clientes.FindAsync(id);
            }
            catch { return null; }
        }

        public async Task<bool> Insert(Cliente model)
        {
            try
            {
                _context.Clientes.Add(model);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> Update(Cliente model)
        {
            try
            {
                _context.Clientes.Update(model);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }
    }
}
