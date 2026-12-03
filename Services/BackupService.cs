using System.IO;
using System.IO.Compression;

namespace IconLibraryManager.Services
{
    public static class BackupService
    {
        public static void CreateBackup(string sourceDirectory, string backupFilePath)
        {
            if (Directory.Exists(sourceDirectory))
            {
                if (File.Exists(backupFilePath)) File.Delete(backupFilePath);
                ZipFile.CreateFromDirectory(sourceDirectory, backupFilePath, CompressionLevel.Optimal, false);
            }
        }

        public static void RestoreBackup(string backupFilePath, string targetDirectory)
        {
            if (File.Exists(backupFilePath))
            {
                if (Directory.Exists(targetDirectory)) Directory.Delete(targetDirectory, true);
                ZipFile.ExtractToDirectory(backupFilePath, targetDirectory);
            }
        }
    }
}