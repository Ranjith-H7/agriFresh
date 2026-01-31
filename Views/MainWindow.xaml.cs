using Avalonia.Controls;
using Avalonia.Interactivity;
using BillingApp.Services;
using BillingApp.ViewModels;

namespace BillingApp.Views
{
    public partial class MainWindow : Window
    {
        private MainViewModel _mainViewModel;
        private PaymentTrackingViewModel _paymentViewModel;
        private ReportingViewModel _reportingViewModel;
        private StockAlertViewModel _stockViewModel;

        public MainWindow()
        {
            InitializeComponent();
            
            // Initialize database
            DatabaseService.InitializeDatabase();
            
            // Initialize view models
            _mainViewModel = new MainViewModel();
            _paymentViewModel = new PaymentTrackingViewModel();
            _reportingViewModel = new ReportingViewModel();
            _stockViewModel = new StockAlertViewModel();
            
            DataContext = _mainViewModel;
            
            // Setup auto-backup on close
            this.Closing += (s, e) => BackupService.PerformBackup();
            
            // Setup tab change handler after window is loaded
            this.Opened += MainWindow_Opened;
        }

        private void MainWindow_Opened(object? sender, System.EventArgs e)
        {
            // Setup tab change handler
            var tabControl = this.FindControl<TabControl>("MainTabControl");
            if (tabControl != null)
            {
                tabControl.SelectionChanged += TabControl_SelectionChanged;
            }
        }

        private void CustomerSearchTextBox_KeyDown(object? sender, Avalonia.Input.KeyEventArgs e)
        {
            if (e.Key == Avalonia.Input.Key.Enter)
            {
                _mainViewModel.SearchCustomerCommand.Execute(null);
            }
        }

        private void SettingsButton_Click(object? sender, RoutedEventArgs e)
        {
            // Navigate to Settings tab (last tab)
            var tabControl = this.FindControl<TabControl>("MainTabControl");
            if (tabControl != null)
            {
                tabControl.SelectedIndex = tabControl.Items.Count - 1; // Settings is the last tab
            }
        }

        private void TabControl_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (sender is TabControl tabControl)
            {
                var selectedTab = tabControl.SelectedItem as TabItem;
                if (selectedTab != null)
                {
                    var header = selectedTab.Header?.ToString();
                    if (header == "Payment Tracking")
                    {
                        _paymentViewModel.LoadPaymentData();
                    }
                    else if (header == "Reporting")
                    {
                        _reportingViewModel.LoadReports();
                    }
                }
            }
        }

        public MainViewModel MainViewModel => _mainViewModel;
        public PaymentTrackingViewModel PaymentViewModel => _paymentViewModel;
        public ReportingViewModel ReportingViewModel => _reportingViewModel;
        public StockAlertViewModel StockViewModel => _stockViewModel;
    }
}
