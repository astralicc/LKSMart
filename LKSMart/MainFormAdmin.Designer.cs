namespace LKSMart
{
    partial class MainFormAdmin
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
            panel1 = new Panel();
            label2 = new Label();
            btnLogout = new Button();
            btnLogAktivitas = new Button();
            btnKelolaLaporan = new Button();
            btnKelolaUser = new Button();
            panelContent = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(65, 125, 155);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnLogAktivitas);
            panel1.Controls.Add(btnKelolaLaporan);
            panel1.Controls.Add(btnKelolaUser);
            panel1.Location = new Point(0, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(261, 594);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 22F, FontStyle.Bold);
            label2.ForeColor = Color.WhiteSmoke;
            label2.Location = new Point(64, 78);
            label2.Name = "label2";
            label2.Size = new Size(128, 42);
            label2.TabIndex = 3;
            label2.Text = "Admin";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(230, 110, 110);
            btnLogout.FlatAppearance.BorderColor = Color.IndianRed;
            btnLogout.FlatAppearance.BorderSize = 4;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            btnLogout.ForeColor = Color.WhiteSmoke;
            btnLogout.Location = new Point(44, 459);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(168, 55);
            btnLogout.TabIndex = 10;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnLogAktivitas
            // 
            btnLogAktivitas.BackColor = Color.FromArgb(85, 150, 185);
            btnLogAktivitas.FlatAppearance.BorderColor = Color.FromArgb(95, 160, 195);
            btnLogAktivitas.FlatAppearance.BorderSize = 4;
            btnLogAktivitas.FlatStyle = FlatStyle.Flat;
            btnLogAktivitas.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            btnLogAktivitas.ForeColor = Color.WhiteSmoke;
            btnLogAktivitas.Location = new Point(26, 353);
            btnLogAktivitas.Name = "btnLogAktivitas";
            btnLogAktivitas.Size = new Size(207, 55);
            btnLogAktivitas.TabIndex = 9;
            btnLogAktivitas.Text = "Log Aktivitas";
            btnLogAktivitas.UseVisualStyleBackColor = false;
            btnLogAktivitas.Click += btnLogAktivitas_Click;
            // 
            // btnKelolaLaporan
            // 
            btnKelolaLaporan.BackColor = Color.FromArgb(85, 150, 185);
            btnKelolaLaporan.FlatAppearance.BorderColor = Color.FromArgb(95, 160, 195);
            btnKelolaLaporan.FlatAppearance.BorderSize = 4;
            btnKelolaLaporan.FlatStyle = FlatStyle.Flat;
            btnKelolaLaporan.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            btnKelolaLaporan.ForeColor = Color.WhiteSmoke;
            btnKelolaLaporan.Location = new Point(26, 274);
            btnKelolaLaporan.Name = "btnKelolaLaporan";
            btnKelolaLaporan.Size = new Size(207, 55);
            btnKelolaLaporan.TabIndex = 8;
            btnKelolaLaporan.Text = "Kelola Laporan";
            btnKelolaLaporan.UseVisualStyleBackColor = false;
            btnKelolaLaporan.Click += btnKelolaLaporan_Click;
            // 
            // btnKelolaUser
            // 
            btnKelolaUser.BackColor = Color.FromArgb(85, 150, 185);
            btnKelolaUser.FlatAppearance.BorderColor = Color.FromArgb(95, 160, 195);
            btnKelolaUser.FlatAppearance.BorderSize = 4;
            btnKelolaUser.FlatStyle = FlatStyle.Flat;
            btnKelolaUser.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            btnKelolaUser.ForeColor = Color.WhiteSmoke;
            btnKelolaUser.Location = new Point(26, 196);
            btnKelolaUser.Name = "btnKelolaUser";
            btnKelolaUser.Size = new Size(207, 55);
            btnKelolaUser.TabIndex = 7;
            btnKelolaUser.Text = "Kelola User";
            btnKelolaUser.UseVisualStyleBackColor = false;
            btnKelolaUser.Click += btnKelolaUser_Click;
            // 
            // panelContent
            // 
            panelContent.Location = new Point(258, -1);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(818, 594);
            panelContent.TabIndex = 1;
            // 
            // MainFormAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1077, 592);
            Controls.Add(panelContent);
            Controls.Add(panel1);
            Name = "MainFormAdmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnKelolaLaporan;
        private Button btnKelolaUser;
        private Button btnLogAktivitas;
        private Button btnLogout;
        private Panel panelContent;
        private Label label2;
    }
}