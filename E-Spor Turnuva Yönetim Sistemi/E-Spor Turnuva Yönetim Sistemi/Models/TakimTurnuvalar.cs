using System;
using System.Collections.Generic;

namespace E_Spor_Turnuva_Yönetim_Sistemi.Models;

public partial class TakimTurnuvalar
{
    public int TakimId { get; set; }

    public int TurnuvaId { get; set; }

    public DateOnly? KatilmaTarihi { get; set; }

    public int? Sıralama { get; set; }

    public virtual Takimlar Takim { get; set; } = null!;

    public virtual Turnuvalar Turnuva { get; set; } = null!;
}
