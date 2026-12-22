namespace LKSMart
{
    partial class UcKelolaLaporan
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
            label3 = new Label();
            btnFilter = new Button();
            dtpStartDate = new DateTimePicker();
            label4 = new Label();
            dtpEndDate = new DateTimePicker();
            label5 = new Label();
            dgvLog = new DataGridView();
            ColumnNo = new DataGridViewTextBoxColumn();
            ColumnTransDate = new DataGridViewTextBoxColumn();
            ColumnTotalTrans = new DataGridViewTextBoxColumn();
            ColumnCashierName = new DataGridViewTextBoxColumn();
            ColumnCustomerName = new DataGridViewTextBoxColumn();
            timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            SuspendLayout();
            // 
            // lblTime
            // 
            lblTime.Font = new Font("Microsoft Sans Serif", 10F);
            lblTime.ForeColor = Color.FromArgb(65, 125, 155);
            lblTime.Location = new Point(721, 49);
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
            lblDate.Location = new Point(562, 19);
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
            label2.Location = new Point(17, 18);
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
            label1.Location = new Point(15, 38);
            label1.Name = "label1";
            label1.Size = new Size(329, 31);
            label1.TabIndex = 10;
            label1.Text = "LAPORAN PENJUALAN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(17, 125);
            label3.Name = "label3";
            label3.Size = new Size(223, 31);
            label3.TabIndex = 14;
            label3.Text = "Tabel Transaksi";
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.FromArgb(85, 150, 185);
            btnFilter.FlatAppearance.BorderColor = Color.FromArgb(65, 125, 155);
            btnFilter.FlatAppearance.BorderSize = 4;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnFilter.ForeColor = SystemColors.ButtonFace;
            btnFilter.Location = new Point(712, 120);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(79, 45);
            btnFilter.TabIndex = 19;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(252, 144);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(217, 27);
            dtpStartDate.TabIndex = 18;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(477, 107);
            label4.Name = "label4";
            label4.Size = new Size(156, 25);
            label4.TabIndex = 17;
            label4.Text = "Sampai Tanggal";
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(481, 144);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(217, 27);
            dtpEndDate.TabIndex = 16;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(247, 107);
            label5.Name = "label5";
            label5.Size = new Size(124, 25);
            label5.TabIndex = 15;
            label5.Text = "Dari Tanggal";
            // 
            // dgvLog
            // 
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLog.Columns.AddRange(new DataGridViewColumn[] { ColumnNo, ColumnTransDate, ColumnTotalTrans, ColumnCashierName, ColumnCustomerName });
            dgvLog.Location = new Point(17, 191);
            dgvLog.Name = "dgvLog";
            dgvLog.RowHeadersWidth = 51;
            dgvLog.Size = new Size(782, 378);
            dgvLog.TabIndex = 20;
            // 
            // ColumnNo
            // 
            ColumnNo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnNo.HeaderText = "No. Transaksi";
            ColumnNo.MinimumWidth = 6;
            ColumnNo.Name = "ColumnNo";
            // 
            // ColumnTransDate
            // 
            ColumnTransDate.HeaderText = "Tanggal Transaksi";
            ColumnTransDate.MinimumWidth = 6;
            ColumnTransDate.Name = "ColumnTransDate";
            ColumnTransDate.Width = 125;
            // 
            // ColumnTotalTrans
            // 
            ColumnTotalTrans.HeaderText = "Total Transaksi";
            ColumnTotalTrans.MinimumWidth = 6;
            ColumnTotalTrans.Name = "ColumnTotalTrans";
            ColumnTotalTrans.Width = 125;
            // 
            // ColumnCashierName
            // 
            ColumnCashierName.HeaderText = "Nama Kasir";
            ColumnCashierName.MinimumWidth = 6;
            ColumnCashierName.Name = "ColumnCashierName";
            ColumnCashierName.Width = 125;
            // 
            // ColumnCustomerName
            // 
            ColumnCustomerName.HeaderText = "Nama Pelanggan";
            ColumnCustomerName.MinimumWidth = 6;
            ColumnCustomerName.Name = "ColumnCustomerName";
            ColumnCustomerName.Width = 125;
            // 
            // timer
            // 
            timer.Enabled = true;
            timer.Interval = 1000;
            timer.Tick += timer_Tick;
            // 
            // UcKelolaLaporan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvLog);
            Controls.Add(btnFilter);
            Controls.Add(dtpStartDate);
            Controls.Add(label4);
            Controls.Add(dtpEndDate);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(lblTime);
            Controls.Add(lblDate);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UcKelolaLaporan";
            Size = new Size(818, 594);
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTime;
        private Label lblDate;
        private Label label2;
        private Label label1;
        private Label label3;
        private Button btnFilter;
        private DateTimePicker dtpStartDate;
        private Label label4;
        private DateTimePicker dtpEndDate;
        private Label label5;
        private DataGridView dgvLog;
        private DataGridViewTextBoxColumn ColumnNo;
        private DataGridViewTextBoxColumn ColumnTransDate;
        private DataGridViewTextBoxColumn ColumnTotalTrans;
        private DataGridViewTextBoxColumn ColumnCashierName;
        private DataGridViewTextBoxColumn ColumnCustomerName;
        private System.Windows.Forms.Timer timer;
    }
}
