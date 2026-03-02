using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string? NombreCleinte { get; set; }

    public string? TelefonoCliente { get; set; }

    public string? CorreoCliente { get; set; }

    public string? DireccionCliente { get; set; }

    public virtual ICollection<Mascota> Mascota { get; set; } = new List<Mascota>();
}
