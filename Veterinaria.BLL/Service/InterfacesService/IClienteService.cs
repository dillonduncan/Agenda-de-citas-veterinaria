using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.Models;

namespace Veterinaria.BLL.Service.InterfacesService
{
    public interface IClienteService
    {
        Task<bool> Insert(Cliente model);
        Task<bool> Update(Cliente model);
        Task<bool> Delete(string id);
        Task<Cliente> GetID(string id);
        Task<IQueryable<Cliente>> GetAll();
    }
}
