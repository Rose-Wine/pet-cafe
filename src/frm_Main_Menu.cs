using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pet_Cafe
{
    public partial class frm_Main_Menu : Form
    {
        public frm_Main_Menu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Customer
            Slider.Height = button1.Height;
            Slider.Top = button1.Top;
            uC_Cus_List1.BringToFront();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Slider.Height = button2.Height;
            Slider.Top = button2.Top;
            uC_pets1.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Slider.Height = button3.Height;
            Slider.Top = button3.Top;
            uC_Menu1.BringToFront();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Slider.Height = button4.Height;
            Slider.Top = button4.Top;
            uC_Order1.RefreshChoices();
            uC_Order1.BringToFront();

            //frm_add_order temp = new frm_add_order();
            //temp.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Slider.Height = button5.Height;
            Slider.Top = button5.Top;
            uC_Reservation1.RefreshCustomers();
            uC_Reservation1.BringToFront();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Slider.Height = button6.Height;
            Slider.Top = button6.Top;
            uC_Report1.BringToFront();
        }

        private void frm_Main_Menu_Load(object sender, EventArgs e)
        {
            Slider.Height = button3.Height;
            Slider.Top = button3.Top;
            uC_Menu1.BringToFront();
        }
    }
}
