using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class HistoriaClinica
{
    public int IdHistoria { get; set; }

    public int? IdMascota { get; set; }

    public int? IdCita { get; set; }

    public virtual Cita? IdCitaNavigation { get; set; }

    public virtual Mascota? IdMascotaNavigation { get; set; }
}
