using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Servicio
{
    public int IdServicio { get; set; }

    public string? NombreServicio { get; set; }

    public decimal? CostoServicio { get; set; }

    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();
}
