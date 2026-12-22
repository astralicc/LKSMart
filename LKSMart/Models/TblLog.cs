using System;
using System.Collections.Generic;

namespace LKSMart.Models;

public partial class TblLog
{
    public int IdLog { get; set; }

    public DateTime Waktu { get; set; }

    public string Aktivitas { get; set; } = null!;

    public int IdUser { get; set; }

    public virtual TblUser IdUserNavigation { get; set; } = null!;
}
