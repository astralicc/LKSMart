namespace LKSMart
{
    partial class UcKelolaBarang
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
            lblTime = new Label();
            lblDate = new Label();
            label2 = new Label();
            label1 = new Label();
            timer = new System.Windows.Forms.Timer(components);
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            label6 = new Label();
            dgvBarang = new DataGridView();
            ColumnCode = new DataGridViewTextBoxColumn();
            ColumnNamaBarang = new DataGridViewTextBoxColumn();
            ColumnExpiredData = new DataGridViewTextBoxColumn();
            ColumnJumlahBarang = new DataGridViewTextBoxColumn();
            ColumnSatuan = new DataGridViewTextBoxColumn();
            ColumnHargaSatuan = new DataGridViewTextBoxColumn();
            tbNamaBarang = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label9 = new Label();
            tbKodeBarang = new TextBox();
            label10 = new Label();
            dtpExpiredData = new DateTimePicker();
            cmbSatuan = new ComboBox();
            numJumlahBarang = new NumericUpDown();
            numHargaSatuan = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)dgvBarang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numJumlahBarang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHargaSatuan).BeginInit();
            SuspendLayout();
            // 
            // lblTime
            // 
            lblTime.Font = new Font("Microsoft Sans Serif", 10F);
            lblTime.ForeColor = Color.FromArgb(65, 125, 155);
            lblTime.Location = new Point(723, 45);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(78, 20);
            lblTime.TabIndex = 13;
            lblTime.Text = "00:00";
            lblTime.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDate
            // 
            lblDate.Font = new Font("Microsoft Sans Serif", 10F);
            lblDate.ForeColor = Color.FromArgb(65, 125, 155);
            lblDate.Location = new Point(564, 15);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(237, 20);
            lblDate.TabIndex = 12;
            lblDate.Text = "Hari, Tanggal, Tahun";
            lblDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10F);
            label2.ForeColor = Color.DarkGray;
            label2.Location = new Point(19, 14);
            label2.Name = "label2";
            label2.Size = new Size(173, 20);
            label2.TabIndex = 11;
            label2.Text = "Halaman / Dashboard";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(65, 125, 155);
            label1.Location = new Point(17, 34);
            label1.Name = "label1";
            label1.Size = new Size(254, 31);
            label1.TabIndex = 10;
            label1.Text = "KELOLA BARANG";
            // 
            // timer
            // 
            timer.Enabled = true;
            timer.Interval = 1000;
            timer.Tick += timer_Tick;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnDelete.BackColor = Color.LightCoral;
            btnDelete.FlatAppearance.BorderColor = Color.IndianRed;
            btnDelete.FlatAppearance.BorderSize = 4;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnDelete.ForeColor = SystemColors.ButtonFace;
            btnDelete.ImageAlign = ContentAlignment.MiddleLeft;
            btnDelete.Location = new Point(621, 250);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(177, 59);
            btnDelete.TabIndex = 42;
            btnDelete.Text = "Delete";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnUpdate.BackColor = Color.FromArgb(243, 156, 18);
            btnUpdate.FlatAppearance.BorderColor = Color.DarkGoldenrod;
            btnUpdate.FlatAppearance.BorderSize = 4;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnUpdate.ForeColor = SystemColors.ButtonFace;
            btnUpdate.ImageAlign = ContentAlignment.MiddleLeft;
            btnUpdate.Location = new Point(621, 172);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(177, 59);
            btnUpdate.TabIndex = 41;
            btnUpdate.Text = "Edit";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAdd.BackColor = Color.MediumSeaGreen;
            btnAdd.FlatAppearance.BorderColor = Color.SeaGreen;
            btnAdd.FlatAppearance.BorderSize = 4;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            btnAdd.ForeColor = SystemColors.ButtonFace;
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(621, 97);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(177, 59);
            btnAdd.TabIndex = 40;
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
            label6.Location = new Point(322, 96);
            label6.Name = "label6";
            label6.Size = new Size(75, 25);
            label6.TabIndex = 34;
            label6.Text = "Satuan";
            // 
            // dgvBarang
            // 
            dgvBarang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBarang.Columns.AddRange(new DataGridViewColumn[] { ColumnCode, ColumnNamaBarang, ColumnExpiredData, ColumnJumlahBarang, ColumnSatuan, ColumnHargaSatuan });
            dgvBarang.Location = new Point(18, 336);
            dgvBarang.Name = "dgvBarang";
            dgvBarang.RowHeadersWidth = 51;
            dgvBarang.Size = new Size(782, 239);
            dgvBarang.TabIndex = 33;
            dgvBarang.CellClick += dgvBarang_CellClick;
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
            // tbNamaBarang
            // 
            tbNamaBarang.Location = new Point(18, 281);
            tbNamaBarang.Name = "tbNamaBarang";
            tbNamaBarang.Size = new Size(247, 27);
            tbNamaBarang.TabIndex = 32;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(18, 250);
            label5.Name = "label5";
            label5.Size = new Size(132, 25);
            label5.TabIndex = 31;
            label5.Text = "Nama Barang";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(18, 175);
            label4.Name = "label4";
            label4.Size = new Size(144, 25);
            label4.TabIndex = 29;
            label4.Text = "Jumlah Barang";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(18, 97);
            label3.Name = "label3";
            label3.Size = new Size(127, 25);
            label3.TabIndex = 27;
            label3.Text = "Kode Barang";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 12F);
            label9.ForeColor = Color.DimGray;
            label9.Location = new Point(322, 174);
            label9.Name = "label9";
            label9.Size = new Size(124, 25);
            label9.TabIndex = 45;
            label9.Text = "Expired Data";
            // 
            // tbKodeBarang
            // 
            tbKodeBarang.Location = new Point(19, 129);
            tbKodeBarang.Name = "tbKodeBarang";
            tbKodeBarang.Size = new Size(246, 27);
            tbKodeBarang.TabIndex = 48;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F);
            label10.ForeColor = Color.DimGray;
            label10.Location = new Point(322, 249);
            label10.Name = "label10";
            label10.Size = new Size(133, 25);
            label10.TabIndex = 47;
            label10.Text = "Harga Satuan";
            // 
            // dtpExpiredData
            // 
            dtpExpiredData.Location = new Point(322, 205);
            dtpExpiredData.Name = "dtpExpiredData";
            dtpExpiredData.Size = new Size(246, 27);
            dtpExpiredData.TabIndex = 49;
            // 
            // cmbSatuan
            // 
            cmbSatuan.FormattingEnabled = true;
            cmbSatuan.Location = new Point(322, 126);
            cmbSatuan.Name = "cmbSatuan";
            cmbSatuan.Size = new Size(246, 28);
            cmbSatuan.TabIndex = 28;
            // 
            // numJumlahBarang
            // 
            numJumlahBarang.Location = new Point(19, 208);
            numJumlahBarang.Name = "numJumlahBarang";
            numJumlahBarang.Size = new Size(246, 27);
            numJumlahBarang.TabIndex = 50;
            // 
            // numHargaSatuan
            // 
            numHargaSatuan.Location = new Point(322, 282);
            numHargaSatuan.Name = "numHargaSatuan";
            numHargaSatuan.Size = new Size(246, 27);
            numHargaSatuan.TabIndex = 51;
            // 
            // UcKelolaBarang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(numHargaSatuan);
            Controls.Add(numJumlahBarang);
            Controls.Add(dtpExpiredData);
            Controls.Add(tbKodeBarang);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(label6);
            Controls.Add(dgvBarang);
            Controls.Add(tbNamaBarang);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cmbSatuan);
            Controls.Add(label3);
            Controls.Add(lblTime);
            Controls.Add(lblDate);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UcKelolaBarang";
            Size = new Size(818, 594);
            ((System.ComponentModel.ISupportInitialize)dgvBarang).EndInit();
            ((System.ComponentModel.ISupportInitialize)numJumlahBarang).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHargaSatuan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTime;
        private Label lblDate;
        private Label label2;
        private Label label1;
        private System.Windows.Forms.Timer timer;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private Label label6;
        private DataGridView dgvBarang;
        private TextBox tbNamaBarang;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label9;
        private TextBox tbKodeBarang;
        private Label label10;
        private DateTimePicker dtpExpiredData;
        private ComboBox cmbSatuan;
        private NumericUpDown numJumlahBarang;
        private NumericUpDown numHargaSatuan;
        private DataGridViewTextBoxColumn ColumnCode;
        private DataGridViewTextBoxColumn ColumnNamaBarang;
        private DataGridViewTextBoxColumn ColumnExpiredData;
        private DataGridViewTextBoxColumn ColumnJumlahBarang;
        private DataGridViewTextBoxColumn ColumnSatuan;
        private DataGridViewTextBoxColumn ColumnHargaSatuan;
    }
}
