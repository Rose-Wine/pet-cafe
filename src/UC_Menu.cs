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
    public partial class UC_Menu : UserControl
    {
        public UC_Menu()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);

        private void UC_Menu_Load(object sender, EventArgs e)
        {
            load_data();
        }
        void RefreshCategories()
        {
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT DISTINCT Category FROM MenuItems", con);
            SQLiteDataReader reader = sql.ExecuteReader();
            cboCategory.Items.Clear();
            while (reader.Read())
            {
                cboCategory.Items.Add(reader["Category"].ToString());
            }
            reader.Close();
            con.Close();
        }
        void load_data()
        {
            RefreshCategories();
            lvMenu.Items.Clear();

            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT MenuItemID, Name, Price, Category from MenuItems", con);
            SQLiteDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["MenuItemID"].ToString());
                item.SubItems.Add(reader["Name"].ToString());
                item.SubItems.Add(reader["Price"].ToString());
                item.SubItems.Add(reader["Category"].ToString());
                lvMenu.Items.Add(item);
            }
            reader.Close();
            con.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            PU_M_add add = new PU_M_add();
            add.ShowDialog();
            load_data();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            PU_M_update update = new PU_M_update();
            update.ShowDialog();
            load_data();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            PU_M_delete del = new PU_M_delete();
            del.ShowDialog();
            load_data();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lvMenu.Items.Clear();
            if (cboCategory.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            string category = cboCategory.SelectedItem.ToString();
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT MenuItemID, Name, Price, Category from MenuItems where Category = @category", con);
            sql.Parameters.AddWithValue("@category", category);
            SQLiteDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["MenuItemID"].ToString());
                item.SubItems.Add(reader["Name"].ToString());
                item.SubItems.Add(reader["Price"].ToString());
                item.SubItems.Add(reader["Category"].ToString());
                lvMenu.Items.Add(item);
            }
            reader.Close();
            con.Close();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            load_data();
        }
    }
}
