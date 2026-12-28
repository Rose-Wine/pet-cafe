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
    public partial class PU_cs_delete : Form
    {
        public PU_cs_delete()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete?", "Delete comfirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id;
                if (!int.TryParse(txtCusId.Text, out id)) { MessageBox.Show("Enter a customer ID."); return; }
                con.Open();
                SQLiteCommand cmd = new SQLiteCommand("DELETE FROM customers WHERE CustomerID=@customerid", con);
                cmd.Parameters.AddWithValue("@customerid", id);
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
}
