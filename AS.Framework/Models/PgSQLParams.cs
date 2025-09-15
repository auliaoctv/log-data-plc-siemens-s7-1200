using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using NpgsqlTypes;

namespace AS.Framework.Models
{
    public class PgSQLParams
    {
        public object Value { get; set; }
        public string Name { get; set; }
        public NpgsqlDbType DataType { get; set; }
        public byte[] Binary {  get; set; }
        public bool IsOutput { get; set; } = false;
    }
}
