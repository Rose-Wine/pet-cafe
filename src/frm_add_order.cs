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
    public partial class frm_add_order : Form
    {
        public frm_add_order()
        {
            InitializeComponent();
            cboMenu.SelectedIndexChanged += btnRefresh_Click;
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);
        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
        int OrderID= 0;
        private void btnAdd_Click(object sender, EventArgs e)
        {           
            if (cboCusID.SelectedItem == null)
            {
                MessageBox.Show("Select a customer first.");
                return;
            }
            int CusId = int.Parse(cboCusID.SelectedItem.ToString());
            DateTime OrderDate = DateTime.Parse(dateOrder.Text);

            con.Open();

            // Insert order and fetch new OrderID
            string query = "INSERT INTO Orders (CustomerID, OrderDate, TotalAmount) VALUES (@CusId, @OrderDate, 0); SELECT last_insert_rowid();";
            SQLiteCommand sql = new SQLiteCommand(query, con);
            sql.Parameters.AddWithValue("@CusId", CusId);
            sql.Parameters.AddWithValue("@OrderDate", OrderDate);

            // Get new OrderID
            OrderID = Convert.ToInt32(sql.ExecuteScalar());
            ResetItems();

            MessageBox.Show("Order Added. Order ID: " + OrderID);
            con.Close();
        }

        private void frm_add_order_Load(object sender, EventArgs e)
        {
            // LOAD
            con.Open();
            var menu = new DataTable();
            using (var adapter = new SQLiteDataAdapter("SELECT MenuItemID, Name, Price FROM MenuItems ORDER BY Name", con))
                adapter.Fill(menu);
            cboMenu.DisplayMember = "Name";
            cboMenu.ValueMember = "MenuItemID";
            cboMenu.DataSource = menu;
            cboMenu.SelectedIndex = -1;
            lblPrice.Text = "0.00";

            SQLiteCommand sql = new SQLiteCommand("SELECT CustomerID FROM customers", con);
            SQLiteDataReader reader1 = sql.ExecuteReader();
            cboCusID.Items.Clear();
            while (reader1.Read())
            {
                cboCusID.Items.Add(reader1["CustomerID"].ToString());
            }

            con.Close();
        }

        private void ResetItems()
        {
            cboMenu.SelectedIndex = -1;
            lblPrice.Text = "0.00";
            txtQuantity.Clear();
            lvDetails.Items.Clear();
            lblCurrentTotal.Text = "Total   :   0.00 K";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            var item = cboMenu.SelectedItem as DataRowView;
            lblPrice.Text = item == null ? "0.00" : item["Price"].ToString();
            txtQuantity.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChangeItem(false);
        }

        private void ChangeItem(bool remove)
        {
            if (OrderID == 0 || cboMenu.SelectedIndex < 0)
            {
                MessageBox.Show("Start an order and select a menu item first.");
                return;
            }

            int quantity = 0;
            if (!remove && (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0))
            {
                MessageBox.Show("Enter a positive whole number for quantity.");
                return;
            }

            decimal total;
            try
            {
                total = OrderTotals.ChangeItem(OrderID, Convert.ToInt32(cboMenu.SelectedValue), quantity, remove);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Unable to save the order change. " + ex.Message);
                return;
            }
            lblCurrentTotal.Text = "Total   :   " + total.ToString("F2") + " K";
            var item = new ListViewItem(cboMenu.Text);
            item.SubItems.Add(lblPrice.Text);
            item.SubItems.Add(quantity.ToString());
            lvDetails.Items.Add(item);
        }

        private void btnConfirmed_Click(object sender, EventArgs e)
        {
            if (OrderID == 0) return;
            MessageBox.Show("Order Confirmed");
            OrderID = 0;
            cboCusID.SelectedIndex = -1;
            ResetItems();
        }
    }
}
