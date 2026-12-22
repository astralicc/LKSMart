namespace LKSMart
{
    partial class UcKelolaTransaksi
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label10 = new Label();
            label9 = new Label();
            btnDelete = new Button();
            btnAdd = new Button();
            label6 = new Label();
            dgvKeranjang = new DataGridView();
            ColumnCode = new DataGridViewTextBoxColumn();
            ColumnNamaBarang = new DataGridViewTextBoxColumn();
            ColumnExpiredData = new DataGridViewTextBoxColumn();
            ColumnJumlahBarang = new DataGridViewTextBoxColumn();
            ColumnSatuan = new DataGridViewTextBoxColumn();
            ColumnHargaSatuan = new DataGridViewTextBoxColumn();
            tbNamaPelanggan = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            lblTime = new Label();
            lblDate = new Label();
            label2 = new Label();
            label1 = new Label();
            numKuantitas = new NumericUpDown();
            cmbMenu = new ComboBox();
            tbTelepon = new TextBox();
            timer = new System.Windows.Forms.Timer(components);
            label7 = new Label();
            label8 = new Label();
            label11 = new Label();
            lblDiskon = new Label();
            lblTotalHarga = new Label();
            label13 = new Label();
            btnBayar = new Button();
            lblChanges = new Label();
            label15 = new Label();
            btnSave = new Button();
            tbHargaSatuan = new TextBox();
            tbTotalHarga = new TextBox();
            numUang = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)dgvKeranjang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKuantitas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numUang).BeginInit();
            SuspendLayout();
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F);
            label10.ForeColor = Color.DimGray;
            label10.Location = new Point(322, 251);
            label10.Name = "label10";
            label10.Size = new Size(114, 25);
            label10.TabIndex = 67;
            label10.Text = "Total Harga";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 12F);
            label9.ForeColor = Color.DimGray;
            label9.Location = new Point(322, 176);
            label9.Name = "label9";
            label9.Size = new Size(94, 25);
            label9.TabIndex = 66;
            label9.Text = "Kuantitas";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.LightCoral;
            btnDelete.FlatAppearance.BorderColor = Color.IndianRed;
            btnDelete.FlatAppearance.BorderSize = 4;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnDelete.ForeColor = SystemColors.ButtonFace;
            btnDelete.ImageAlign = ContentAlignment.MiddleLeft;
            btnDelete.Location = new Point(612, 215);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(177, 62);
            btnDelete.TabIndex = 65;
            btnDelete.Text = "Reset";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.MediumSeaGreen;
            btnAdd.FlatAppearance.BorderColor = Color.SeaGreen;
            btnAdd.FlatAppearance.BorderSize = 4;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnAdd.ForeColor = SystemColors.ButtonFace;
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(612, 140);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(177, 62);
            btnAdd.TabIndex = 63;
            btnAdd.Text = "Tambah";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F);
            label6.ForeColor = Color.DimGray;
            label6.Location = new Point(322, 98);
            label6.Name = "label6";
            label6.Size = new Size(133, 25);
            label6.TabIndex = 62;
            label6.Text = "Harga Satuan";
            // 
            // dgvKeranjang
            // 
            dgvKeranjang.AllowUserToAddRows = false;
            dgvKeranjang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKeranjang.Columns.AddRange(new DataGridViewColumn[] { ColumnCode, ColumnNamaBarang, ColumnExpiredData, ColumnJumlahBarang, ColumnSatuan, ColumnHargaSatuan });
            dgvKeranjang.Location = new Point(18, 387);
            dgvKeranjang.Name = "dgvKeranjang";
            dgvKeranjang.RowHeadersWidth = 51;
            dgvKeranjang.Size = new Size(771, 239);
            dgvKeranjang.TabIndex = 61;
            // 
            // ColumnCode
            // 
            ColumnCode.HeaderText = "Kode Barang";
            ColumnCode.MinimumWidth = 6;
            ColumnCode.Name = "ColumnCode";
            ColumnCode.Width = 125;
            // 
            // ColumnNamaBarang
            // 
            ColumnNamaBarang.HeaderText = "Nama Barang";
            ColumnNamaBarang.MinimumWidth = 6;
            ColumnNamaBarang.Name = "ColumnNamaBarang";
            ColumnNamaBarang.Width = 125;
            // 
            // ColumnExpiredData
            // 
            ColumnExpiredData.HeaderText = "Expired Data";
            ColumnExpiredData.MinimumWidth = 6;
            ColumnExpiredData.Name = "ColumnExpiredData";
            ColumnExpiredData.Width = 125;
            // 
            // ColumnJumlahBarang
            // 
            ColumnJumlahBarang.HeaderText = "Jumlah Barang";
            ColumnJumlahBarang.MinimumWidth = 6;
            ColumnJumlahBarang.Name = "ColumnJumlahBarang";
            ColumnJumlahBarang.Width = 125;
            // 
            // ColumnSatuan
            // 
            ColumnSatuan.HeaderText = "Satuan";
            ColumnSatuan.MinimumWidth = 6;
            ColumnSatuan.Name = "ColumnSatuan";
            ColumnSatuan.Width = 125;
            // 
            // ColumnHargaSatuan
            // 
            ColumnHargaSatuan.HeaderText = "Harga Satuan";
            ColumnHargaSatuan.MinimumWidth = 6;
            ColumnHargaSatuan.Name = "ColumnHargaSatuan";
            ColumnHargaSatuan.Width = 125;
            // 
            // tbNamaPelanggan
            // 
            tbNamaPelanggan.Location = new Point(18, 283);
            tbNamaPelanggan.Name = "tbNamaPelanggan";
            tbNamaPelanggan.Size = new Size(247, 27);
            tbNamaPelanggan.TabIndex = 60;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(18, 252);
            label5.Name = "label5";
            label5.Size = new Size(163, 25);
            label5.TabIndex = 59;
            label5.Text = "Nama Pelanggan";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(18, 177);
            label4.Name = "label4";
            label4.Size = new Size(84, 25);
            label4.TabIndex = 58;
            label4.Text = "Telepon";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(18, 99);
            label3.Name = "label3";
            label3.Size = new Size(103, 25);
            label3.TabIndex = 56;
            label3.Text = "Pilih Menu";
            // 
            // lblTime
            // 
            lblTime.Font = new Font("Microsoft Sans Serif", 10F);
            lblTime.ForeColor = Color.FromArgb(65, 125, 155);
            lblTime.Location = new Point(711, 47);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(78, 20);
            lblTime.TabIndex = 55;
            lblTime.Text = "00:00";
            lblTime.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDate
            // 
            lblDate.Font = new Font("Microsoft Sans Serif", 10F);
            lblDate.ForeColor = Color.FromArgb(65, 125, 155);
            lblDate.Location = new Point(552, 17);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(237, 20);
            lblDate.TabIndex = 54;
            lblDate.Text = "Hari, Tanggal, Tahun";
            lblDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10F);
            label2.ForeColor = Color.DarkGray;
            label2.Location = new Point(19, 16);
            label2.Name = "label2";
            label2.Size = new Size(173, 20);
            label2.TabIndex = 53;
            label2.Text = "Halaman / Dashboard";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(65, 125, 155);
            label1.Location = new Point(17, 36);
            label1.Name = "label1";
            label1.Size = new Size(297, 31);
            label1.TabIndex = 52;
            label1.Text = "KELOLA TRANSAKSI";
            // 
            // numKuantitas
            // 
            numKuantitas.Enabled = false;
            numKuantitas.Location = new Point(322, 210);
            numKuantitas.Name = "numKuantitas";
            numKuantitas.Size = new Size(246, 27);
            numKuantitas.TabIndex = 72;
            numKuantitas.ValueChanged += numKuantitas_ValueChanged;
            // 
            // cmbMenu
            // 
            cmbMenu.FormattingEnabled = true;
            cmbMenu.Location = new Point(19, 130);
            cmbMenu.Name = "cmbMenu";
            cmbMenu.Size = new Size(246, 28);
            cmbMenu.TabIndex = 57;
            cmbMenu.SelectedIndexChanged += cmbMenu_SelectedIndexChanged;
            cmbMenu.Format += cmbMenu_Format;
            // 
            // tbTelepon
            // 
            tbTelepon.Location = new Point(19, 210);
            tbTelepon.Name = "tbTelepon";
            tbTelepon.Size = new Size(247, 27);
            tbTelepon.TabIndex = 74;
            // 
            // timer
            // 
            timer.Enabled = true;
            timer.Interval = 1000;
            timer.Tick += timer_Tick;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(65, 125, 155);
            label7.Location = new Point(13, 346);
            label7.Name = "label7";
            label7.Size = new Size(132, 29);
            label7.TabIndex = 75;
            label7.Text = "Keranjang";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F);
            label8.ForeColor = Color.FromArgb(65, 125, 155);
            label8.Location = new Point(511, 639);
            label8.Name = "label8";
            label8.Size = new Size(114, 25);
            label8.TabIndex = 76;
            label8.Text = "Total Harga";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F);
            label11.ForeColor = Color.FromArgb(65, 125, 155);
            label11.Location = new Point(511, 673);
            label11.Name = "label11";
            label11.Size = new Size(72, 25);
            label11.TabIndex = 77;
            label11.Text = "Diskon";
            // 
            // lblDiskon
            // 
            lblDiskon.Font = new Font("Microsoft Sans Serif", 12F);
            lblDiskon.ForeColor = Color.FromArgb(65, 125, 155);
            lblDiskon.Location = new Point(631, 673);
            lblDiskon.Name = "lblDiskon";
            lblDiskon.Size = new Size(158, 27);
            lblDiskon.TabIndex = 79;
            lblDiskon.Text = "Rp. 0";
            lblDiskon.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalHarga
            // 
            lblTotalHarga.Font = new Font("Microsoft Sans Serif", 12F);
            lblTotalHarga.ForeColor = Color.FromArgb(65, 125, 155);
            lblTotalHarga.Location = new Point(631, 634);
            lblTotalHarga.Name = "lblTotalHarga";
            lblTotalHarga.Size = new Size(158, 34);
            lblTotalHarga.TabIndex = 78;
            lblTotalHarga.Text = "Rp. 0";
            lblTotalHarga.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 12F);
            label13.ForeColor = Color.FromArgb(65, 125, 155);
            label13.Location = new Point(19, 703);
            label13.Name = "label13";
            label13.Size = new Size(59, 25);
            label13.TabIndex = 80;
            label13.Text = "Uang";
            // 
            // btnBayar
            // 
            btnBayar.BackColor = Color.MediumSeaGreen;
            btnBayar.FlatAppearance.BorderColor = Color.SeaGreen;
            btnBayar.FlatAppearance.BorderSize = 4;
            btnBayar.FlatStyle = FlatStyle.Flat;
            btnBayar.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            btnBayar.ForeColor = SystemColors.ButtonFace;
            btnBayar.ImageAlign = ContentAlignment.MiddleLeft;
            btnBayar.Location = new Point(19, 741);
            btnBayar.Name = "btnBayar";
            btnBayar.Size = new Size(265, 52);
            btnBayar.TabIndex = 82;
            btnBayar.Text = "Bayar";
            btnBayar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBayar.UseVisualStyleBackColor = false;
            btnBayar.Click += btnBayar_Click;
            // 
            // lblChanges
            // 
            lblChanges.Font = new Font("Microsoft Sans Serif", 12F);
            lblChanges.ForeColor = Color.FromArgb(65, 125, 155);
            lblChanges.Location = new Point(130, 799);
            lblChanges.Name = "lblChanges";
            lblChanges.Size = new Size(154, 34);
            lblChanges.TabIndex = 84;
            lblChanges.Text = "Rp. 0";
            lblChanges.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 12F);
            label15.ForeColor = Color.FromArgb(65, 125, 155);
            label15.Location = new Point(19, 804);
            label15.Name = "label15";
            label15.Size = new Size(105, 25);
            label15.TabIndex = 83;
            label15.Text = "Kembalian";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(85, 150, 185);
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(65, 125, 155);
            btnSave.FlatAppearance.BorderSize = 4;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnSave.ForeColor = SystemColors.ButtonFace;
            btnSave.Location = new Point(652, 741);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(138, 52);
            btnSave.TabIndex = 85;
            btnSave.Text = "Simpan";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // tbHargaSatuan
            // 
            tbHargaSatuan.Location = new Point(321, 131);
            tbHargaSatuan.Name = "tbHargaSatuan";
            tbHargaSatuan.ReadOnly = true;
            tbHargaSatuan.Size = new Size(247, 27);
            tbHargaSatuan.TabIndex = 86;
            // 
            // tbTotalHarga
            // 
            tbTotalHarga.Location = new Point(322, 283);
            tbTotalHarga.Name = "tbTotalHarga";
            tbTotalHarga.ReadOnly = true;
            tbTotalHarga.Size = new Size(247, 27);
            tbTotalHarga.TabIndex = 87;
            // 
            // numUang
            // 
            numUang.Location = new Point(130, 701);
            numUang.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numUang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numUang.Name = "numUang";
            numUang.Size = new Size(154, 27);
            numUang.TabIndex = 88;
            numUang.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // UcKelolaTransaksi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMargin = new Size(0, 20);
            Controls.Add(numUang);
            Controls.Add(tbTotalHarga);
            Controls.Add(tbHargaSatuan);
            Controls.Add(btnSave);
            Controls.Add(lblChanges);
            Controls.Add(label15);
            Controls.Add(btnBayar);
            Controls.Add(label13);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(lblDiskon);
            Controls.Add(lblTotalHarga);
            Controls.Add(label11);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(tbTelepon);
            Controls.Add(numKuantitas);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label6);
            Controls.Add(dgvKeranjang);
            Controls.Add(tbNamaPelanggan);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cmbMenu);
            Controls.Add(label3);
            Controls.Add(lblTime);
            Controls.Add(lblDate);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UcKelolaTransaksi";
            Size = new Size(831, 873);
            ((System.ComponentModel.ISupportInitialize)dgvKeranjang).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKuantitas).EndInit();
            ((System.ComponentModel.ISupportInitialize)numUang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private NumericUpDown numJumlahBarang;
        private DateTimePicker dtpExpiredData;
        private TextBox tbKodeBarang;
        private Label label10;
        private Label label9;
        private Button btnDelete;
        private Button btnAdd;
        private Label label6;
        private DataGridView dgvKeranjang;
        private DataGridViewTextBoxColumn ColumnCode;
        private DataGridViewTextBoxColumn ColumnNamaBarang;
        private DataGridViewTextBoxColumn ColumnExpiredData;
        private DataGridViewTextBoxColumn ColumnJumlahBarang;
        private DataGridViewTextBoxColumn ColumnSatuan;
        private DataGridViewTextBoxColumn ColumnHargaSatuan;
        private TextBox tbNamaPelanggan;
        private Label label5;
        private Label label4;
        private ComboBox cmbSatuan;
        private Label label3;
        private Label lblTime;
        private Label lblDate;
        private Label label2;
        private Label label1;
        private NumericUpDown numKuantitas;
        private ComboBox cmbMenu;
        private TextBox tbTelepon;
        private System.Windows.Forms.Timer timer;
        private Label label7;
        private Label label8;
        private Label label11;
        private Label lblDiskon;
        private Label lblTotalHarga;
        private Label label13;
        private Button btnBayar;
        private Label lblChanges;
        private Label label15;
        private Button btnSave;
        private TextBox tbHargaSatuan;
        private TextBox tbTotalHarga;
        private NumericUpDown numUang;
    }
}
