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
    public partial class UC_Order_add : UserControl
    {
        public UC_Order_add()
        {
            InitializeComponent();
            cboMenu.SelectedIndexChanged += btnRefresh_Click;
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);
        int OrderID = 0;

        private void UC_Order_add_Load(object sender, EventArgs e)
        {
            load_combo();
        }
        public void load_combo()
        {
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
            lblDate.Text = DateTime.Now.ToString("dd-MM-yyyy");
        }
        // SHOWING DATA ON LIST VIEW
        void load_data(int o)
        {
            lvDetails.Items.Clear();
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("select Name, Quantity, Price, Subtotal from Vw_O where OrderID = '" + o + "'", con);
            SQLiteDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["Name"].ToString());

                item.SubItems.Add(reader["Price"].ToString());
                item.SubItems.Add(reader["Quantity"].ToString());
                item.SubItems.Add(reader["Subtotal"].ToString());
                lvDetails.Items.Add(item);
            }
            reader.Close();
            con.Close();            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboCusID.SelectedItem == null)
            {
                MessageBox.Show("Select a customer first.");
                return;
            }
            int CusId = int.Parse(cboCusID.SelectedItem.ToString());
            //DateTime OrderDate = DateTime.Parse(dateOrder.Text);

            con.Open();

            // Insert order and fetch new OrderID
            string query = "INSERT INTO Orders (CustomerID, OrderDate, TotalAmount) VALUES (@CusId, datetime('now','localtime'), 0); SELECT last_insert_rowid();";
            SQLiteCommand sql = new SQLiteCommand(query, con);
            sql.Parameters.AddWithValue("@CusId", CusId);

            // Get new OrderID
            OrderID = Convert.ToInt32(sql.ExecuteScalar());
            ResetItems();

            MessageBox.Show("Order Added. Order ID: " + OrderID);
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
            load_data(OrderID);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ChangeItem(true);
        }

        private void btnConfirmed_Click(object sender, EventArgs e)
        {
            if (OrderID == 0) return;
            using (var confirm = new PU_Order_Confirm(OrderID))
                confirm.ShowDialog();
            OrderID = 0;
            cboCusID.SelectedIndex = -1;
            ResetItems();
        }
    }
}
