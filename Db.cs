
using System.Data.SqlClient;

namespace PayrollSystem.Data
{
    public static class DB
    {
        public static string ConnectionString =
            @"Data Source=MS-SQL\SQLEXPRESS;Initial Catalog=PayrollDBSD;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
