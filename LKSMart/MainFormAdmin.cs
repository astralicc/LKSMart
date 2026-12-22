using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LKSMart
{
    public partial class MainFormAdmin : Form
    {
        private UserControl _currentView;
        private Button _currentActiveButton;

        public void NavigateTo(UserControl newView, Button activeButton)
        {
            panelContent.SuspendLayout();

            try
            {
                if (_currentView != null)
                {
                    panelContent.Controls.Remove(_currentView);
                    _currentView.Dispose();
                }

                _currentView = newView;
                _currentView.Dock = DockStyle.Fill;
                panelContent.Controls.Add(newView);

                if (activeButton != null)
                {
                    if (_currentActiveButton != null)
                    {
                        _currentActiveButton.BackColor = Color.FromArgb(85, 150, 185);
                        _currentActiveButton.ForeColor = Color.WhiteSmoke;
                        _currentActiveButton.FlatAppearance.BorderColor = Color.FromArgb(95, 160, 195);
                    }

                    activeButton.BackColor = Color.FromArgb(45, 165, 210);
                    activeButton.ForeColor = Color.WhiteSmoke;
                    activeButton.FlatAppearance.BorderColor = Color.FromArgb(55, 180, 225);

                    _currentActiveButton = activeButton;
                }
            } finally
            {
                panelContent.ResumeLayout();
            }
        }

        public MainFormAdmin()
        {
            InitializeComponent();

            NavigateTo(new UcKelolaUser(), btnKelolaUser);
        }


        private void btnKelolaLaporan_Click(object sender, EventArgs e)
        {
            NavigateTo(new UcKelolaLaporan(), btnKelolaLaporan);
        }

        private void btnLogAktivitas_Click(object sender, EventArgs e)
        {
            NavigateTo(new UcLogAktivitas(), btnLogAktivitas);
        }

        private void btnKelolaUser_Click(object sender, EventArgs e)
        {
            NavigateTo(new UcKelolaUser(), btnKelolaUser);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();

            FormLogin loginForm = new FormLogin();
            loginForm.Show();
        }
    }
}
