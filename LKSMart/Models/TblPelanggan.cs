using System;
using System.Collections.Generic;

namespace LKSMart.Models;

public partial class TblPelanggan
{
    public int IdPelanggan { get; set; }

    public string Nama { get; set; } = null!;

    public string Telepon { get; set; } = null!;

    public virtual ICollection<TblTransaksi> TblTransaksis { get; set; } = new List<TblTransaksi>();
}
