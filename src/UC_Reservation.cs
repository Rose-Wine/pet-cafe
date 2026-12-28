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
    public partial class UC_Reservation : UserControl
    {
        public UC_Reservation()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);
        private void UC_Reservation_Load(object sender, EventArgs e)
        {
            RefreshCustomers();
            load_reserve_id();
            load_data();
        }
        internal void RefreshCustomers()
        {
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT CustomerID FROM customers", con);
            SQLiteDataReader reader1 = sql.ExecuteReader();
            cboCustomerId.Items.Clear();
            while (reader1.Read())
            {
                cboCustomerId.Items.Add(reader1["CustomerID"].ToString());
            }
            con.Close();
        }
        int id, CusId, tableNo;
        DateTime date;
        TimeSpan time;
        bool petS;

        bool fetch_data()
        {
            if (!int.TryParse(cboCustomerId.Text, out CusId) || cboCustomerId.SelectedItem == null ||
                !int.TryParse(cboTableNumber.Text, out tableNo) || cboTableNumber.SelectedItem == null ||
                !TimeSpan.TryParse(txtTime.Text, out time) || time < TimeSpan.Zero || time >= TimeSpan.FromDays(1))
            {
                MessageBox.Show("Select a customer and table, and enter the time as HH:mm:ss.");
                return false;
            }
            date = dateReservation.Value.Date;
            petS = chbPetSession.Checked;
            return true;
        }
        void load_reserve_id()
        {
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT ReservationID FROM reservations", con);
            SQLiteDataReader reader1 = sql.ExecuteReader();
            cboReservationID.Items.Clear();
            while (reader1.Read())
            {
                cboReservationID.Items.Add(reader1["ReservationID"].ToString());
            }
            con.Close();
        }
        void add_update(int id, string option)
        {

            con.Open();
            SQLiteCommand sql = new SQLiteCommand(option == "insert"
                ? "INSERT INTO reservations(CustomerID,ReservationDate,ReservationTime,TableNumber,PetSession) VALUES(@cusID,@date,@time,@tablenumber,@petsession)"
                : "UPDATE reservations SET CustomerID=@cusID,ReservationDate=@date,ReservationTime=@time,TableNumber=@tablenumber,PetSession=@petsession WHERE ReservationID=@id", con);
            sql.Parameters.AddWithValue("@id", id);
            sql.Parameters.AddWithValue("@cusID", CusId);
            sql.Parameters.AddWithValue("@date", date);
            sql.Parameters.AddWithValue("@time", time.ToString(@"hh\:mm\:ss"));
            sql.Parameters.AddWithValue("@tablenumber", tableNo);
            sql.Parameters.AddWithValue("@petsession", petS);
            sql.ExecuteNonQuery();
            con.Close();
        }
        void load_data()
        {
            lvDisplay.Items.Clear();
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("select * from reservations", con);
            SQLiteDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["ReservationID"].ToString());
                item.SubItems.Add(reader["CustomerID"].ToString());
                DateTime resDate = (DateTime)reader["ReservationDate"];
                item.SubItems.Add(resDate.ToString("dd-MM-yyyy"));
                item.SubItems.Add(reader["ReservationTime"].ToString());
                item.SubItems.Add(reader["TableNumber"].ToString());
                item.SubItems.Add(reader["PetSession"].ToString());
                lvDisplay.Items.Add(item);
            }
            reader.Close();
            con.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!fetch_data()) return;
            add_update(0, "insert");
            MessageBox.Show("Reservation added successfully.");
            load_data();
            load_reserve_id();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cboReservationID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            id = int.Parse(cboReservationID.SelectedItem.ToString());
            if (!fetch_data()) return;
            add_update(id, "update");
            MessageBox.Show("Reservation successfully updated");
            load_data();
            load_reserve_id();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cboReservationID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            id = int.Parse(cboReservationID.SelectedItem.ToString());
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("SELECT * FROM reservations where ReservationID = '" + id + "'", con);
            SQLiteDataReader reader = sql.ExecuteReader();
            if (reader.Read())
            {
                cboCustomerId.SelectedItem = reader["CustomerID"].ToString();
                dateReservation.Value = DateTime.Parse(reader["ReservationDate"].ToString());
                txtTime.Text = reader["ReservationTime"].ToString();
                cboTableNumber.SelectedItem = reader["TableNumber"].ToString();
                chbPetSession.Checked = Convert.ToBoolean(reader["PetSession"]);
            }
            reader.Close();
            con.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You sure you want to delete?", "Delete Reservation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (cboReservationID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
                id = int.Parse(cboReservationID.SelectedItem.ToString());
                con.Open();
                SQLiteCommand sql = new SQLiteCommand("delete FROM reservations where ReservationID = '" + id + "'", con);
                sql.ExecuteNonQuery();
                con.Close();
                load_data();
                load_reserve_id();
            }  
        }

        private void btnViewSummary_Click(object sender, EventArgs e)
        {
            if (cboReservationID.SelectedItem == null) { MessageBox.Show("Select a record first."); return; }
            id = int.Parse(cboReservationID.SelectedItem.ToString());
            PU_reservation_summary res = new PU_reservation_summary(id);
            res.ShowDialog();
        }
    }
}
