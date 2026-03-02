using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Estado
{
    public int IdEstado { get; set; }

    public string? NombreEstado { get; set; }

    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();
}
