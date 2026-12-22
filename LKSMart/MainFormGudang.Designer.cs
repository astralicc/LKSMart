namespace LKSMart
{
    partial class MainFormGudang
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
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            btnLogout = new Button();
            panelContent = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(65, 125, 155);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnLogout);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(261, 594);
            panel1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 22F, FontStyle.Bold);
            label3.ForeColor = Color.WhiteSmoke;
            label3.Location = new Point(58, 287);
            label3.Name = "label3";
            label3.Size = new Size(145, 42);
            label3.TabIndex = 12;
            label3.Text = "Barang";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 22F, FontStyle.Bold);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(66, 245);
            label1.Name = "label1";
            label1.Size = new Size(128, 42);
            label1.TabIndex = 11;
            label1.Text = "Kelola";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 22F, FontStyle.Bold);
            label2.ForeColor = Color.WhiteSmoke;
            label2.Location = new Point(51, 78);
            label2.Name = "label2";
            label2.Size = new Size(158, 42);
            label2.TabIndex = 3;
            label2.Text = "Gudang";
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
            // panelContent
            // 
            panelContent.Location = new Point(259, 0);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(819, 594);
            panelContent.TabIndex = 2;
            // 
            // MainFormGudang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1077, 592);
            Controls.Add(panelContent);
            Controls.Add(panel1);
            Name = "MainFormGudang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainFormGudang";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label3;
        private Label label1;
        private Label label2;
        private Button btnLogout;
        private Panel panelContent;
    }
}