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
    public partial class UcLogAktivitas : UserControl
    {
        public void LoadDate()
        {
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

        public void LoadTime()
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        public void LoadDataLog()
        {
            using (var dbContext = new LKSMartDBContext())
            {
                var data = dbContext.TblLogs
                    .Select(log => new
                    {
                        Num = log.IdLog,
                        Username = dbContext.TblUsers
                            .Where(user => user.IdUser == log.IdUser)
                            .Select(user => user.Username)
                            .FirstOrDefault(),
                        Time = log.Waktu,
                        Activity = log.Aktivitas
                    })
                    .ToList();
                dgvLog.DataSource = data;
            }
        }

        public UcLogAktivitas()
        {
            InitializeComponent();

            dgvLog.AutoGenerateColumns = false;

            dgvLog.Columns["ColumnNum"]!.DataPropertyName = "Num";
            dgvLog.Columns["ColumnUsername"]!.DataPropertyName = "Username";
            dgvLog.Columns["ColumnTime"]!.DataPropertyName = "Time";
            dgvLog.Columns["ColumnActivity"]!.DataPropertyName = "Activity";

            LoadDataLog();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddTicks(-1);

            using (var dbContext = new LKSMartDBContext())
            {
                if (startDate > endDate)
                {
                    MessageBox.Show(
                        "Tanggal mulai tidak boleh lebih besar daripada tanggal selesai.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }
                else
                {
                    var filteredData = dbContext.TblLogs
                        .Where(log => log.Waktu >= startDate && log.Waktu <= endDate)
                        .Select(log => new
                        {
                            Num = log.IdLog,
                            Username = dbContext.TblUsers
                                .Where(user => user.IdUser == log.IdUser)
                                .Select(user => user.Username)
                                .FirstOrDefault(),
                            Time = log.Waktu,
                            Activity = log.Aktivitas
                        })
                        .ToList();

                    dgvLog.DataSource = filteredData;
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
