using LKSMart.Data;
using LKSMart.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LKSMart
{
    public partial class FormRegister : Form
    {
        public void LoadRole()
        {
            cmbRole.DataSource = new string[] { "Admin", "Kasir", "Gudang" };
            cmbRole.DisplayMember = "TipeUser";
            cmbRole.SelectedIndex = -1;
        }

        public FormRegister()
        {
            InitializeComponent();

            LoadRole();
        }

        private void labelLogin_Click(object sender, EventArgs e)
        {
            FormLogin formLogin = new FormLogin();
            this.Hide();
            formLogin.Show();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = tbUsername.Text;
            string name = tbName.Text;
            string address = tbAddress.Text;
            string password = tbPassword.Text;
            string phoneNumber = tbPhoneNum.Text;
            string role = cmbRole.SelectedItem?.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || cmbRole.SelectedIndex == -1 || string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Isi semua data.",
                    "Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            using (var dbContext = new LKSMartDBContext())
            {
                bool isExists = dbContext.TblUsers.Any(u => u.Username == username);

                if (isExists)
                {
                    MessageBox.Show(
                        "Username tersebut sudah digunakan.",
                        "Gagal",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }

                var newUser = new TblUser
                {
                    Username = username,
                    Password = password,
                    TipeUser = role,
                    Nama = name,
                    Alamat = address,
                    Telepon = phoneNumber
                };

                dbContext.Add(newUser);
                dbContext.SaveChanges();

                MessageBox.Show(
                    "Registrasi berhasil! Silahkan login",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Hide();
                FormLogin formLogin = new FormLogin();
                formLogin.Show();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbUsername.Text) && string.IsNullOrEmpty(tbPassword.Text) && cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Tidak ada input yang perlu dibatalkan.",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            var confirmResult = MessageBox.Show(
                "Apakah Anda yakin ingin membatalkan login ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Exit early if the user clicks No
            if (confirmResult != DialogResult.Yes) return;

            tbUsername.Clear();
            tbPassword.Clear();
            tbUsername.Focus();

            MessageBox.Show(
                "Login berhasil dibatalkan.",
                "Informasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void tbPhoneNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Block the character
            }
        }

        private void cbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (cbShowPassword.Checked)
            {
                tbPassword.UseSystemPasswordChar = false;
            }
            else
            {
                tbPassword.UseSystemPasswordChar = true;
            }
        }
    }
}
