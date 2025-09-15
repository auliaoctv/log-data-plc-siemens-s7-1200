using System.Configuration;
using AS.Framework;
using System.Data;
using Npgsql;


namespace DataAccess
{
    public class DCS_DA
    {
        string _PostgresSQL = ConfigurationManager.ConnectionStrings["PostgresConnection"].ConnectionString;
        public bool InsertLogPLC(string pParameter)
        {
            string lQuery = $@"
            {pParameter}

            BEGIN    
            INSERT INTO dbo.""tLogPLCs""(
            address_io, events, remark, create_at)
            VALUES (address_io, events, remark, NOW());
            END $$;
            ";
            long lNum;
            using (POSTGRESQL lPgSQL = new POSTGRESQL())
            {
                lNum = lPgSQL.ExecuteNonQuery(lQuery, _PostgresSQL);
            }
            return lNum < 0;
        }
        public DataTable SelectHistoryByDate(string pStart, string pEnd)
        {
            string lQuery = $@"
            SELECT id, address_io, remark, create_at, events
            FROM dbo.""tLogPLCs"" 
            WHERE create_at BETWEEN '{pStart}' AND '{pEnd}'
            ";
            DataTable lData;
            using (POSTGRESQL lPgSQL = new POSTGRESQL())
            {
                lData = lPgSQL.ExecuteDataTable(lQuery, _PostgresSQL);
            }
            return lData;
        }
    }
}
