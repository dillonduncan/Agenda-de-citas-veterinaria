using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Mascota
{
    public int IdMascota { get; set; }

    public int? IdCliente { get; set; }

    public string? NombreMascota { get; set; }

    public string? EspecieMascota { get; set; }

    public string? RazaMascota { get; set; }

    public DateOnly? FechaNacimientoMascota { get; set; }

    public string? SexoMascota { get; set; }

    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();

    public virtual ICollection<HistoriaClinica> HistoriaClinicas { get; set; } = new List<HistoriaClinica>();

    public virtual Cliente? IdClienteNavigation { get; set; }
}
