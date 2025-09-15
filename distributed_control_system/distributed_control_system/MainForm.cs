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
using distributed_control_system.Class;
using distributed_control_system.Forms;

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
            CheckPLCStatus("192.168.1.2"); //HARDCODE
        }
        private void CheckPLCStatus(string pIPAddress)
        {
            PLCReadWriteIO lReadIO = new PLCReadWriteIO();
            if (lReadIO.HasConnect(pIPAddress))
            {
                lReadIO.DigitalReadData(pIPAddress, "DB1.DBX0.0"); //HARDCODE
                LBL_CONNECTED.Text = "Connected to PLC";
                LBL_CONNECTED.BackColor = Color.Green;
                LBL_CONNECTED.ForeColor = Color.White;
            }
            else
            {
                LBL_CONNECTED.Text = "Disconnected from PLC";
                LBL_CONNECTED.ForeColor = Color.White;
                LBL_CONNECTED.BackColor = Color.Red;
            }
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
        private void LBL_HISTORY_Click(object sender, EventArgs e)
        {
            ShowActiveForm<History>("History");
        }
        public void ShowActiveForm<T>(string pFormName) where T : Form, new()
        {
            foreach (Form lChild in this.MdiChildren)
            {
                if (lChild.Name == pFormName)
                {
                    lChild.Activate();
                    return;
                }
            }
            T lNewForm = new T
            {
                MdiParent = this,
                Name = pFormName,
                Text = pFormName
            };
            lNewForm.Show();
        }
    }
}
