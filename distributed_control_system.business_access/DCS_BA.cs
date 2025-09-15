using System.Data;
using DataAccess;

namespace BussinessAccess
{
    public class DCS_BA
    {
        DCS_DA _dcsDA = new DCS_DA();
        public string InsertLogPLC(string pParameter)
        {
            if (_dcsDA.InsertLogPLC(pParameter))
            {
                return $"Success Insert new record Log for PLC";
            }
            else
            {
                return $"Error Insert new record Log for PLC";
            }
        }
        public DataTable SelectHistoryByDate(string pStart, string pEnd)
        {
            DataTable lData = new DataTable();
            lData = _dcsDA.SelectHistoryByDate(pStart, pEnd);
            return lData;
        }
    }
}
