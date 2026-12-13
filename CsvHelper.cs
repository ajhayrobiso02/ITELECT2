
using System;
using System.IO;
using System.Text;

namespace week6_secure
{
    public static class CsvHelper
    {
        public static string ExportReport(string username, string status)
        {
            string appFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Week6SecureApp"
            );

            Directory.CreateDirectory(appFolder);

            string filePath = Path.Combine(appFolder, "Week6_Report.csv");

            string csvContent =
                "Username,Status" + Environment.NewLine +
                EscapeCsv(username) + "," +
                EscapeCsv(status) + Environment.NewLine;

            File.WriteAllText(filePath, csvContent, Encoding.UTF8);

            return filePath;
        }

        private static string EscapeCsv(string value)
        {
            if (value == null)
                value = "";

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
