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
    public partial class PU_M_delete : Form
    {
        public PU_M_delete()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);

        private void btnRefresh_Click(object sender, EventArgs e)
        {

        }

        private void PU_M_delete_Load(object sender, EventArgs e)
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete", "Delete Comfirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (cboID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
                int id = int.Parse(cboID.SelectedItem.ToString());
                con.Open();
                SQLiteCommand cmd = new SQLiteCommand("DELETE FROM MenuItems WHERE MenuItemID=@menuid", con);
                cmd.Parameters.AddWithValue("@menuid", id);
                cmd.Parameters.AddWithValue("@name", "");
                cmd.Parameters.AddWithValue("@price", 0.0);
                cmd.Parameters.AddWithValue("@category", "");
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
