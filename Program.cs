using System;
using System.Windows.Forms;
using GameHubPro.Database;
using GameHubPro.Forms;

namespace GameHubPro
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Test database connection on startup
            if (!DatabaseConnection.Instance.TestConnection())
            {
                MessageBox.Show(
                    "Could not connect to the database.\n\n" +
                    "Please ensure:\n" +
                    "1. SQL Server LocalDB is installed\n" +
                    "2. DatabaseSetup.sql has been run\n" +
                    "3. Connection string in App.config is correct",
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
