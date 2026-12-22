namespace LKSMart
{
    partial class UcKelolaUser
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
            cmbUserType = new ComboBox();
            label4 = new Label();
            tbName = new TextBox();
            tbPhone = new TextBox();
            label5 = new Label();
            dgvUser = new DataGridView();
            ColumnID = new DataGridViewTextBoxColumn();
            ColumnUserType = new DataGridViewTextBoxColumn();
            ColumnName = new DataGridViewTextBoxColumn();
            ColumnAddress = new DataGridViewTextBoxColumn();
            ColumnPhone = new DataGridViewTextBoxColumn();
            label6 = new Label();
            tbAddress = new TextBox();
            tbPassword = new TextBox();
            label7 = new Label();
            tbUsername = new TextBox();
            label8 = new Label();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            cbShowPassword = new CheckBox();
            timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dgvUser).BeginInit();
            SuspendLayout();
            // 
            // lblTime
            // 
            lblTime.Font = new Font("Microsoft Sans Serif", 10F);
            lblTime.ForeColor = Color.FromArgb(65, 125, 155);
            lblTime.Location = new Point(721, 49);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(78, 20);
            lblTime.TabIndex = 9;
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
            lblDate.TabIndex = 8;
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
            label2.TabIndex = 7;
            label2.Text = "Halaman / Dashboard";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(65, 125, 155);
            label1.Location = new Point(15, 38);
            label1.Name = "label1";
            label1.Size = new Size(213, 31);
            label1.TabIndex = 6;
            label1.Text = "KELOLA USER";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(19, 98);
            label3.Name = "label3";
            label3.Size = new Size(97, 25);
            label3.TabIndex = 10;
            label3.Text = "Tipe User";
            // 
            // cmbUserType
            // 
            cmbUserType.FormattingEnabled = true;
            cmbUserType.Location = new Point(19, 129);
            cmbUserType.Name = "cmbUserType";
            cmbUserType.Size = new Size(173, 28);
            cmbUserType.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(19, 176);
            label4.Name = "label4";
            label4.Size = new Size(64, 25);
            label4.TabIndex = 12;
            label4.Text = "Nama";
            // 
            // tbName
            // 
            tbName.Location = new Point(19, 206);
            tbName.Name = "tbName";
            tbName.Size = new Size(173, 27);
            tbName.TabIndex = 13;
            // 
            // tbPhone
            // 
            tbPhone.Location = new Point(19, 282);
            tbPhone.Name = "tbPhone";
            tbPhone.Size = new Size(173, 27);
            tbPhone.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(19, 251);
            label5.Name = "label5";
            label5.Size = new Size(84, 25);
            label5.TabIndex = 14;
            label5.Text = "Telepon";
            // 
            // dgvUser
            // 
            dgvUser.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUser.Columns.AddRange(new DataGridViewColumn[] { ColumnID, ColumnUserType, ColumnName, ColumnAddress, ColumnPhone });
            dgvUser.Location = new Point(19, 337);
            dgvUser.Name = "dgvUser";
            dgvUser.RowHeadersWidth = 51;
            dgvUser.Size = new Size(782, 239);
            dgvUser.TabIndex = 16;
            dgvUser.CellClick += dgvUser_CellClick;
            // 
            // ColumnID
            // 
            ColumnID.HeaderText = "ID";
            ColumnID.MinimumWidth = 6;
            ColumnID.Name = "ColumnID";
            ColumnID.Width = 125;
            // 
            // ColumnUserType
            // 
            ColumnUserType.HeaderText = "Tipe User";
            ColumnUserType.MinimumWidth = 6;
            ColumnUserType.Name = "ColumnUserType";
            ColumnUserType.Width = 125;
            // 
            // ColumnName
            // 
            ColumnName.HeaderText = "Nama";
            ColumnName.MinimumWidth = 6;
            ColumnName.Name = "ColumnName";
            ColumnName.Width = 125;
            // 
            // ColumnAddress
            // 
            ColumnAddress.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnAddress.HeaderText = "Alamat";
            ColumnAddress.MinimumWidth = 6;
            ColumnAddress.Name = "ColumnAddress";
            // 
            // ColumnPhone
            // 
            ColumnPhone.HeaderText = "Nomor Telepon";
            ColumnPhone.MinimumWidth = 6;
            ColumnPhone.Name = "ColumnPhone";
            ColumnPhone.Width = 125;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F);
            label6.ForeColor = Color.DimGray;
            label6.Location = new Point(224, 98);
            label6.Name = "label6";
            label6.Size = new Size(73, 25);
            label6.TabIndex = 17;
            label6.Text = "Alamat";
            // 
            // tbAddress
            // 
            tbAddress.Location = new Point(224, 129);
            tbAddress.Multiline = true;
            tbAddress.Name = "tbAddress";
            tbAddress.Size = new Size(263, 180);
            tbAddress.TabIndex = 18;
            // 
            // tbPassword
            // 
            tbPassword.Location = new Point(519, 204);
            tbPassword.Name = "tbPassword";
            tbPassword.Size = new Size(280, 27);
            tbPassword.TabIndex = 22;
            tbPassword.UseSystemPasswordChar = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F);
            label7.ForeColor = Color.DimGray;
            label7.Location = new Point(519, 173);
            label7.Name = "label7";
            label7.Size = new Size(98, 25);
            label7.TabIndex = 21;
            label7.Text = "Password";
            // 
            // tbUsername
            // 
            tbUsername.Location = new Point(519, 128);
            tbUsername.Name = "tbUsername";
            tbUsername.Size = new Size(280, 27);
            tbUsername.TabIndex = 20;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F);
            label8.ForeColor = Color.DimGray;
            label8.Location = new Point(519, 98);
            label8.Name = "label8";
            label8.Size = new Size(102, 25);
            label8.TabIndex = 19;
            label8.Text = "Username";
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAdd.BackColor = Color.MediumSeaGreen;
            btnAdd.FlatAppearance.BorderColor = Color.SeaGreen;
            btnAdd.FlatAppearance.BorderSize = 4;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnAdd.ForeColor = SystemColors.ButtonFace;
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(519, 251);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(61, 59);
            btnAdd.TabIndex = 23;
            btnAdd.Text = "✚";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnUpdate.BackColor = Color.FromArgb(243, 156, 18);
            btnUpdate.FlatAppearance.BorderColor = Color.DarkGoldenrod;
            btnUpdate.FlatAppearance.BorderSize = 4;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnUpdate.ForeColor = SystemColors.ButtonFace;
            btnUpdate.ImageAlign = ContentAlignment.MiddleLeft;
            btnUpdate.Location = new Point(587, 251);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(61, 59);
            btnUpdate.TabIndex = 24;
            btnUpdate.Text = "✎";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnDelete.BackColor = Color.LightCoral;
            btnDelete.FlatAppearance.BorderColor = Color.IndianRed;
            btnDelete.FlatAppearance.BorderSize = 4;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            btnDelete.ForeColor = SystemColors.ButtonFace;
            btnDelete.ImageAlign = ContentAlignment.MiddleLeft;
            btnDelete.Location = new Point(655, 251);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(144, 59);
            btnDelete.TabIndex = 25;
            btnDelete.Text = "Hapus";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // cbShowPassword
            // 
            cbShowPassword.AutoSize = true;
            cbShowPassword.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbShowPassword.Location = new Point(672, 176);
            cbShowPassword.Name = "cbShowPassword";
            cbShowPassword.Size = new Size(129, 21);
            cbShowPassword.TabIndex = 26;
            cbShowPassword.Text = "Show Password";
            cbShowPassword.UseVisualStyleBackColor = true;
            cbShowPassword.CheckedChanged += cbShowPassword_CheckedChanged;
            // 
            // timer
            // 
            timer.Enabled = true;
            timer.Interval = 1000;
            timer.Tick += timer_Tick;
            // 
            // UcKelolaUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cbShowPassword);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(tbPassword);
            Controls.Add(label7);
            Controls.Add(tbUsername);
            Controls.Add(label8);
            Controls.Add(tbAddress);
            Controls.Add(label6);
            Controls.Add(dgvUser);
            Controls.Add(tbPhone);
            Controls.Add(label5);
            Controls.Add(tbName);
            Controls.Add(label4);
            Controls.Add(cmbUserType);
            Controls.Add(label3);
            Controls.Add(lblTime);
            Controls.Add(lblDate);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UcKelolaUser";
            Size = new Size(818, 594);
            ((System.ComponentModel.ISupportInitialize)dgvUser).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTime;
        private Label lblDate;
        private Label label2;
        private Label label1;
        private Label label3;
        private ComboBox cmbUserType;
        private Label label4;
        private TextBox tbName;
        private TextBox tbPhone;
        private Label label5;
        private DataGridView dgvUser;
        private Label label6;
        private TextBox tbAddress;
        private TextBox tbPassword;
        private Label label7;
        private TextBox tbUsername;
        private Label label8;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private CheckBox cbShowPassword;
        private DataGridViewTextBoxColumn ColumnID;
        private DataGridViewTextBoxColumn ColumnUserType;
        private DataGridViewTextBoxColumn ColumnName;
        private DataGridViewTextBoxColumn ColumnAddress;
        private DataGridViewTextBoxColumn ColumnPhone;
        private System.Windows.Forms.Timer timer;
    }
}
