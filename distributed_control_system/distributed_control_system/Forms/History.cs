using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BussinessAccess;

namespace distributed_control_system.Forms
{
    public partial class History : Form
    {
        DCS_BA _dcsBA = new DCS_BA();
        public History()
        {
            InitializeComponent();
        }

        private void BTN_SEARCH_Click(object sender, EventArgs e)
        {
            string lStart = TXT_START.Value.ToString("yyyy-MM-dd");
            string lEnd = TXT_END.Value.ToString("yyyy-MM-dd");
            DGV_HISTORY.DataSource = _dcsBA.SelectHistoryByDate(lStart,lEnd);
        }
    }
}
