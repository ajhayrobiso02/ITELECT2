
using System;
using System.IO;

namespace week6_secure
{
    public static class FileHelper
    {
        private static readonly string appFolder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Week6SecureApp"
            );

        public static string SaveSetting(string setting)
        {
            Directory.CreateDirectory(appFolder);

            string filePath = Path.Combine(appFolder, "Settings.txt");

            File.WriteAllText(filePath, setting);

            return filePath;
        }
    }
}
