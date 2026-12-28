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
    public partial class UC_pets : UserControl
    {
        public UC_pets()
        {
            InitializeComponent();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            frm_Pet_management manage = new frm_Pet_management();
            manage.ShowDialog();
            uC_pets_profile1.load_pets();
            uC_pets_Health1.load_health();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            uC_pets_profile1.BringToFront();
            uC_pets_profile1.load_pets();
        }

        private void btnAvailable_Click(object sender, EventArgs e)
        {
            uC_pets_Health1.BringToFront();
            uC_pets_Health1.load_health();
        }

        private void UC_pets_Load(object sender, EventArgs e)
        {
            uC_pets_profile1.BringToFront();
        }
    }
}
