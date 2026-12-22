using System;
using System.Collections.Generic;
using System.Text;

namespace LKSMart.Models
{
    public class Keranjang
    {
        public int IdBarang { get; set; }
        public string KodeBarang { get; set; } = string.Empty;
        public string NamaBarang { get; set; } = string.Empty;
        public DateOnly ExpiredDate { get; set; }
        public long JumlahBarang { get; set; }
        public string Satuan { get; set; } = string.Empty;
        public long HargaSatuan { get; set; }

        public long Subtotal => HargaSatuan * JumlahBarang;
    }
}
