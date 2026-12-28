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
    public partial class PU_M_update : Form
    {
        public PU_M_update()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cboID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            int id = int.Parse(cboID.SelectedItem.ToString());
            string name = txtName.Text;
            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price) || price < 0 || price > 99999999.99m)
            {
                MessageBox.Show("Enter a valid price.");
                return;
            }
            price = Math.Round(price, 2, MidpointRounding.AwayFromZero);
            string category = txtCategory.Text;

            con.Open();
            SQLiteCommand cmd = new SQLiteCommand("UPDATE MenuItems SET Name=@name,Price=@price,Category=@category WHERE MenuItemID=@menuid", con);
            cmd.Parameters.AddWithValue("@menuid", id);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@category", category);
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

        private void PU_M_update_Load(object sender, EventArgs e)
        {
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT DISTINCT MenuItemID FROM MenuItems", con);
            SQLiteDataReader reader = sql.ExecuteReader();
            cboID.Items.Clear();
            while (reader.Read())
            {
                cboID.Items.Add(reader["MenuItemID"].ToString());
            }
            reader.Close();
            con.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cboID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            int id = int.Parse(cboID.SelectedItem.ToString());
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("select Name, Price, Category from MenuItems where MenuItemID = '"+id+"'", con);
            SQLiteDataReader reader = sql.ExecuteReader();
            if (reader.Read())
            {
                txtName.Text = reader["Name"].ToString();
                txtPrice.Text = reader["Price"].ToString();
                txtCategory.Text = reader["Category"].ToString();
            }
            reader.Close();
            con.Close();
        }
    }
}
