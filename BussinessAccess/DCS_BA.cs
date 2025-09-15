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
    }
}
