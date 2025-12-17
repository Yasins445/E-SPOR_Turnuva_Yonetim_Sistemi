using System;
using System.Collections.Generic;

namespace E_Spor_Turnuva_Yönetim_Sistemi.Models;

public partial class Maclar
{
    public int MacId { get; set; }

    public int? TurnuvaId { get; set; }

    public int? Takim1Id { get; set; }

    public int? Takim2Id { get; set; }

    public int? KazananTakimId { get; set; }

    public DateTime? OynanmaTarihi { get; set; }

    public virtual Takimlar? KazananTakim { get; set; }

    public virtual Takimlar? Takim1 { get; set; }

    public virtual Takimlar? Takim2 { get; set; }

    public virtual Turnuvalar? Turnuva { get; set; }
}
