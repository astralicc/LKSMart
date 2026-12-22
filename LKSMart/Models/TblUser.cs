using System;
using System.Collections.Generic;

namespace LKSMart.Models;

public partial class TblUser
{
    public int IdUser { get; set; }

    public string TipeUser { get; set; } = null!;

    public string Nama { get; set; } = null!;

    public string Alamat { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Telepon { get; set; } = null!;

    public string? Password { get; set; }

    public virtual ICollection<TblLog> TblLogs { get; set; } = new List<TblLog>();

    public virtual ICollection<TblTransaksi> TblTransaksis { get; set; } = new List<TblTransaksi>();
}
