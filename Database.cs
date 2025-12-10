using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace BanHang
{
    public class Database
    {
        private static string connectionString = "User Id=QLBQAO;Password=Ql123456;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=ORCL)))";

        public static OracleConnection GetConnection()
        {
            return new OracleConnection(connectionString);
        }
    }
}
