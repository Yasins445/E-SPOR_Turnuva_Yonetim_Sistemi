using System;
using System.Collections.Generic;

namespace E_Spor_Turnuva_Yönetim_Sistemi.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Sifre { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public virtual ICollection<OyuncuGecmi> OyuncuGecmis { get; set; } = new List<OyuncuGecmi>();

    public virtual OyuncuPerforman? OyuncuPerforman { get; set; }

    public virtual ICollection<Turnuvalar> Turnuvalars { get; set; } = new List<Turnuvalar>();

    public virtual ICollection<Takimlar> Takims { get; set; } = new List<Takimlar>();
}
