using LKSMart.Data;
using LKSMart.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace LKSMart
{
    public partial class UcKelolaUser : UserControl
    {
        private int? _selectedUserId = null;

        public void LoadDataUser()
        {
            using (var dbContext = new LKSMartDBContext())
            {
                //var data = dbContext.TblUsers
                //    .Select(user => new
                //    {
                //        IdUser = user.IdUser,
                //        TipeUser = user.TipeUser,
                //        Nama = user.Nama,
                //        Alamat = user.Alamat,
                //        Telepon = user.Telepon,
                //        Username = user.Username,
                //    })
                //    .ToList();

                dgvUser.DataSource = dbContext.TblUsers.ToList();
            }
        }

        public void ClearData()
        {
            _selectedUserId = null;

            cmbUserType.SelectedIndex = 0;
            tbName.Clear();
            tbPhone.Clear();
            tbAddress.Clear();
            tbUsername.Clear();
            tbPassword.Clear();
        }

        public UcKelolaUser()
        {
            InitializeComponent();

            dgvUser.AutoGenerateColumns = false;

            dgvUser.Columns["ColumnID"]!.DataPropertyName = "IdUser";
            dgvUser.Columns["ColumnUserType"]!.DataPropertyName = "TipeUser";
            dgvUser.Columns["ColumnName"]!.DataPropertyName = "Nama";
            dgvUser.Columns["ColumnAddress"]!.DataPropertyName = "Alamat";
            dgvUser.Columns["ColumnPhone"]!.DataPropertyName = "Telepon";

            LoadDataUserType();

            LoadDataUser();
        }

        public void LoadDate()
        {
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

        public void LoadTime()
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        public void LoadDataUserType()
        {
            cmbUserType.Items.Clear();
            cmbUserType.Items.Add("Admin");
            cmbUserType.Items.Add("Gudang");
            cmbUserType.Items.Add("Kasir");

            if (cmbUserType.Items.Count > 0)
            {
                cmbUserType.SelectedIndex = 0;
            }
        }

        private void cbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            tbPassword.UseSystemPasswordChar = !cbShowPassword.Checked;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // VALIDATION
            if (cmbUserType.SelectedItem == null)
            {
                MessageBox.Show("Pilih tipe user!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Nama tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (string.IsNullOrWhiteSpace(tbPhone.Text))
            {
                MessageBox.Show("Nomor telepon tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (!Regex.IsMatch(tbPhone.Text, "^[0-9]+$"))
            {
                MessageBox.Show("Nomor telepon hanya boleh berisi angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (string.IsNullOrWhiteSpace(tbAddress.Text))
            {
                MessageBox.Show("Alamat tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (string.IsNullOrWhiteSpace(tbUsername.Text))
            {
                MessageBox.Show("Username tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (string.IsNullOrWhiteSpace(tbPassword.Text))
            {
                MessageBox.Show("Password tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                using (var dbContext = new LKSMartDBContext())
                {
                    var newUser = new TblUser
                    {
                        TipeUser = cmbUserType.Text,
                        Nama = tbName.Text,
                        Telepon = tbPhone.Text,
                        Alamat = tbAddress.Text,
                        Username = tbUsername.Text,
                        Password = tbPassword.Text
                    };

                    dbContext.TblUsers.Add(newUser);
                    dbContext.SaveChanges();
                }

                MessageBox.Show("Data user berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearData();
                LoadDataUser();
            }
        }

        private void dgvUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dgvUser.Rows[e.RowIndex];

                // Take the data with DataBoundItem and cast it to TblUser
                if (selectedRow.DataBoundItem is TblUser user)
                {
                    // 1. Save the ID to the _selectedUserId variable for later use (update or delete)
                    _selectedUserId = user.IdUser;

                    // 2. Load the selected user data to the UI controls for editing
                    cmbUserType.Text = user.TipeUser;
                    tbName.Text = user.Nama;
                    tbPhone.Text = user.Telepon;
                    tbAddress.Text = user.Alamat;
                    tbUsername.Text = user.Username;
                    tbPassword.Text = user.Password;
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (var dbContext = new LKSMartDBContext())
            {
                var existingUser = dbContext.TblUsers.Find(_selectedUserId);

                if (existingUser != null)
                {
                    existingUser.TipeUser = cmbUserType.Text;
                    existingUser.Nama = tbName.Text;
                    existingUser.Telepon = tbPhone.Text;
                    existingUser.Alamat = tbAddress.Text;
                    existingUser.Username = tbUsername.Text;
                    existingUser.Password = tbPassword.Text;

                    dbContext.SaveChanges();

                    MessageBox.Show("Data user berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearData();
                    LoadDataUser();
                }
                else
                {
                    MessageBox.Show("Pilih data user yang ingin diperbarui.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == null)
            {
                MessageBox.Show(
                    "Pilih data user yang ingin dihapus terlebih dahulu.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            var confirmResult = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus data user ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmResult == DialogResult.Yes)
            {
                using (var dbContext = new LKSMartDBContext())
                {
                    var selectedUser = dbContext.TblUsers.Find(_selectedUserId);

                    if (selectedUser != null)
                    {
                        dbContext.TblUsers.Remove(selectedUser);
                        dbContext.SaveChanges();

                        MessageBox.Show(
                            "Data user berhasil dihapus.",
                            "Informasi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        ClearData();
                        LoadDataUser();
                    }
                }
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            LoadDate();
            LoadTime();
        }
    }
}