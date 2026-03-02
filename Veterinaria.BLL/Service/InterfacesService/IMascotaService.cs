using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.Models;

namespace Veterinaria.BLL.Service.InterfacesService
{
    public interface IMascotaService
    {
        Task<bool> Insert(Mascota model);
        Task<bool> Update(Mascota model);
        Task<bool> Delete(string id);
        Task<Mascota> GetID(string id);
        Task<IQueryable<Mascota>> GetAll();
        Task<IQueryable<Mascota>> GetAllForCliente(string idCliente);

    }
}
