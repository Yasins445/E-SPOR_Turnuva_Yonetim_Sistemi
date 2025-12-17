using System;
using System.Collections.Generic;

namespace E_Spor_Turnuva_Yönetim_Sistemi.Models;

public partial class Takimlar
{
    public int TakimId { get; set; }

    public string TakimAdi { get; set; } = null!;

    public DateOnly? KurulusTarihi { get; set; }

    public decimal? ToplamOdul { get; set; }

    public int? KatildigiMacSayisi { get; set; }

    public int? KazandigiMacSayisi { get; set; }

    public virtual ICollection<Maclar> MaclarKazananTakims { get; set; } = new List<Maclar>();

    public virtual ICollection<Maclar> MaclarTakim1s { get; set; } = new List<Maclar>();

    public virtual ICollection<Maclar> MaclarTakim2s { get; set; } = new List<Maclar>();

    public virtual ICollection<OyuncuGecmi> OyuncuGecmis { get; set; } = new List<OyuncuGecmi>();

    public virtual ICollection<TakimTurnuvalar> TakimTurnuvalars { get; set; } = new List<TakimTurnuvalar>();

    public virtual ICollection<Turnuvalar> Turnuvalars { get; set; } = new List<Turnuvalar>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
