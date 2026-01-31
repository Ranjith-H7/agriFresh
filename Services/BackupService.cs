using System;
using System.IO;
using System.Linq;

namespace BillingApp.Services
{
    public class BackupService
    {
        public static void PerformBackup()
        {
            try
            {
                var dbPath = DatabaseService.GetDatabasePath();
                if (!File.Exists(dbPath))
                    return;

                var backupDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Backups"
                );

                if (!Directory.Exists(backupDir))
                {
                    Directory.CreateDirectory(backupDir);
                }

                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var backupPath = Path.Combine(backupDir, $"billing_backup_{timestamp}.db");

                File.Copy(dbPath, backupPath, true);

                // Keep only last 30 backups
                var backupFiles = Directory.GetFiles(backupDir, "billing_backup_*.db")
                    .OrderByDescending(f => File.GetCreationTime(f))
                    .Skip(30);

                foreach (var oldBackup in backupFiles)
                {
                    File.Delete(oldBackup);
                }

                // Try to copy to OneDrive if available (Windows) or iCloud Drive (macOS)
                var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                var cloudDrivePath = Path.Combine(userProfile, "OneDrive", "BillingApp_Backups");
                
                // Check for macOS iCloud Drive
                if (!Directory.Exists(Path.GetDirectoryName(cloudDrivePath)))
                {
                    cloudDrivePath = Path.Combine(userProfile, "Library", "Mobile Documents", "com~apple~CloudDocs", "BillingApp_Backups");
                }

                if (Directory.Exists(Path.GetDirectoryName(cloudDrivePath)))
                {
                    if (!Directory.Exists(cloudDrivePath))
                    {
                        Directory.CreateDirectory(cloudDrivePath);
                    }
                    var cloudBackup = Path.Combine(cloudDrivePath, $"billing_backup_{timestamp}.db");
                    File.Copy(dbPath, cloudBackup, true);
                }
            }
            catch (Exception ex)
            {
                // Log error but don't crash the app
                System.Diagnostics.Debug.WriteLine($"Backup failed: {ex.Message}");
            }
        }
    }
}
