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
    public partial class UC_pets_profile : UserControl
    {
        public UC_pets_profile()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);
        private void UC_pets_profile_Load(object sender, EventArgs e)
        {
            load_pets();
        }
        public void load_pets()
        {
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT DISTINCT Name FROM Pets", con);
            SQLiteDataReader reader = sql.ExecuteReader();
            cboName.Items.Clear();
            while (reader.Read())
            {
                cboName.Items.Add(reader["Name"].ToString());
            }
            reader.Close();
            con.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cboName.SelectedItem == null) return;
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("select * from Pets where Name = @name", con);
            sql.Parameters.AddWithValue("@name", cboName.SelectedItem.ToString());
            SQLiteDataReader reader = sql.ExecuteReader();
            if (reader.Read())
            {
                lblPetID.Text = reader["PetId"].ToString();
                lblName.Text = reader["Name"].ToString();
                lblType.Text = reader["Type"].ToString();
                lblBreed.Text = reader["Breed"].ToString();
                lblHealth.Text = reader["HealthStatus"].ToString();
                lblAvailability.Text = reader["Availability"].ToString();
            }
            reader.Close();
            con.Close();
        }
    }
}
