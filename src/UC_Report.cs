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
    public partial class UC_Report : UserControl
    {
        public UC_Report()
        {
            InitializeComponent();
        }

        private void btnDailySale_Click(object sender, EventArgs e)
        {
            DateTime dt = DateTime.Parse(dateD.Text);
            frm_report_sale daily = new frm_report_sale(dt);
            daily.ShowDialog();
        }
    }
}
