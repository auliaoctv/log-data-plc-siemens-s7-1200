using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using S7.Net;

namespace distributed_control_system.Class
{
    public class PLCReadWriteIO
    {
        Plc _PLC_1;
        public bool HasConnect(string pIPAddress)
        {
            try
            {
                _PLC_1 = new Plc(CpuType.S71200, pIPAddress,0,0);
                _PLC_1.Open();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public void DigitalReadData(string pIPAddress, string pAddressDB)
        {
            try
            {
                if (!_PLC_1.IsConnected)
                {
                    HasConnect(pIPAddress);
                }
                if (!_PLC_1.IsConnected)
                {
                    return;
                }
                bool lReadDB = (bool)_PLC_1.Read(pAddressDB);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void DigitalWriteData(string pIPAddress, string pAddressDB, bool pIsActive)
        {
            try
            {
                if (!_PLC_1.IsConnected)
                {
                    HasConnect(pIPAddress);
                }
                if (!_PLC_1.IsConnected)
                {
                    return;
                }
                _PLC_1.Write(pAddressDB, pIsActive);
            }
            catch (Exception)
            {
                throw;
            }
        }
        void HasDisconnect()
        {
            _PLC_1.Close();
        }
    }
}
