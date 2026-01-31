using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using BillingApp.Data;
using System;

namespace BillingApp
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            Styles.Add(new FluentTheme());
            
            // Initialize database
            using var context = new BillingDbContext();
            context.Database.EnsureCreated();
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var mainWindow = new Views.MainWindow();
                desktop.MainWindow = mainWindow;
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
