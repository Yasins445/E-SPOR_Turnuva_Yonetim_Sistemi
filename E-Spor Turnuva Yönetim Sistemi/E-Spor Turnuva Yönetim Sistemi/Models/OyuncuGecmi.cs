using System;
using System.Collections.Generic;

namespace E_Spor_Turnuva_Yönetim_Sistemi.Models;

public partial class OyuncuGecmi
{
    public int UserId { get; set; }

    public int TakimId { get; set; }

    public DateOnly BaslangicTarihi { get; set; }

    public DateOnly? BitisTarihi { get; set; }

    public virtual Takimlar Takim { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
