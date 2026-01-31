using BillingApp.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace BillingApp.Services
{
    public class DatabaseService
    {
        public static void InitializeDatabase()
        {
            using var context = new BillingDbContext();
            context.Database.EnsureCreated();
        }

        public static string GetDatabasePath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BillingApp",
                "billing.db"
            );
        }
    }
}
