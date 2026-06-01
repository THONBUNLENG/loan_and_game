using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace GameHubPro.Helpers
{
    public static class ExportHelper
    {
        public static void ExportToCSV(DataTable dt, string defaultFileName = "export.csv")
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = defaultFileName,
                Title = "Export to CSV"
            };

            if (dlg.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();

            // Headers
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sb.Append(dt.Columns[i].ColumnName);
                if (i < dt.Columns.Count - 1) sb.Append(",");
            }
            sb.AppendLine();

            // Rows
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string val = row[i]?.ToString() ?? "";
                    if (val.Contains(",") || val.Contains("\"") || val.Contains("\n"))
                        val = $"\"{val.Replace("\"", "\"\"")}\"";
                    sb.Append(val);
                    if (i < dt.Columns.Count - 1) sb.Append(",");
                }
                sb.AppendLine();
            }

            File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show($"Exported successfully to:\n{dlg.FileName}", "Export Complete",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void PrintDataGridView(DataGridView dgv, string title)
        {
            var pd = new PrintDialog();
            if (pd.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Print functionality requires additional setup with PrintDocument.\nPlease export to CSV and print from Excel.",
                    "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
