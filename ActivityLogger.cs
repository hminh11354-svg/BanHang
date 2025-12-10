using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanHang
{
    class ActivityLogger
    {
        public static void Log(string username, string action, string objectType, string objectId = "")
        {
            try
            {
                using (OracleConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string fullAction = string.IsNullOrWhiteSpace(objectId)
                        ? $"[{objectType}] {action}"
                        : $"[{objectType}] {action} {objectId}";  

                    string sql = "INSERT INTO USER_ACTIVITY_LOG (USERNAME, ACTION) VALUES (:u, :a)";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":u", username ?? "Unknown");
                        cmd.Parameters.Add(":a", fullAction);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }
    }
}
