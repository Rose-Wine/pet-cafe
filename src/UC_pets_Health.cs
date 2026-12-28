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
    public partial class UC_pets_Health : UserControl
    {
        public UC_pets_Health()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);

        private void UC_pets_Health_Load(object sender, EventArgs e)
        {
            load_health();
        }
        public void load_health ()
        {
        lvPets.Items.Clear();

            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT Name, HealthStatus, Availability FROM Pets", con);
            SQLiteDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["Name"].ToString());
                item.SubItems.Add(reader["HealthStatus"].ToString());
                item.SubItems.Add(reader["Availability"].ToString());
                lvPets.Items.Add(item);
            }
            reader.Close();
            con.Close();
        }
    }
}
