using System;
using System.Collections.Generic;

namespace LKSMart.Models;

public partial class TblTransaksi
{
    public int IdTransaksi { get; set; }

    public string NoTransaksi { get; set; } = null!;

    public DateOnly TglTransaksi { get; set; }

    public string? NamaKasir { get; set; }

    public long TotalBayar { get; set; }

    public int IdUser { get; set; }

    public int IdPelanggan { get; set; }

    public int IdBarang { get; set; }

    public virtual TblBarang IdBarangNavigation { get; set; } = null!;

    public virtual TblPelanggan IdPelangganNavigation { get; set; } = null!;

    public virtual TblUser IdUserNavigation { get; set; } = null!;
}
