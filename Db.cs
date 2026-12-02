using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace janmatbharat
{
    // Helper class for ADO.NET database operations
    public static class Db
    {
        // Delegate & Event: notified whenever a vote is cast
        public delegate void VoteCastHandler(int userId, string partyShortName);
        public static event VoteCastHandler OnVoteCast;

        // Raises the OnVoteCast event if subscribers exist
        public static void RaiseVoteCast(int userId, string partyShortName)
        {
            if (OnVoteCast != null)
            {
                OnVoteCast(userId, partyShortName);
            }
        }

        // Returns a new SqlConnection using the Web.config connection string
        public static SqlConnection GetConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["JanMatDB"].ConnectionString;
            return new SqlConnection(connStr);
        }

        // Executes a query and returns the first column of the first row
        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        // Executes an INSERT, UPDATE, or DELETE query and returns affected row count
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Executes a SELECT query and returns the results as a DataTable
        public static DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
    }
}
