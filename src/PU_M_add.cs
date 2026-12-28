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
    public partial class PU_M_add : Form
    {
        public PU_M_add()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);

        private void btnAdd_Click(object sender, EventArgs e)
        {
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
            SQLiteCommand cmd = new SQLiteCommand("INSERT INTO MenuItems(Name,Price,Category) VALUES(@name,@price,@category)", con);
            cmd.Parameters.AddWithValue("@menuid", 0);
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
    }
}
