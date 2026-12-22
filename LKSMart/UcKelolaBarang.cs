using LKSMart.Data;
using LKSMart.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace LKSMart
{
    public partial class UcKelolaBarang : UserControl
    {
        private int? _selectedBarangId = null;

        public UcKelolaBarang()
        {
            InitializeComponent();

            dgvBarang.AutoGenerateColumns = false;
            dgvBarang.Columns["ColumnCode"]!.DataPropertyName = "KodeBarang";
            dgvBarang.Columns["ColumnNamaBarang"]!.DataPropertyName = "NamaBarang";
            dgvBarang.Columns["ColumnExpiredData"]!.DataPropertyName = "ExpiredDate";
            dgvBarang.Columns["ColumnJumlahBarang"]!.DataPropertyName = "JumlahBarang";
            dgvBarang.Columns["ColumnSatuan"]!.DataPropertyName = "Satuan";
            dgvBarang.Columns["ColumnHargaSatuan"]!.DataPropertyName = "HargaSatuan";

            LoadDate();
            LoadTime();
            LoadDataBarang();
        }

        public void LoadDate()
        {
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

        public void LoadTime()
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        public void LoadDataBarang()
        {
            using (var dbContext = new LKSMartDBContext())
            {
                dgvBarang.DataSource = dbContext.TblBarangs.ToList();
            }
        }

        public void ClearData()
        {
            tbKodeBarang.Text = "";
            tbNamaBarang.Text = "";
            numJumlahBarang.Value = 0;
            numHargaSatuan.Value = 0;
            cmbSatuan.SelectedIndex = -1;
            dtpExpiredData.Value = DateTime.Today;
            _selectedBarangId = null;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(tbKodeBarang.Text))
            {
                MessageBox.Show("Kode barang tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(numJumlahBarang.Text) || !decimal.TryParse(numJumlahBarang.Text, out decimal jumlah) || jumlah < 0)
            {
                MessageBox.Show("Jumlah barang harus berupa angka positif!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(tbNamaBarang.Text))
            {
                MessageBox.Show("Nama barang tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbSatuan.SelectedIndex < 0 || cmbSatuan.SelectedItem == null)
            {
                MessageBox.Show("Satuan barang tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (dtpExpiredData.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Tanggal expired tidak boleh kurang dari tanggal sekarang!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(numHargaSatuan.Text) || !decimal.TryParse(numHargaSatuan.Text, out decimal harga) || harga < 0)
            {
                MessageBox.Show("Harga barang harus berupa angka positif!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            LoadDate();
            LoadTime();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (var dbContext = new LKSMartDBContext())
                {
                    var newBarang = new TblBarang
                    {
                        KodeBarang = tbKodeBarang.Text.Trim(),
                        JumlahBarang = (long)numJumlahBarang.Value,
                        NamaBarang = tbNamaBarang.Text.Trim(),
                        Satuan = cmbSatuan.Text,
                        ExpiredDate = DateOnly.FromDateTime(dtpExpiredData.Value),
                        HargaSatuan = (long)numHargaSatuan.Value
                    };

                    dbContext.TblBarangs.Add(newBarang);
                    dbContext.SaveChanges();
                }

                MessageBox.Show("Data barang berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataBarang();
                ClearData();
            }
            catch (DbUpdateException)
            {
                MessageBox.Show("Data barang gagal ditambahkan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedBarangId == null)
            {
                MessageBox.Show("Silahkan pilih barang!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;

            try
            {
                using (var dbContext = new LKSMartDBContext())
                {
                    var existingBarang = dbContext.TblBarangs.Find(_selectedBarangId);

                    if (existingBarang == null)
                    {
                        MessageBox.Show("Data barang tidak ditemukan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    existingBarang.KodeBarang = tbKodeBarang.Text.Trim();
                    existingBarang.JumlahBarang = (long)numJumlahBarang.Value;
                    existingBarang.NamaBarang = tbNamaBarang.Text.Trim();
                    existingBarang.Satuan = cmbSatuan.Text;
                    existingBarang.ExpiredDate = DateOnly.FromDateTime(dtpExpiredData.Value);
                    existingBarang.HargaSatuan = (long)numHargaSatuan.Value;

                    dbContext.SaveChanges();
                }

                MessageBox.Show("Data barang berhasil diperbaharui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataBarang();
                ClearData();
            }
            catch (DbUpdateException)
            {
                MessageBox.Show("Data barang gagal diperbaharui!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvBarang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedBarang = dgvBarang.Rows[e.RowIndex];

                if (selectedBarang.DataBoundItem is TblBarang barang)
                {
                    _selectedBarangId = barang.IdBarang;

                    tbKodeBarang.Text = barang.KodeBarang;
                    numJumlahBarang.Value = barang.JumlahBarang;
                    tbNamaBarang.Text = barang.NamaBarang;
                    cmbSatuan.Text = barang.Satuan;
                    dtpExpiredData.Value = barang.ExpiredDate.ToDateTime(TimeOnly.MinValue);
                    numHargaSatuan.Value = barang.HargaSatuan;
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedBarangId == null)
            {
                MessageBox.Show("Silahkan pilih barang!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dbContext = new LKSMartDBContext())
            {
                var selectedBarang = dbContext.TblBarangs.Find(_selectedBarangId);
                if (selectedBarang == null) return;

                var confirmResult = MessageBox.Show(
                    $"Yakin ingin menghapus {selectedBarang.NamaBarang}?",
                    "Peringatan",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirmResult == DialogResult.Yes)
                {
                    dbContext.TblBarangs.Remove(selectedBarang);
                    dbContext.SaveChanges();

                    MessageBox.Show("Data barang berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataBarang();
                    ClearData();
                }
            }
        }
    }
}
