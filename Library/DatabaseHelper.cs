using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace Library
{
    public class DatabaseHelper
    {
        private const string ConnectionString =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=LibraryManagementDB;" +
            "Uid=root;" +
            "Pwd=;" +
            "Connect Timeout=30;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using MySqlConnection conn = GetConnection();
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static int ExecuteNonQuery(string query,
            MySqlParameter[]? parameters = null)
        {
            try
            {
                using MySqlConnection conn = GetConnection();
                conn.Open();
                using MySqlCommand cmd = new MySqlCommand(query, conn);
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("DB Error (NonQuery): " + ex.Message);
            }
        }

        public static DataTable ExecuteQuery(string query,
            MySqlParameter[]? parameters = null)
        {
            try
            {
                DataTable dt = new DataTable();
                using MySqlConnection conn = GetConnection();
                conn.Open();
                using MySqlCommand cmd = new MySqlCommand(query, conn);
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                using MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("DB Error (Query): " + ex.Message);
            }
        }

        public static object? ExecuteScalar(string query,
            MySqlParameter[]? parameters = null)
        {
            try
            {
                using MySqlConnection conn = GetConnection();
                conn.Open();
                using MySqlCommand cmd = new MySqlCommand(query, conn);
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                throw new Exception("DB Error (Scalar): " + ex.Message);
            }
        }
    }
}