using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsDatabaseApp
{
    public class DataBase
    {
        static SqlConnection conn = new SqlConnection("Data Source = (localdb)\\MSSQLLocalDB;" +
            "Database=basa52;Integrated Security=True;");

        static public void OpenSQL()
        {
            if (conn.State == System.Data.ConnectionState.Closed)
            {
                conn.Open();
            }
        }
        static public void closeSQL()
        {
            if (conn.State == System.Data.ConnectionState.Open)
            {
                conn.Close();
            }
        }
        static public SqlConnection getConnection()
        {
            return conn;
        }
    }
}
