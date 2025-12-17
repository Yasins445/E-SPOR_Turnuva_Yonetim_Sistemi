using System;
using System.Collections.Generic;

namespace E_Spor_Turnuva_Yönetim_Sistemi.Models;

public partial class OyuncuPerforman
{
    public int UserId { get; set; }

    public int? ToplamMac { get; set; }

    public int? ToplamKill { get; set; }

    public int? ToplamDeath { get; set; }

    public double? KdOrani { get; set; }

    public virtual User User { get; set; } = null!;
}
