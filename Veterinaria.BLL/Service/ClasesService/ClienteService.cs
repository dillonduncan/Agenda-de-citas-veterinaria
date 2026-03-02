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
    public class ClienteService : IClienteService
    {
        private readonly IGenericRepository<Cliente> _clienterep;
        public ClienteService(IGenericRepository<Cliente> clienterep)
        {
            _clienterep = clienterep;
        }
        public Task<bool> Delete(string id)
        {
            return _clienterep.Delete(id);
        }

        public Task<IQueryable<Cliente>> GetAll()
        {
            return _clienterep.GetAll();
        }

        public Task<Cliente> GetID(string id)
        {
            return _clienterep.GetID(id);
        }
        public Task<bool> Insert(Cliente model)
        {
            return _clienterep.Insert(model);
        }

        public Task<bool> Update(Cliente model)
        {
            return _clienterep.Update(model);
        }
    }
}
