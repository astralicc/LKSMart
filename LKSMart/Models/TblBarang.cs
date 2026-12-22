using System;
using System.Collections.Generic;

namespace LKSMart.Models;

public partial class TblBarang
{
    public int IdBarang { get; set; }

    public string KodeBarang { get; set; } = null!;

    public string NamaBarang { get; set; } = null!;

    public DateOnly ExpiredDate { get; set; }

    public long JumlahBarang { get; set; }

    public string Satuan { get; set; } = null!;

    public long HargaSatuan { get; set; }

    public virtual ICollection<TblTransaksi> TblTransaksis { get; set; } = new List<TblTransaksi>();
}
