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
    public partial class PU_Order_Confirm : Form
    {
        int order_id;
        public PU_Order_Confirm(int order_id )
        {
            InitializeComponent();
            this.order_id = order_id;
        }

        private void PU_Order_Confirm_Load(object sender, EventArgs e)
        {

        }

        private void btnConfirmed_Click(object sender, EventArgs e)
        {
            frm_Bill bill = new frm_Bill(order_id);
            bill.ShowDialog();
        }
    }
}
