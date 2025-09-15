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

namespace distributed_control_system
{
    public partial class MainForm : Form
    {
        DCS_BA _dcsBA = new DCS_BA();
        string address_io = "I0.0";
        string _events = "Lampu Hijau";
        string remark = "Lampu On";
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            tmrLoop.Start();
        }

        private void tmrLoop_Tick(object sender, EventArgs e)
        {
            string lParam = GetParameters();
            LBL_STATUS.Text = _dcsBA.InsertLogPLC(lParam);
        }
        private string GetParameters()
        {
            string lReturn = $@"
                DO $$
                DECLARE 
                address_io varchar(500) := '{address_io}';
                events varchar(500) := '{_events}';
                remark varchar(500) := '{remark}';
                ";
            return lReturn;
        }
    }
}
