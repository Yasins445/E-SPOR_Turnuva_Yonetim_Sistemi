using System;
using System.Collections.Generic;

namespace E_Spor_Turnuva_Yönetim_Sistemi.Models;

public partial class Turnuvalar
{
    public int TurnuvaId { get; set; }

    public string TurnuvaAdi { get; set; } = null!;

    public DateOnly? BaslangicTarihi { get; set; }

    public DateOnly? BitisTarihi { get; set; }

    public int MaxTakimSayisi { get; set; }

    public decimal? Odul { get; set; }

    public string? Aciklama { get; set; }

    public string? EslesmeTuru { get; set; }

    public bool? AktifMi { get; set; }

    public int? AdminId { get; set; }

    public int? KazananTakimId { get; set; }

    public virtual User? Admin { get; set; }

    public virtual Takimlar? KazananTakim { get; set; }

    public virtual ICollection<Maclar> Maclars { get; set; } = new List<Maclar>();

    public virtual ICollection<TakimTurnuvalar> TakimTurnuvalars { get; set; } = new List<TakimTurnuvalar>();
}
