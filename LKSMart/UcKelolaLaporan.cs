using LKSMart.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LKSMart
{
    public partial class UcKelolaLaporan : UserControl
    {
        public void LoadDate()
        {
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

        public void LoadTime()
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        public UcKelolaLaporan()
        {
            InitializeComponent();

            dgvLog.AutoGenerateColumns = false;

            dgvLog.Columns["ColumnNo"]!.DataPropertyName = "Num";
            dgvLog.Columns["ColumnTransDate"]!.DataPropertyName = "Time";
            dgvLog.Columns["ColumnTotalTrans"]!.DataPropertyName = "Total";
            dgvLog.Columns["ColumnCashierName"]!.DataPropertyName = "CashierName";
            dgvLog.Columns["ColumnCustomerName"]!.DataPropertyName = "CustomerName";
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            DateOnly startDate = DateOnly.FromDateTime(dtpStartDate.Value);
            DateOnly endDate = DateOnly.FromDateTime(dtpEndDate.Value);

            using (var dbContext = new LKSMartDBContext())
            {
                if (startDate > endDate)
                {
                    MessageBox.Show(
                        "Tanggal mulai tidak boleh lebih besar daripada tanggal selesai.",
                        "Peringatan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
                else
                {
                    var data = dbContext.TblTransaksis
                    .Where(t => t.TglTransaksi >= startDate && t.TglTransaksi <= endDate)
                    .Select(t => new
                    {
                        Num = t.NoTransaksi,
                        Time = t.TglTransaksi,
                        Total = t.TotalBayar,
                        CashierName = t.NamaKasir,
                        CustomerName = dbContext.TblPelanggans
                            .Where(p => p.IdPelanggan == t.IdPelanggan)
                            .Select(p => p.Nama)
                            .FirstOrDefault()
                    })
                    .ToList();

                    dgvLog.DataSource = data;

                }
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            LoadDate();
            LoadTime();
        }
    }
}
