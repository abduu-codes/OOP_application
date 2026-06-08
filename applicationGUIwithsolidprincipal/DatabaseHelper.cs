using MySql.Data.MySqlClient;
using System;
using System.Data.SqlClient;

namespace CheeziousSystem
{
    public static class DBHelper
    {

        private static string connectionString = "Server=localhost;Database=cheezious_db;User ID=root;Password= Minerooh.1";
        public static MySqlConnection GetConnection()
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            conn.Open();
            return conn;
        }
    }
}
