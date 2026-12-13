
using System;
using System.IO;
using System.Windows.Forms;

namespace week6_secure
{
    public static class LogHelper
    {
        public static void WriteLog(string level, string message)
        {
            try
            {
                string appFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Week6SecureApp"
                );

                Directory.CreateDirectory(appFolder);

                string logPath = Path.Combine(appFolder, "Week6_Log.txt");

                string logEntry =
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                    " | " + level +
                    " | Version " + Application.ProductVersion +
                    " | " + message +
                    Environment.NewLine;

                File.AppendAllText(logPath, logEntry);
            }
            catch (IOException)
            {
                // Avoid interrupting the application if logging fails.
            }
            catch (UnauthorizedAccessException)
            {
                // Avoid interrupting the application if access is denied.
            }
        }
    }
}
