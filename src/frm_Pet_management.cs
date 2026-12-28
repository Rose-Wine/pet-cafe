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
    public partial class frm_Pet_management : Form
    {
        public frm_Pet_management()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);
        void load_data()
        {
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("select * from pets", con);
            SQLiteDataAdapter da = new SQLiteDataAdapter(sql);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgv_Pets.DataSource = dt;
            con.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frm_Pet_management_Load(object sender, EventArgs e)
        {
            load_data();
            load_combo();
        }
        void load_combo()
        {
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT PetId FROM pets", con);
            SQLiteDataReader reader = sql.ExecuteReader();
            cboID.Items.Clear();
            while (reader.Read())
            {
                cboID.Items.Add(reader["PetId"].ToString());
            }
            reader.Close();
            con.Close();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // ADD
            string name = txtName.Text;
            string type = txtType.Text;
            string breed = txtBreed.Text;
            string health = txtHealth.Text;

            con.Open();
            SQLiteCommand sql = new SQLiteCommand("INSERT INTO pets(Name,Type,Breed,HealthStatus,Availability) VALUES(@name,@type,@breed,@healthstatus,@availablility)", con);
            sql.Parameters.AddWithValue("@petid", 0);
            sql.Parameters.AddWithValue("@name", name );
            sql.Parameters.AddWithValue("@type", type);
            sql.Parameters.AddWithValue("@breed", breed);
            sql.Parameters.AddWithValue("@healthstatus", health);
            sql.Parameters.AddWithValue("@availablility", chbAvailable.Checked);
            sql.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Added Successfully!");
            load_data();
            load_combo();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // UPDATE
            if (cboID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            int id = int.Parse(cboID.SelectedItem.ToString());
            string name = txtName.Text;
            string type = txtType.Text;
            string breed = txtBreed.Text;
            string health = txtHealth.Text;

            con.Open();
            SQLiteCommand sql = new SQLiteCommand("UPDATE pets SET Name=@name,Type=@type,Breed=@breed,HealthStatus=@healthstatus,Availability=@availablility WHERE PetId=@petid", con);
            sql.Parameters.AddWithValue("@petid", id);
            sql.Parameters.AddWithValue("@name", name);
            sql.Parameters.AddWithValue("@type", type);
            sql.Parameters.AddWithValue("@breed", breed);
            sql.Parameters.AddWithValue("@healthstatus", health);
            sql.Parameters.AddWithValue("@availablility", chbAvailable.Checked);
            sql.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Updated Successfully!");
            load_data();
            load_combo();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // DELETE
            if (MessageBox.Show("Are you sure you want to delete", "Comfirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (cboID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
                int id = int.Parse(cboID.SelectedItem.ToString());
                con.Open();
                SQLiteCommand sql = new SQLiteCommand("DELETE FROM pets WHERE PetId=@petid", con);
                sql.Parameters.AddWithValue("@petid", id);
                sql.Parameters.AddWithValue("@name", "");
                sql.Parameters.AddWithValue("@type", "");
                sql.Parameters.AddWithValue("@breed", "");
                sql.Parameters.AddWithValue("@healthstatus", "");
                sql.Parameters.AddWithValue("@availablility", chbAvailable.Checked);
                sql.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Deleted Successfully!");
                load_data();
                load_combo();
            }          
        }

        private void cboSearchOption_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSearchOption.SelectedItem.ToString() == "Pet ID")
            {
                con.Open();
                SQLiteCommand sql = new SQLiteCommand("SELECT DISTINCT PetId FROM Pets", con);
                SQLiteDataReader reader = sql.ExecuteReader();
                cboValues.Items.Clear();
                while (reader.Read())
                {
                    cboValues.Items.Add(reader["PetId"].ToString());
                }
                reader.Close();
                con.Close();
            }
            else if (cboSearchOption.SelectedItem.ToString() == "Name")
            {
                con.Open();
                SQLiteCommand sql = new SQLiteCommand("SELECT DISTINCT Name FROM Pets", con);
                SQLiteDataReader reader = sql.ExecuteReader();
                cboValues.Items.Clear();
                while (reader.Read())
                {
                    cboValues.Items.Add(reader["Name"].ToString());
                }
                reader.Close();
                con.Close();
            }
            else if (cboSearchOption.SelectedItem.ToString() == "Type")
            {
                con.Open();
                SQLiteCommand sql = new SQLiteCommand("SELECT DISTINCT Type FROM Pets", con);
                SQLiteDataReader reader = sql.ExecuteReader();
                cboValues.Items.Clear();
                while (reader.Read())
                {
                    cboValues.Items.Add(reader["Type"].ToString());
                }
                reader.Close();
                con.Close();
            }
            else if (cboSearchOption.SelectedItem.ToString() == "Breed")
            {
                con.Open();
                SQLiteCommand sql = new SQLiteCommand("SELECT DISTINCT Breed FROM Pets", con);
                SQLiteDataReader reader = sql.ExecuteReader();
                cboValues.Items.Clear();
                while (reader.Read())
                {
                    cboValues.Items.Add(reader["Breed"].ToString());
                }
                reader.Close();
                con.Close();
            }
            else if (cboSearchOption.SelectedItem.ToString() == "Health Status")
            {
                con.Open();
                SQLiteCommand sql = new SQLiteCommand("SELECT DISTINCT HealthStatus FROM Pets", con);
                SQLiteDataReader reader = sql.ExecuteReader();
                cboValues.Items.Clear();
                while (reader.Read())
                {
                    cboValues.Items.Add(reader["HealthStatus"].ToString());
                }
                reader.Close();
                con.Close();
            }
            else if (cboSearchOption.SelectedItem.ToString() == "Availability")
            {
                con.Open();
                SQLiteCommand sql = new SQLiteCommand("SELECT DISTINCT Availability FROM Pets", con);
                SQLiteDataReader reader = sql.ExecuteReader();
                cboValues.Items.Clear();
                while (reader.Read())
                {
                    cboValues.Items.Add(reader["Availability"].ToString());
                }
                reader.Close();
                con.Close();
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cboSearchOption.SelectedItem == null || cboValues.SelectedItem == null) return;
            var columns = new Dictionary<string, string> {
                {"Pet ID","PetId"}, {"Name","Name"}, {"Type","Type"}, {"Breed","Breed"},
                {"Health Status","HealthStatus"}, {"Availability","Availability"}
            };
            string column = columns[cboSearchOption.Text];
            using (var cmd = new SQLiteCommand("SELECT * FROM pets WHERE " + column + " = @value", con))
            {
                object value = cboValues.Text;
                if (column == "Availability") value = bool.Parse(cboValues.Text);
                cmd.Parameters.AddWithValue("@value", value);
                var data = new DataTable();
                using (var adapter = new SQLiteDataAdapter(cmd)) adapter.Fill(data);
                dgv_Pets.DataSource = data;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cboID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            int id = int.Parse(cboID.SelectedItem.ToString());
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("select * from pets where PetId = '" + id + "'", con);
            SQLiteDataReader reader = sql.ExecuteReader();
            if (reader.Read())
            {
                txtName.Text = reader["Name"].ToString();
                txtBreed.Text = reader["Breed"].ToString();
                txtHealth.Text = reader["HealthStatus"].ToString();
                txtType.Text = reader["Type"].ToString();
                chbAvailable.Checked = Boolean.Parse(reader["Availability"].ToString());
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
