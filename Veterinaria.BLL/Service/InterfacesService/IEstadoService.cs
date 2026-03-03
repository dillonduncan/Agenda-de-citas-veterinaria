using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veterinaria.Models;

namespace Veterinaria.BLL.Service.InterfacesService
{
    public interface IEstadoService
    {
        Task<Estado> GetID(int id);
        Task<IQueryable<Estado>> GetAll();
    }
}
