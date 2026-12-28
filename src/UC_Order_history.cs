using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace Pet_Cafe
{
    public partial class UC_Order_history : UserControl
    {
        public UC_Order_history()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);

        private void UC_Order_history_Load(object sender, EventArgs e)
        {
            load_combo();
        }
        public void load_combo()
        {
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("select OrderID from orders", con);
            SQLiteDataReader reader = sql.ExecuteReader();
            cboOrderID.Items.Clear();
            while (reader.Read())
            {
                cboOrderID.Items.Add(reader["OrderID"].ToString());
            }
            reader.Close();
            con.Close();
        }
        void load_data(int o)
        {
            lvVoucher.Items.Clear();
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("select Name, Quantity, Price, Subtotal, MenuItemID from Vw_O where OrderID = '" + o + "'", con);
            SQLiteDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["Name"].ToString());
                item.SubItems.Add(reader["Quantity"].ToString());
                item.SubItems.Add(reader["Price"].ToString());
                item.SubItems.Add(reader["Subtotal"].ToString());
                item.SubItems.Add(reader["MenuItemID"].ToString());
                lvVoucher.Items.Add(item);
            }
            reader.Close();
            con.Close();
        }
        void load_summary(int o)
        {
            lvDisplay.Items.Clear();
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("select distinct OrderID, Expr1, TotalAmount, OrderDate, CustomerID from Vw_O where OrderID = '" + o + "'", con);
            SQLiteDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["OrderID"].ToString());
                item.SubItems.Add(reader["Expr1"].ToString());
                item.SubItems.Add(reader["TotalAmount"].ToString());
                DateTime ODate = (DateTime)reader["OrderDate"];
                item.SubItems.Add(ODate.ToString("dd-MM-yyyy"));
                item.SubItems.Add(reader["CustomerID"].ToString());
                lvDisplay.Items.Add(item);
            }
            reader.Close();
            con.Close();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (cboOrderID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            int id = int.Parse(cboOrderID.SelectedItem.ToString());
           
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT TotalAmount FROM Orders WHERE OrderID = '" + id + "'", con);
            double total = Convert.ToDouble(sql.ExecuteScalar());
            con.Close();
            lblCurrentTotal.Text = "Total   :   " + total + " K";
            con.Close();
            load_data(id);
            load_summary(id);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (cboOrderID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            int id = int.Parse(cboOrderID.SelectedItem.ToString());
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("delete from orders where OrderID = '" + id + "'", con);
            sql.ExecuteNonQuery();
            lvDisplay.Items.Clear();
            lvVoucher.Items.Clear();
            MessageBox.Show("Order Cancelled");
            con.Close();
            load_combo();
            cboOrderID.SelectedItem = null;
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            if (cboOrderID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            int id = int.Parse(cboOrderID.SelectedItem.ToString());
            frm_Bill bill = new frm_Bill(id);
            bill.ShowDialog();
        }
    }
}
