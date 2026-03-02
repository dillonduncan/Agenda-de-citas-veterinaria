using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Cita
{
    public int IdCita { get; set; }

    public int? IdMascota { get; set; }

    public int? IdVeterinario { get; set; }

    public int? IdServicio { get; set; }

    public DateTime? FechaCita { get; set; }

    public int? IdEstadoCita { get; set; }

    public string? MotivoConsultaCita { get; set; }

    public virtual ICollection<HistoriaClinica> HistoriaClinicas { get; set; } = new List<HistoriaClinica>();

    public virtual Estado? IdEstadoCitaNavigation { get; set; }

    public virtual Mascota? IdMascotaNavigation { get; set; }

    public virtual Servicio? IdServicioNavigation { get; set; }

    public virtual Veterinario? IdVeterinarioNavigation { get; set; }
}
