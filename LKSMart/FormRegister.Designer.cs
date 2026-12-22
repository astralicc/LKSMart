namespace LKSMart
{
    partial class FormRegister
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCancel = new Button();
            btnRegister = new Button();
            cbShowPassword = new CheckBox();
            label3 = new Label();
            tbPassword = new TextBox();
            label2 = new Label();
            label1 = new Label();
            tbUsername = new TextBox();
            label4 = new Label();
            cmbRole = new ComboBox();
            label5 = new Label();
            labelLogin = new Label();
            label6 = new Label();
            tbAddress = new TextBox();
            label7 = new Label();
            tbName = new TextBox();
            label8 = new Label();
            tbPhoneNum = new TextBox();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.LightCoral;
            btnCancel.FlatAppearance.BorderColor = Color.IndianRed;
            btnCancel.FlatAppearance.BorderSize = 4;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            btnCancel.ForeColor = SystemColors.ButtonFace;
            btnCancel.Location = new Point(219, 755);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(168, 55);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(85, 150, 185);
            btnRegister.FlatAppearance.BorderColor = Color.FromArgb(65, 125, 155);
            btnRegister.FlatAppearance.BorderSize = 4;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            btnRegister.ForeColor = SystemColors.ButtonFace;
            btnRegister.Location = new Point(41, 755);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(168, 55);
            btnRegister.TabIndex = 14;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // cbShowPassword
            // 
            cbShowPassword.AutoSize = true;
            cbShowPassword.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbShowPassword.Location = new Point(236, 707);
            cbShowPassword.Name = "cbShowPassword";
            cbShowPassword.Size = new Size(151, 24);
            cbShowPassword.TabIndex = 13;
            cbShowPassword.Text = "Show Password";
            cbShowPassword.UseVisualStyleBackColor = true;
            cbShowPassword.CheckedChanged += cbShowPassword_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(39, 625);
            label3.Name = "label3";
            label3.Size = new Size(142, 31);
            label3.TabIndex = 12;
            label3.Text = "Password";
            // 
            // tbPassword
            // 
            tbPassword.Location = new Point(39, 668);
            tbPassword.Name = "tbPassword";
            tbPassword.Size = new Size(346, 27);
            tbPassword.TabIndex = 11;
            tbPassword.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(41, 127);
            label2.Name = "label2";
            label2.Size = new Size(147, 31);
            label2.TabIndex = 10;
            label2.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(65, 125, 155);
            label1.Location = new Point(125, 39);
            label1.Name = "label1";
            label1.Size = new Size(176, 46);
            label1.TabIndex = 9;
            label1.Text = "Register";
            // 
            // tbUsername
            // 
            tbUsername.Location = new Point(41, 170);
            tbUsername.Name = "tbUsername";
            tbUsername.Size = new Size(346, 27);
            tbUsername.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(39, 214);
            label4.Name = "label4";
            label4.Size = new Size(74, 31);
            label4.TabIndex = 17;
            label4.Text = "Role";
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(41, 254);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(344, 28);
            cmbRole.TabIndex = 18;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(74, 842);
            label5.Name = "label5";
            label5.Size = new Size(203, 25);
            label5.TabIndex = 19;
            label5.Text = "Sudah memiliki akun?";
            // 
            // labelLogin
            // 
            labelLogin.AutoSize = true;
            labelLogin.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            labelLogin.ForeColor = Color.FromArgb(65, 125, 155);
            labelLogin.Location = new Point(272, 842);
            labelLogin.Name = "labelLogin";
            labelLogin.Size = new Size(65, 25);
            labelLogin.TabIndex = 20;
            labelLogin.Text = "Login";
            labelLogin.Click += labelLogin_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(41, 481);
            label6.Name = "label6";
            label6.Size = new Size(104, 31);
            label6.TabIndex = 22;
            label6.Text = "Alamat";
            // 
            // tbAddress
            // 
            tbAddress.Location = new Point(41, 524);
            tbAddress.Multiline = true;
            tbAddress.Name = "tbAddress";
            tbAddress.ScrollBars = ScrollBars.Horizontal;
            tbAddress.Size = new Size(346, 83);
            tbAddress.TabIndex = 21;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(41, 300);
            label7.Name = "label7";
            label7.Size = new Size(90, 31);
            label7.TabIndex = 24;
            label7.Text = "Nama";
            // 
            // tbName
            // 
            tbName.Location = new Point(41, 343);
            tbName.Name = "tbName";
            tbName.Size = new Size(346, 27);
            tbName.TabIndex = 23;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(41, 390);
            label8.Name = "label8";
            label8.Size = new Size(213, 31);
            label8.TabIndex = 26;
            label8.Text = "Nomor Telepon";
            // 
            // tbPhoneNum
            // 
            tbPhoneNum.Location = new Point(41, 433);
            tbPhoneNum.Name = "tbPhoneNum";
            tbPhoneNum.Size = new Size(346, 27);
            tbPhoneNum.TabIndex = 25;
            tbPhoneNum.KeyPress += tbPhoneNum_KeyPress;
            // 
            // FormRegister
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(427, 904);
            Controls.Add(label8);
            Controls.Add(tbPhoneNum);
            Controls.Add(label7);
            Controls.Add(tbName);
            Controls.Add(label6);
            Controls.Add(tbAddress);
            Controls.Add(labelLogin);
            Controls.Add(label5);
            Controls.Add(cmbRole);
            Controls.Add(label4);
            Controls.Add(btnCancel);
            Controls.Add(btnRegister);
            Controls.Add(cbShowPassword);
            Controls.Add(label3);
            Controls.Add(tbPassword);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tbUsername);
            Name = "FormRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormRegister";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnRegister;
        private CheckBox cbShowPassword;
        private Label label3;
        private TextBox tbPassword;
        private Label label2;
        private Label label1;
        private TextBox tbUsername;
        private Label label4;
        private ComboBox cmbRole;
        private Label label5;
        private Label labelLogin;
        private Label label6;
        private TextBox tbAddress;
        private Label label7;
        private TextBox tbName;
        private Label label8;
        private TextBox tbPhoneNum;
    }
}