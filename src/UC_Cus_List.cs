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
    public partial class UC_Cus_List : UserControl
    {
        public UC_Cus_List()
        {
            InitializeComponent();
        }
        SQLiteConnection con = new SQLiteConnection(Program.ConnectionString);
        void load_data()
        {
            con.Open();
            SQLiteCommand sql = new SQLiteCommand("select * from customers", con);
            SQLiteDataAdapter da = new SQLiteDataAdapter(sql);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgv_CusShow.DataSource = dt;
            con.Close();
        }
        


        private void UC_Cus_List_Load(object sender, EventArgs e)
        {
            load_data();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Insert
            PU_cus_add addCus = new PU_cus_add();
            addCus.ShowDialog();
            load_data();
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Update
            PU_cus_update updateCus = new PU_cus_update();
            updateCus.ShowDialog();
            load_data();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //  Delete
            PU_cs_delete deleteCus = new PU_cs_delete();
            deleteCus.ShowDialog();
            load_data();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            frm_Cus_History history = new frm_Cus_History();
            history.ShowDialog();
        }
    }
}
