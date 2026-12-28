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
    public partial class frm_Cus_History : Form
    {
        public frm_Cus_History()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);

        private void frm_Cus_History_Load(object sender, EventArgs e)
        {
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT CustomerID FROM customers", con);
            SQLiteDataReader reader1 = sql.ExecuteReader();
            cboCustomerId.Items.Clear();
            while (reader1.Read())
            {
                cboCustomerId.Items.Add(reader1["CustomerID"].ToString());
            }
            reader1.Close();
            sql = new SQLiteCommand("SELECT Name FROM customers", con);
            SQLiteDataReader reader = sql.ExecuteReader();
            cboCustomerName.Items.Clear();
            while (reader.Read())
            {
                cboCustomerName.Items.Add(reader["Name"].ToString());
            }
            reader.Close();           
            con.Close();
            load_data("select CustomerID, Expr1, OrderDate  from Vw_O");
        }
        void load_data(string s, string name = null)
        {
            lvHistory.Items.Clear();
            con.Open();
            SQLiteCommand sql = new SQLiteCommand(s, con);
            if (name != null) sql.Parameters.AddWithValue("@name", name);
            SQLiteDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["CustomerID"].ToString());
                item.SubItems.Add(reader["Expr1"].ToString());
                DateTime ODate = (DateTime)reader["OrderDate"];
                item.SubItems.Add(ODate.ToString("dd-MM-yyyy"));
                lvHistory.Items.Add(item);
            }
            reader.Close();
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            load_data("select CustomerID, Expr1, OrderDate  from Vw_O");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cboCustomerId.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            int id = int.Parse(cboCustomerId.SelectedItem.ToString());
            load_data("select CustomerID, Expr1, OrderDate  from Vw_O where CustomerID = '"+id+"'");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboCustomerName.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            string name = cboCustomerName.SelectedItem.ToString();
            load_data("select CustomerID, Expr1, OrderDate  from Vw_O where Expr1 = @name", name);
        }
    }
}
