namespace LKSMart
{
    partial class UcLogAktivitas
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
            label1 = new Label();
            label2 = new Label();
            lblDate = new Label();
            lblTime = new Label();
            label3 = new Label();
            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();
            label4 = new Label();
            btnFilter = new Button();
            label5 = new Label();
            dgvLog = new DataGridView();
            ColumnNum = new DataGridViewTextBoxColumn();
            ColumnUsername = new DataGridViewTextBoxColumn();
            ColumnTime = new DataGridViewTextBoxColumn();
            ColumnActivity = new DataGridViewTextBoxColumn();
            timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(65, 125, 155);
            label1.Location = new Point(15, 38);
            label1.Name = "label1";
            label1.Size = new Size(231, 31);
            label1.TabIndex = 2;
            label1.Text = "LOG AKTIVITAS";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10F);
            label2.ForeColor = Color.DarkGray;
            label2.Location = new Point(17, 18);
            label2.Name = "label2";
            label2.Size = new Size(173, 20);
            label2.TabIndex = 3;
            label2.Text = "Halaman / Dashboard";
            // 
            // lblDate
            // 
            lblDate.Font = new Font("Microsoft Sans Serif", 10F);
            lblDate.ForeColor = Color.FromArgb(65, 125, 155);
            lblDate.Location = new Point(562, 19);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(237, 20);
            lblDate.TabIndex = 4;
            lblDate.Text = "Hari, Tanggal, Tahun";
            lblDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTime
            // 
            lblTime.Font = new Font("Microsoft Sans Serif", 10F);
            lblTime.ForeColor = Color.FromArgb(65, 125, 155);
            lblTime.Location = new Point(721, 49);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(78, 20);
            lblTime.TabIndex = 5;
            lblTime.Text = "00:00";
            lblTime.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(17, 102);
            label3.Name = "label3";
            label3.Size = new Size(124, 25);
            label3.TabIndex = 6;
            label3.Text = "Dari Tanggal";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(17, 139);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(250, 27);
            dtpStartDate.TabIndex = 7;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(300, 139);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(250, 27);
            dtpEndDate.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(300, 102);
            label4.Name = "label4";
            label4.Size = new Size(156, 25);
            label4.TabIndex = 8;
            label4.Text = "Sampai Tanggal";
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.FromArgb(85, 150, 185);
            btnFilter.FlatAppearance.BorderColor = Color.FromArgb(65, 125, 155);
            btnFilter.FlatAppearance.BorderSize = 4;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnFilter.ForeColor = SystemColors.ButtonFace;
            btnFilter.Location = new Point(582, 113);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(124, 45);
            btnFilter.TabIndex = 10;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(15, 183);
            label5.Name = "label5";
            label5.Size = new Size(57, 29);
            label5.TabIndex = 11;
            label5.Text = "Log";
            // 
            // dgvLog
            // 
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLog.Columns.AddRange(new DataGridViewColumn[] { ColumnNum, ColumnUsername, ColumnTime, ColumnActivity });
            dgvLog.Location = new Point(17, 225);
            dgvLog.Name = "dgvLog";
            dgvLog.RowHeadersWidth = 51;
            dgvLog.Size = new Size(782, 342);
            dgvLog.TabIndex = 12;
            // 
            // ColumnNum
            // 
            ColumnNum.HeaderText = "Num";
            ColumnNum.MinimumWidth = 6;
            ColumnNum.Name = "ColumnNum";
            ColumnNum.Width = 125;
            // 
            // ColumnUsername
            // 
            ColumnUsername.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            ColumnUsername.HeaderText = "Username";
            ColumnUsername.MinimumWidth = 6;
            ColumnUsername.Name = "ColumnUsername";
            ColumnUsername.Width = 200;
            // 
            // ColumnTime
            // 
            ColumnTime.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnTime.HeaderText = "Waktu";
            ColumnTime.MinimumWidth = 6;
            ColumnTime.Name = "ColumnTime";
            // 
            // ColumnActivity
            // 
            ColumnActivity.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnActivity.HeaderText = "Aktivitas";
            ColumnActivity.MinimumWidth = 6;
            ColumnActivity.Name = "ColumnActivity";
            // 
            // timer
            // 
            timer.Enabled = true;
            timer.Interval = 1000;
            timer.Tick += timer_Tick;
            // 
            // UcLogAktivitas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvLog);
            Controls.Add(label5);
            Controls.Add(btnFilter);
            Controls.Add(dtpEndDate);
            Controls.Add(label4);
            Controls.Add(dtpStartDate);
            Controls.Add(label3);
            Controls.Add(lblTime);
            Controls.Add(lblDate);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UcLogAktivitas";
            Size = new Size(818, 594);
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblDate;
        private Label lblTime;
        private Label label3;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Label label4;
        private Button btnFilter;
        private Label label5;
        private DataGridView dgvLog;
        private DataGridViewTextBoxColumn ColumnNum;
        private DataGridViewTextBoxColumn ColumnUsername;
        private DataGridViewTextBoxColumn ColumnTime;
        private DataGridViewTextBoxColumn ColumnActivity;
        private System.Windows.Forms.Timer timer;
    }
}
