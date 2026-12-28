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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // CUSTOMER
            panSlide.Height = btnCustomer.Height;
            panSlide.Top = btnCustomer.Top;
            panSlide.BringToFront();
            panSlide.Refresh();
            this.Invalidate();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            // ORDERS
            panSlide.Height = btnOrders.Height;
            panSlide.Top = btnOrders.Top;
            panSlide.BringToFront();
            panSlide.Refresh();
            this.Invalidate();
        }

        private void btnPet_Click(object sender, EventArgs e)
        {
            // PET
            panSlide.Height = btnPet.Height;
            panSlide.Top = btnPet.Top;
            panSlide.BringToFront();
            panSlide.Refresh();
            this.Invalidate();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            // MENU
            panSlide.Height = btnMenu.Height;
            panSlide.Top = btnMenu.Top;
            panSlide.BringToFront();
            panSlide.Refresh();
            this.Invalidate();
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            // RESERVATION
            panSlide.Height = btnReservation.Height;
            panSlide.Top = btnReservation.Top;
            panSlide.BringToFront();
            panSlide.Refresh();
            this.Invalidate();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            // DAILY REPORT
            panSlide.Height = btnReport.Height;
            panSlide.Top = btnReport.Top;
            panSlide.BringToFront();
            panSlide.Refresh();
            this.Invalidate();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panSlide.Dock = DockStyle.None;
            panSlide.Anchor = AnchorStyles.Left;
            panSlide.Refresh();
            this.Invalidate();
        }
    }
}
