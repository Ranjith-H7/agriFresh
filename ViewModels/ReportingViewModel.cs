using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BillingApp.Models;
using BillingApp.Data;
using BillingApp.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using System;
using System.Linq;


namespace BillingApp.ViewModels
{
    public partial class ReportingViewModel : ObservableObject
    {
        private BillingDbContext _context = new();

        [ObservableProperty]
        private ObservableCollection<Order> todaysSales = new();

        [ObservableProperty]
        private decimal todaysTotal = 0;

        [ObservableProperty]
        private decimal monthlyTax = 0;

        [ObservableProperty]
        private ObservableCollection<CustomerSalesSummary> topCustomers = new();

        [ObservableProperty]
        private ObservableCollection<ProductSalesSummary> productPerformance = new();

        public ReportingViewModel()
        {
            LoadReports();
        }

        public void LoadReports()
        {
            LoadTodaysSales();
            LoadMonthlyTax();
            LoadTopCustomers();
            LoadProductPerformance();
        }

        [RelayCommand]
        private void LoadTodaysSales()
        {
            var today = DateTime.Now.Date;
            var orders = _context.Orders
                .Include(o => o.Customer)
                .Where(o => o.OrderDate.Date == today)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            TodaysSales.Clear();
            foreach (var order in orders)
                TodaysSales.Add(order);

            TodaysTotal = orders.Sum(o => o.GrandTotal);
        }

        [RelayCommand]
        private void LoadMonthlyTax()
        {
            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            MonthlyTax = _context.Orders
                .Where(o => o.OrderDate >= startOfMonth)
                .AsEnumerable()
                .Sum(o => o.TaxAmount);
        }

        [RelayCommand]
        private void LoadTopCustomers()
        {
            var customerSales = _context.Orders
                .Include(o => o.Customer)
                .ToList()
                .GroupBy(o => o.CustomerId)
                .Select(g => new CustomerSalesSummary
                {
                    CustomerName = g.First().Customer.Name,
                    TotalOrders = g.Count(),
                    TotalAmount = g.Sum(o => o.GrandTotal)
                })
                .OrderByDescending(c => c.TotalAmount)
                .Take(5)
                .ToList();

            TopCustomers.Clear();
            foreach (var customer in customerSales)
                TopCustomers.Add(customer);
        }

        [RelayCommand]
        private void LoadProductPerformance()
        {
            var productSales = _context.OrderDetails
                .Include(od => od.Product)
                .ToList()
                .GroupBy(od => od.ProductId)
                .Select(g => new ProductSalesSummary
                {
                    ProductName = g.First().Product.Name,
                    TotalQuantity = g.Sum(od => od.Quantity),
                    TotalRevenue = g.Sum(od => od.TotalPrice)
                })
                .OrderByDescending(p => p.TotalRevenue)
                .ToList();

            ProductPerformance.Clear();
            foreach (var product in productSales)
                ProductPerformance.Add(product);
        }

        [RelayCommand]
        public async Task ExportToExcel()
        {
            var app = Avalonia.Application.Current;
            if (app?.ApplicationLifetime is not Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
                return;
            
            var mainWindow = desktop.MainWindow;
            if (mainWindow == null) return;

            var file = await mainWindow.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save Excel Report",
                DefaultExtension = "xlsx",
                SuggestedFileName = $"SalesReport_{DateTime.Now:yyyyMMdd}.xlsx",
                FileTypeChoices = new[]
                {
                    new FilePickerFileType("Excel files")
                    {
                        Patterns = new[] { "*.xlsx" }
                    }
                }
            });

            if (file != null)
            {
                try
                {
                    var filePath = file.Path.LocalPath;
                    var allOrders = _context.Orders
                        .Include(o => o.Customer)
                        .ToList();

                    ExcelExportService.ExportOrdersToExcel(allOrders, filePath);
                    // Message shown
                }
                catch (Exception ex)
                {
                    // Message shown
                }
            }
        }
    }

    public class CustomerSalesSummary
    {
        public string CustomerName { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class ProductSalesSummary
    {
        public string ProductName { get; set; } = string.Empty;
        public decimal TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
