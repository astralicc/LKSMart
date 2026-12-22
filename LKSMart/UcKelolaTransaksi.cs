using LKSMart.Data;
using LKSMart.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LKSMart
{
    public partial class UcKelolaTransaksi : UserControl
    {
        private readonly BindingList<Keranjang> _cart = new BindingList<Keranjang>();
        private static readonly CultureInfo _idCulture = new CultureInfo("id-ID");

        // State harga per item (input atas)
        private long _hargaSatuan = 0;
        private long _totalHarga = 0;

        // State transaksi keranjang (bagian bawah)
        private long _subTotal = 0;
        private long _diskon = 0;
        private long _grandTotal = 0; // Total akhir yang harus dibayar (_subTotal - _diskon)
        private long _kembalian = 0;
        private bool _isPaid = false;

        // Simpan ID kasir yang sedang login (isi dari constructor / class Session lu)
        private readonly int _currentUserId;

        public UcKelolaTransaksi(int currentUserId = 1)
        {
            InitializeComponent();
            _currentUserId = currentUserId;

            // 1. Setup DataGridView Keranjang
            dgvKeranjang.AutoGenerateColumns = false;
            dgvKeranjang.AllowUserToAddRows = false;
            dgvKeranjang.Columns["ColumnCode"]!.DataPropertyName = "KodeBarang";
            dgvKeranjang.Columns["ColumnNamaBarang"]!.DataPropertyName = "NamaBarang";
            dgvKeranjang.Columns["ColumnExpiredData"]!.DataPropertyName = "ExpiredDate";
            dgvKeranjang.Columns["ColumnJumlahBarang"]!.DataPropertyName = "JumlahBarang";
            dgvKeranjang.Columns["ColumnSatuan"]!.DataPropertyName = "Satuan";
            dgvKeranjang.Columns["ColumnHargaSatuan"]!.DataPropertyName = "HargaSatuan";
            dgvKeranjang.DataSource = _cart;

            // 2. Setup NumericUpDown sebelum LoadMenu()
            numKuantitas.Enabled = false;
            numKuantitas.Maximum = long.MaxValue;

            numUang.Enabled = true;
            numUang.Minimum = 0;
            numUang.Maximum = long.MaxValue;
            numUang.Value = 0;

            // 3. Tampilan awal label
            lblTotalHarga.Text = FormatRupiah(0);
            lblDiskon.Text = FormatRupiah(0);
            lblChanges.Text = FormatRupiah(0);

            LoadMenu();
        }

        private string FormatRupiah(long amount)
        {
            return $"Rp. {amount.ToString("N0", _idCulture)}";
        }

        public void LoadDate()
        {
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

        public void LoadTime()
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            LoadDate();
            LoadTime();
        }

        public void LoadMenu()
        {
            using (var dbContext = new LKSMartDBContext())
            {
                var barang = dbContext.TblBarangs.ToList();

                cmbMenu.DisplayMember = "NamaBarang";
                cmbMenu.ValueMember = "IdBarang";
                cmbMenu.DataSource = barang;

                cmbMenu.SelectedIndex = -1;
            }
        }

        private void HitungTotalHarga()
        {
            long qty = (long)numKuantitas.Value;
            _totalHarga = _hargaSatuan * qty;
            tbTotalHarga.Text = FormatRupiah(_totalHarga);
        }

        private void cmbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedItem is TblBarang barang)
            {
                numKuantitas.Enabled = true;
                numKuantitas.Minimum = 1;
                numKuantitas.Value = 1;
                _hargaSatuan = barang.HargaSatuan;
                tbHargaSatuan.Text = FormatRupiah(_hargaSatuan);
            }
            else
            {
                numKuantitas.Enabled = false;
                numKuantitas.Minimum = 0;
                numKuantitas.Value = 0;
                _hargaSatuan = 0;
                tbHargaSatuan.Text = FormatRupiah(0);
            }

            HitungTotalHarga();
        }

        private void cmbMenu_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is TblBarang barang)
            {
                e.Value = $"{barang.KodeBarang} - {barang.NamaBarang}";
            }
        }

        private void numKuantitas_ValueChanged(object sender, EventArgs e)
        {
            HitungTotalHarga();
        }

        // ==========================================
        // 1. LOGIKA DISKON & TOTAL KERANJANG
        // ==========================================
        private long HitungDiskon(long subTotal)
        {
            // Contoh aturan: belanja >= Rp 100.000 dapat diskon 10%
            // Ubah syarat/persentase ini sesuai ketentuan soal LKS lu
            if (subTotal >= 100_000)
            {
                return (long)(subTotal * 0.10);
            }

            return 0;
        }

        public void UpdateTotalHarga()
        {
            _subTotal = _cart.Sum(item => item.Subtotal);
            _diskon = HitungDiskon(_subTotal);
            _grandTotal = _subTotal - _diskon;

            lblDiskon.Text = FormatRupiah(_diskon);
            lblTotalHarga.Text = FormatRupiah(_grandTotal);

            // Reset status bayar setiap kali isi keranjang berubah
            _isPaid = false;
            _kembalian = 0;
            lblChanges.Text = FormatRupiah(0);
        }

        // ==========================================
        // 2. TAMBAH KE KERANJANG
        // ==========================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedItem is not TblBarang barang)
            {
                MessageBox.Show("Pilih barang terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long qty = (long)numKuantitas.Value;
            if (qty <= 0)
            {
                MessageBox.Show("Kuantitas tidak boleh 0.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existingItem = _cart.FirstOrDefault(cart => cart.IdBarang == barang.IdBarang);
            long totalRequestedQty = qty + (existingItem?.JumlahBarang ?? 0);

            if (totalRequestedQty > barang.JumlahBarang)
            {
                MessageBox.Show(
                    $"Stok tidak mencukupi! Sisa stok {barang.NamaBarang}: {barang.JumlahBarang}.",
                    "Stok Kurang",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (existingItem != null)
            {
                existingItem.JumlahBarang += qty;
                _cart.ResetBindings();
            }
            else
            {
                _cart.Add(new Keranjang
                {
                    IdBarang = barang.IdBarang,
                    KodeBarang = barang.KodeBarang,
                    NamaBarang = barang.NamaBarang,
                    ExpiredDate = barang.ExpiredDate,
                    JumlahBarang = qty,
                    Satuan = barang.Satuan,
                    HargaSatuan = barang.HargaSatuan
                });
            }

            UpdateTotalHarga();
            cmbMenu.SelectedIndex = -1;
        }

        // ==========================================
        // 3. LOGIKA BAYAR & KEMBALIAN
        // ==========================================
        public void UpdateKembalian()
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long uang = (long)numUang.Value;

            if (uang < _grandTotal)
            {
                long kurang = _grandTotal - uang;
                MessageBox.Show(
                    $"Uang tunai tidak mencukupi! Kurang {FormatRupiah(kurang)}.",
                    "Pembayaran Kurang",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                _isPaid = false;
                _kembalian = 0;
                lblChanges.Text = FormatRupiah(0);
                return;
            }

            _kembalian = uang - _grandTotal;
            lblChanges.Text = FormatRupiah(_kembalian);
            _isPaid = true;
        }

        private void btnBayar_Click(object sender, EventArgs e)
        {
            UpdateKembalian();
        }

        // ==========================================
        // 4. LOGIKA SIMPAN KE DATABASE + POTONG STOK
        // ==========================================
        private string GenerateNoTransaksi(LKSMartDBContext dbContext)
        {
            // Format otomatis: TR20261222-001
            string prefix = $"TR{DateTime.Now:yyyyMMdd}-";

            var lastNo = dbContext.TblTransaksis
                .Where(t => t.NoTransaksi.StartsWith(prefix))
                .OrderByDescending(t => t.NoTransaksi)
                .Select(t => t.NoTransaksi)
                .FirstOrDefault();

            int nextNumber = 1;
            if (!string.IsNullOrEmpty(lastNo))
            {
                string numberPart = lastNo.Substring(prefix.Length);
                if (int.TryParse(numberPart, out int parsed))
                {
                    nextNumber = parsed + 1;
                }
            }

            return $"{prefix}{nextNumber:D3}";
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            // Guard 1: Keranjang tidak boleh kosong
            if (_cart.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Guard 2: Wajib klik Bayar dulu & cek ulang nominal uang
            long uang = (long)numUang.Value;
            if (!_isPaid || uang < _grandTotal)
            {
                MessageBox.Show("Silakan lakukan pembayaran dengan klik tombol Bayar terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string telepon = tbTelepon.Text.Trim();
            string namaPelanggan = tbNamaPelanggan.Text.Trim();
            string noTransaksi;

            try
            {
                using (var dbContext = new LKSMartDBContext())
                using (var dbTransaction = dbContext.Database.BeginTransaction())
                {
                    // A. Cek / simpan data pelanggan kalau Telepon diisi
                    int? idPelanggan = null;
                    if (!string.IsNullOrEmpty(telepon))
                    {
                        var pelanggan = dbContext.TblPelanggans
                            .FirstOrDefault(p => p.Telepon == telepon);

                        if (pelanggan == null)
                        {
                            pelanggan = new TblPelanggan
                            {
                                Telepon = telepon,
                                Nama = string.IsNullOrEmpty(namaPelanggan) ? "Umum" : namaPelanggan
                            };
                            dbContext.TblPelanggans.Add(pelanggan);
                            dbContext.SaveChanges(); // Save dulu supaya IdPelanggan ter-generate
                        }

                        idPelanggan = pelanggan.IdPelanggan;
                    }

                    // B. Buat 1 nomor transaksi untuk seluruh isi keranjang
                    noTransaksi = GenerateNoTransaksi(dbContext);

                    // C. Simpan tiap barang di keranjang + kurangi stok di TblBarang
                    foreach (var item in _cart)
                    {
                        var barangDb = dbContext.TblBarangs.Find(item.IdBarang);
                        if (barangDb == null || barangDb.JumlahBarang < item.JumlahBarang)
                        {
                            dbTransaction.Rollback();
                            MessageBox.Show(
                                $"Transaksi dibatalkan. Stok {item.NamaBarang} di database tidak mencukupi.",
                                "Stok Berubah",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                            return;
                        }

                        // Potong stok
                        barangDb.JumlahBarang -= item.JumlahBarang;

                        // Insert baris transaksi (sesuaikan nama kolom dengan TblTransaksi.cs lu)
                        var transaksi = new TblTransaksi
                        {
                            NoTransaksi = noTransaksi,
                            TglTransaksi = DateOnly.FromDateTime(DateTime.Now),
                            TotalBayar = item.Subtotal,
                            IdUser = _currentUserId,
                            IdBarang = item.IdBarang,
                            IdPelanggan = (int)idPelanggan!
                        };

                        dbContext.TblTransaksis.Add(transaksi);
                    }

                    dbContext.SaveChanges();
                    dbTransaction.Commit();
                }
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show(
                    $"Gagal menyimpan transaksi ke database.\nDetail: {ex.InnerException?.Message ?? ex.Message}",
                    "Error Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // D. UI feedback & refresh data HANYA setelah DbContext selesai
            MessageBox.Show(
                $"Transaksi {noTransaksi} berhasil disimpan!\nKembalian: {FormatRupiah(_kembalian)}",
                "Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            ResetTransaksi();
            LoadMenu(); // Wajib reload biar stok terbaru di DB ikut ter-update di cmbMenu
        }

        // ==========================================
        // 5. RESET FORM & KERANJANG
        // ==========================================
        private void ResetTransaksi()
        {
            _cart.Clear();
            cmbMenu.SelectedIndex = -1;
            tbTelepon.Clear();
            tbNamaPelanggan.Clear();
            numUang.Value = 0;

            UpdateTotalHarga(); // Otomatis reset _subTotal, _diskon, _grandTotal, _isPaid, dan semua label
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetTransaksi();
        }
    }
}
