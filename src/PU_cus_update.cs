using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace Pet_Cafe
{
    public partial class PU_cus_update : Form
    {
        public PU_cus_update()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            int id = int.Parse(cboID.SelectedItem.ToString());
            string name = txtName.Text;
            string phone = txtPhone.Text;
            string email = txtEmail.Text;

            con.Open();
            SQLiteCommand cmd = new SQLiteCommand("UPDATE customers SET Name=@name,Phone=@phone,email=@email WHERE CustomerID=@customerid", con);
            cmd.Parameters.AddWithValue("@customerid", id);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.Parameters.AddWithValue("@email", email);
            try { cmd.ExecuteNonQuery(); }
            catch (SQLiteException ex)
            {
                MessageBox.Show(ex.ResultCode == SQLiteErrorCode.Constraint
                    ? "Check the values or linked orders and reservations before changing this record."
                    : ex.Message);
                return;
            }
            finally { con.Close(); }
            this.Close();
        }

        private void PU_cus_update_Load(object sender, EventArgs e)
        {
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT CustomerID FROM customers", con);
            SQLiteDataReader reader1 = sql.ExecuteReader();
            cboID.Items.Clear();
            while (reader1.Read())
            {
                cboID.Items.Add(reader1["CustomerID"].ToString());
            }
            reader1.Close();
            con.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cboID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            int id = int.Parse(cboID.SelectedItem.ToString());
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("select * from customers where CustomerID = '" + id + "'", con);
            SQLiteDataReader reader = sql.ExecuteReader();
            if (reader.Read())
            {
                txtName.Text = reader["Name"].ToString();
                txtPhone.Text = reader["Phone"].ToString();
                txtEmail.Text = reader["email"].ToString(); 
            }
            reader.Close();
            con.Close();
        }
    }
}
