using System;
using System.Windows.Forms;

namespace AplikasiPerpustakaan
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (UserFormLogin())
            {
                FormUtama formUtama = new FormUtama(this);
                formUtama.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Username atau Password salah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
        }

        public void ResetFormLogin()
        {
            txtUsername.Clear();
            txtPassword.Clear();
        }

        public bool UserFormLogin()
        {
            bool loginFakhrul = txtUsername.Text == "fakhrul" && txtPassword.Text == "090407";
            bool loginUser = txtUsername.Text == "user" && txtPassword.Text == "user";

            return loginFakhrul || loginUser;
        }
    }
}
