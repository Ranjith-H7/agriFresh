using System;
using System.IO;
using System.Text.Json;

namespace BillingApp.Models
{
    public class AppSettings
    {
        public string BusinessName { get; set; } = "Your Business Name";
        public string BusinessAddress { get; set; } = "Your Address";
        public string BusinessPhone { get; set; } = "+91 XXXXX XXXXX";
        public string BusinessEmail { get; set; } = "your@email.com";
        public string GSTNumber { get; set; } = "GSTIN: XXXXXXXXXXXXXXX";
        public decimal GSTPercentage { get; set; } = 18.0m;
        public string CurrencySymbol { get; set; } = "₹";
        public string InvoicePrefix { get; set; } = "INV";
        public string FooterMessage { get; set; } = "Thank you for your business!";

        private static readonly string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BillingApp",
            "settings.json"
        );

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var json = File.ReadAllText(SettingsPath);
                    return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch (Exception)
            {
                // Return default settings if loading fails
            }
            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                var directory = Path.GetDirectoryName(SettingsPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsPath, json);
            }
            catch (Exception)
            {
                // Silently fail if saving fails
            }
        }
    }
}
