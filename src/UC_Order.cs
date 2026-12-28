using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pet_Cafe
{
    public partial class UC_Order : UserControl
    {
        public UC_Order()
        {
            InitializeComponent();
        }

        internal void RefreshChoices()
        {
            uC_Order_add1.load_combo();
            uC_Order_history1.load_combo();
        }

        private void btnManage_Click(object sender, EventArgs e)
        {
            uC_Order_add1.BringToFront();
            uC_Order_add1.load_combo();
        }

        private void btnAvailable_Click(object sender, EventArgs e)
        {
            uC_Order_history1.BringToFront();
            uC_Order_history1.load_combo();
        }

        private void uC_Order_history1_Load(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void UC_Order_Load(object sender, EventArgs e)
        {
            uC_Order_add1.BringToFront();
        }
    }
}
