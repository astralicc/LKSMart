using LKSMart.Data;

namespace LKSMart
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = tbUsername.Text;
            string password = tbPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter both username and password.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            using (var dbContext = new LKSMartDBContext())
            {
                var user = dbContext.TblUsers.FirstOrDefault(user => user.Username == username && user.Password == password);

                if (user != null)
                {
                    MessageBox.Show(
                        "Login successful! Welcome, " + user.Username + ".",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.Hide();

                    if (user.TipeUser == "Admin")
                    {
                        MainFormAdmin mainFormAdmin = new MainFormAdmin();
                        mainFormAdmin.Show();
                    }
                    else if (user.TipeUser == "Gudang")
                    {
                        MainFormGudang mainFormGudang = new MainFormGudang();
                        mainFormGudang.Show();
                    }
                    else if (user.TipeUser == "Kasir")
                    {
                        MainFormKasir mainFormKasir = new MainFormKasir();
                        mainFormKasir.Show();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Unknown user type. Please contact the administrator.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
                else
                {
                    MessageBox.Show(
                        "Invalid credentials. Please try again.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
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

        private void labelRegister_Click(object sender, EventArgs e)
        {
            FormRegister formRegister = new FormRegister();
            this.Hide();
            formRegister.Show();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbUsername.Text) && string.IsNullOrEmpty(tbPassword.Text))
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
    }
}
