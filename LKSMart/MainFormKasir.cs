using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LKSMart
{
    public partial class MainFormKasir : Form
    {
        private UserControl _currentView;

        public void NavigateTo(UserControl newView)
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
            }
            finally
            {
                panelContent.ResumeLayout();
            }
        }

        public MainFormKasir()
        {
            InitializeComponent();

            NavigateTo(new UcKelolaTransaksi());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();

            FormLogin loginForm = new FormLogin();
            loginForm.Show();
        }
    }
}
