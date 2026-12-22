namespace LKSMart
{
    partial class FormLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tbUsername = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tbPassword = new TextBox();
            cbShowPassword = new CheckBox();
            btnLogin = new Button();
            btnCancel = new Button();
            labelRegister = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // tbUsername
            // 
            tbUsername.Location = new Point(42, 164);
            tbUsername.Name = "tbUsername";
            tbUsername.Size = new Size(346, 27);
            tbUsername.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(65, 125, 155);
            label1.Location = new Point(150, 29);
            label1.Name = "label1";
            label1.Size = new Size(123, 46);
            label1.TabIndex = 1;
            label1.Text = "Login";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(42, 121);
            label2.Name = "label2";
            label2.Size = new Size(147, 31);
            label2.TabIndex = 2;
            label2.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(40, 229);
            label3.Name = "label3";
            label3.Size = new Size(142, 31);
            label3.TabIndex = 4;
            label3.Text = "Password";
            // 
            // tbPassword
            // 
            tbPassword.Location = new Point(40, 272);
            tbPassword.Name = "tbPassword";
            tbPassword.Size = new Size(346, 27);
            tbPassword.TabIndex = 3;
            tbPassword.UseSystemPasswordChar = true;
            // 
            // cbShowPassword
            // 
            cbShowPassword.AutoSize = true;
            cbShowPassword.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbShowPassword.Location = new Point(237, 311);
            cbShowPassword.Name = "cbShowPassword";
            cbShowPassword.Size = new Size(151, 24);
            cbShowPassword.TabIndex = 5;
            cbShowPassword.Text = "Show Password";
            cbShowPassword.UseVisualStyleBackColor = true;
            cbShowPassword.CheckedChanged += cbShowPassword_CheckedChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(85, 150, 185);
            btnLogin.FlatAppearance.BorderColor = Color.FromArgb(65, 125, 155);
            btnLogin.FlatAppearance.BorderSize = 4;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            btnLogin.ForeColor = SystemColors.ButtonFace;
            btnLogin.Location = new Point(42, 365);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(168, 55);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.LightCoral;
            btnCancel.FlatAppearance.BorderColor = Color.IndianRed;
            btnCancel.FlatAppearance.BorderSize = 4;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            btnCancel.ForeColor = SystemColors.ButtonFace;
            btnCancel.Location = new Point(220, 365);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(168, 55);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Batal";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // labelRegister
            // 
            labelRegister.AutoSize = true;
            labelRegister.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            labelRegister.ForeColor = Color.FromArgb(65, 125, 155);
            labelRegister.Location = new Point(264, 454);
            labelRegister.Name = "labelRegister";
            labelRegister.Size = new Size(91, 25);
            labelRegister.TabIndex = 22;
            labelRegister.Text = "Register";
            labelRegister.Click += labelRegister_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(68, 454);
            label5.Name = "label5";
            label5.Size = new Size(200, 25);
            label5.TabIndex = 21;
            label5.Text = "Belum memiliki akun?";
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(427, 516);
            Controls.Add(labelRegister);
            Controls.Add(label5);
            Controls.Add(btnCancel);
            Controls.Add(btnLogin);
            Controls.Add(cbShowPassword);
            Controls.Add(label3);
            Controls.Add(tbPassword);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tbUsername);
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbUsername;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tbPassword;
        private CheckBox cbShowPassword;
        private Button btnLogin;
        private Button btnCancel;
        private Label labelRegister;
        private Label label5;
    }
}
