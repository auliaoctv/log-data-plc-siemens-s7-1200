using AS.Framework.Models;
using Npgsql;
using System.Data;

namespace AS.Framework
{
    public class POSTGRESQL : IDisposable
    {
        bool Disposed = false;
        NpgsqlConnection NpgConnection = new NpgsqlConnection();
        bool HasConnect(string pConnectionString)
        {
            NpgConnection.ConnectionString = pConnectionString;
            try
            {
                NpgConnection.Open();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        void HasDisconnect()
        {
            NpgsqlConnection.ClearPool(NpgConnection);
            NpgConnection.Dispose();
            NpgConnection.Close();
        }
        public long ExecuteNonQuery(string pQuery, string pConnection, List<PgSQLParams> pParam = null, bool pPersist = false)
        {
            try
            {
                if (NpgConnection.State == ConnectionState.Closed)
                {
                    HasConnect(pConnection);
                }
                if(NpgConnection.State == ConnectionState.Closed)
                {
                    return -1;
                }

                NpgsqlCommand lSelectCommand = new NpgsqlCommand(pQuery, NpgConnection);
                {
                    lSelectCommand.CommandTimeout = 60;
                };
                if (pParam != null)
                {
                    foreach (var lRow in  pParam)
                    {
                        if (lRow.IsOutput)
                        {
                            lSelectCommand.Parameters.Add(new NpgsqlParameter(lRow.Name, lRow.DataType) { Direction = ParameterDirection.Output });
                        }
                        else
                        {
                            lSelectCommand.Parameters.Add(new NpgsqlParameter(lRow.Name, lRow.DataType) { Direction = ParameterDirection.Input, Value = lRow.Value });
                        }
                    }
                }

                long lNum = new long();
                lNum = lSelectCommand.ExecuteNonQuery();
                return lNum;
            }
            catch (Exception pEx)
            {
                throw pEx;
            }
            finally
            {
                if (!pPersist)
                {
                    HasDisconnect();
                }
            }
        }
        public DataTable ExecuteDataTable(string pQuery, string pConnection, List<PgSQLParams> pParam = null, bool pPersist = false)
        {
            try
            {
                if (NpgConnection.State == ConnectionState.Closed)
                {
                    HasConnect(pConnection);
                }
                NpgsqlCommand lPgSQLCom = new NpgsqlCommand(pQuery, NpgConnection);
                DataSet lDS = new DataSet();
                NpgsqlDataAdapter lDA = new NpgsqlDataAdapter
                {
                    SelectCommand = lPgSQLCom
                };
                lDA.Fill(lDS);
                if (lDS != null && lDS.Tables.Count > 0)
                {
                    return lDS.Tables[0];
                }
                else
                {
                    return null;
                }
            }
            catch (Exception pEx)
            {
                throw pEx;
            }
            finally { HasDisconnect(); }
        }
        public string ExecQueryScalar(string pQuery, string pConnection, List<PgSQLParams> pParam = null, bool pPersist = false)
        {
            try
            {
                if (NpgConnection.State == ConnectionState.Closed)
                {
                    HasConnect(pConnection);
                }
                NpgsqlCommand lPgSQLCom = new NpgsqlCommand(pQuery, NpgConnection);
                var lReturnScalar = lPgSQLCom.ExecuteScalar();
                return lReturnScalar == null ? "" : lReturnScalar.ToString();
            }
            catch (Exception pEx)
            {
                throw (pEx);
            }
            finally { HasDisconnect(); }
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        public virtual void Dispose(bool pDisposing)
        {
            if (Disposed)
            {
                return;
            }
            if (pDisposing)
            {

            }
            Disposed = true;
        }
        ~POSTGRESQL()
        {

        }
    }
}
