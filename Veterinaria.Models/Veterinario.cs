using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Veterinario
{
    public int IdVeterinario { get; set; }

    public string? NombreVeterinario { get; set; }

    public string? EspecialidadVeterinario { get; set; }

    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();
}
