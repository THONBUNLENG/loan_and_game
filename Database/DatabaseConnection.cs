using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace GameHubPro.Database
{
    public class DatabaseConnection
    {
        private static DatabaseConnection? _instance;
        private static readonly object _lock = new object();
        private readonly string _connectionString;

        private DatabaseConnection()
        {
            try
            {
                var cs = ConfigurationManager.ConnectionStrings["GameHubProDB"]?.ConnectionString;
                _connectionString = string.IsNullOrWhiteSpace(cs)
                    ? "Server=(localdb)\\MSSQLLocalDB;Database=GameHubProDB;Integrated Security=True;TrustServerCertificate=True;"
                    : cs;
            }
            catch
            {
                _connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=GameHubProDB;Integrated Security=True;TrustServerCertificate=True;";
            }
        }

        public static DatabaseConnection Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        _instance ??= new DatabaseConnection();
                    }
                }
                return _instance;
            }
        }

        public string ConnectionString => _connectionString;

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return conn.State == ConnectionState.Open;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Database connection failed!\n\nError: {ex.Message}\n\nCheck your App.config connection string.",
                    "Connection Error",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }
    }
}