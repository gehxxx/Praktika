using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace RepairService.Data
{
    public class Database
    {
        private static string connectionString =
            @"Data Source=localhost\SQLEXPRESS;
              Initial Catalog=RepairServiceDB;
              Integrated Security=True;
              TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
