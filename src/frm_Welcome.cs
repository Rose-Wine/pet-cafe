using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Pet_Cafe
{
    public partial class frm_Welcome : Form
    {
        private readonly string login = Path.Combine(Program.DataDirectory, "login.dat");

        public frm_Welcome()
        {
            InitializeComponent();
            AcceptButton = btnView;
            btnView.Text = "Submit";
        }

        private static byte[] Derive(string password, byte[] salt)
        {
            using (var key = new Rfc2898DeriveBytes(password, salt, 600000, HashAlgorithmName.SHA256))
                return key.GetBytes(32);
        }

        private bool CheckLogin()
        {
            if (!Program.Installed) return txtPassword.Text == "demo";
            var saved = File.ReadAllBytes(login);
            return saved.Length == 48 && Derive(txtPassword.Text, saved.Take(16).ToArray()).SequenceEqual(saved.Skip(16));
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                if (CheckLogin())
                {
                    txtPassword.Clear();
                    using (var main = new frm_Main_Menu()) main.ShowDialog();
                    Close();
                    return;
                }
                MessageBox.Show("Invalid password.");
            }
            catch (IOException ex) { MessageBox.Show(ex.Message); }
            txtPassword.SelectAll();
            txtPassword.Focus();
        }

        private void button1_Click(object sender, EventArgs e) { Close(); }

        private void frm_Welcome_Load(object sender, EventArgs e)
        {
            if (Program.Installed && !File.Exists(login))
            {
                MessageBox.Show("No local password was found. Run Pet Café Setup to create one.");
                Close();
            }
        }
    }
}
