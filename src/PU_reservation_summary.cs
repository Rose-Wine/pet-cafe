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
    public partial class PU_reservation_summary : Form
    {
        private int ReservationID;
        public PU_reservation_summary(int ReservationID)
        {
            InitializeComponent();
            this.ReservationID = ReservationID;
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);

        private void PU_reservation_summary_Load(object sender, EventArgs e)
        {
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("select * from Vw_Reservation where ReservationID = '"+ReservationID+"'", con);
            SQLiteDataReader reader = sql.ExecuteReader();
            if (reader.Read())
            {
                lblReservationID.Text = reader["ReservationID"].ToString();
                lblDate.Text = reader["ReservationDate"].ToString();
                lblCusID.Text = reader["CustomerID"].ToString();
                lblName.Text = reader["Name"].ToString();
                lblPhone.Text = reader["Phone"].ToString();
                lblEmail.Text = reader["email"].ToString();
                lblTime.Text = reader["ReservationTime"].ToString();
                lblTableNo.Text = reader["TableNumber"].ToString();
                lblPetSession.Text = reader["PetSession"].ToString();
            }
            reader.Close();
            con.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
