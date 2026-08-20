using System;
using System.Data;
using System.Data.SqlClient;

namespace FlavorCrave.Models
{
    // This class handles all connections to the database.
    // Every other class that needs to talk to SQL Server uses this one.
    public class DatabaseHelper
    {
        // IMPORTANT: change "YOUR_SERVER_NAME" to your actual SQL Server instance name.
        // In SSMS, it's usually shown when you connect (e.g. "DESKTOP-ABC123\SQLEXPRESS" or just ".")
        private static string connectionString =
           @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=FlavorCraveDB;Integrated Security=True;";

        // Opens and returns a new connection
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // Runs a SELECT query and returns the results as a DataTable
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable table = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(table);
                }
            }
            return table;
        }

        // Runs an INSERT, UPDATE, or DELETE and returns how many rows were affected
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}