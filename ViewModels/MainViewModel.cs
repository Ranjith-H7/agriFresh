using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BillingApp.Models;
using BillingApp.Data;
using BillingApp.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using Avalonia.Controls;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.IO;
using System.Text;

namespace BillingApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private BillingDbContext _context = new();

        [ObservableProperty]
        private ObservableCollection<Customer> customers = new();

        [ObservableProperty]
        private ObservableCollection<Customer> filteredCustomers = new();

        [ObservableProperty]
        private ObservableCollection<Product> products = new();

        [ObservableProperty]
        private ObservableCollection<Order> orders = new();

        [ObservableProperty]
        private ObservableCollection<Order> recentOrders = new();

        [ObservableProperty]
        private ObservableCollection<Order> filteredOrders = new();

        [ObservableProperty]
        private Customer? selectedCustomer;

        [ObservableProperty]
        private Customer? filterCustomer;

        [ObservableProperty]
        private Product? selectedProduct;

        [ObservableProperty]
        private string customerSearchText = string.Empty;

        [ObservableProperty]
        private ObservableCollection<OrderDetail> currentOrderItems = new();

        [ObservableProperty]
        private decimal currentOrderTotal = 0;

        [ObservableProperty]
        private decimal currentOrderTax = 0;

        [ObservableProperty]
        private decimal currentOrderGrandTotal = 0;

        [ObservableProperty]
        private object? selectedPaymentStatus;

        [ObservableProperty]
        private decimal paidAmount = 0;

        partial void OnPaidAmountChanged(decimal value)
        {
            // Prevent negative values
            if (value < 0)
            {
                PaidAmount = 0;
            }
        }

        [ObservableProperty]
        private AppSettings settings = new();

        [ObservableProperty]
        private string businessName = "Billing Application";

        [ObservableProperty]
        private string gstLabel = "GST (18%):";

        // Filter date properties for calendar - default to today
        [ObservableProperty]
        private DateTime? filterFromDate = DateTime.Today;

        [ObservableProperty]
        private DateTime? filterToDate = DateTime.Today;

        // Filtered orders by payment status
        [ObservableProperty]
        private ObservableCollection<Order> pendingOrders = new();

        [ObservableProperty]
        private ObservableCollection<Order> paidOrders = new();

        [ObservableProperty]
        private ObservableCollection<Order> partialOrders = new();

        // Dashboard statistics
        [ObservableProperty]
        private decimal totalRevenue = 0;

        [ObservableProperty]
        private decimal totalPending = 0;

        [ObservableProperty]
        private int totalOrders = 0;

        [ObservableProperty]
        private int totalCustomers = 0;

        [ObservableProperty]
        private int totalProducts = 0;

        [ObservableProperty]
        private decimal todayRevenue = 0;

        [ObservableProperty]
        private int todayOrders = 0;

        [ObservableProperty]
        private ObservableCollection<string> csvFiles = new();

        [ObservableProperty]
        private string? selectedCsvFile;

        [ObservableProperty]
        private string csvPreviewContent = string.Empty;

        // Calculator
        [ObservableProperty]
        private string calculatorDisplay = "0";

        [ObservableProperty]
        private string calculatorExpression = "";

        private decimal _calcFirstNumber = 0;
        private string _calcOperator = "";
        private bool _calcNewNumber = true;

        // Notepad - manual save only
        [ObservableProperty]
        private string notepadText = "";

        [ObservableProperty]
        private ObservableCollection<NoteItem> savedNotes = new();

        public MainViewModel()
        {
            Settings = AppSettings.Load();
            BusinessName = Settings.BusinessName;
            GstLabel = $"GST ({Settings.GSTPercentage}%):";
            LoadData();
            LoadDashboardStats();
            LoadCsvFiles();
            LoadNotepad();
        }

        public void LoadData()
        {
            _context = new BillingDbContext();
            
            Customers.Clear();
            FilteredCustomers.Clear();
            Products.Clear();
            Orders.Clear();
            RecentOrders.Clear();
            FilteredOrders.Clear();
            PendingOrders.Clear();
            PaidOrders.Clear();
            PartialOrders.Clear();

            foreach (var customer in _context.Customers.OrderBy(c => c.Name))
            {
                Customers.Add(customer);
                FilteredCustomers.Add(customer);
            }

            foreach (var product in _context.Products.Where(p => p.IsActive).OrderBy(p => p.Name))
                Products.Add(product);

            var allOrders = _context.Orders
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderDate)
                .Take(100)
                .ToList();

            foreach (var order in allOrders)
            {
                Orders.Add(order);
                FilteredOrders.Add(order);
                
                // Populate status-specific collections
                switch (order.PaymentStatus)
                {
                    case "Pending":
                        PendingOrders.Add(order);
                        break;
                    case "Paid":
                        PaidOrders.Add(order);
                        break;
                    case "Partial":
                        PartialOrders.Add(order);
                        break;
                }
            }

            foreach (var order in allOrders.Take(10))
                RecentOrders.Add(order);

            // Select first customer by default (Antodary)
            if (SelectedCustomer == null && Customers.Count > 0)
            {
                SelectedCustomer = Customers.FirstOrDefault(c => c.Name.Contains("Antodary")) ?? Customers.First();
            }
        }

        partial void OnFilterCustomerChanged(Customer? value)
        {
            FilteredOrders.Clear();
            var ordersToShow = value == null
                ? _context.Orders.Include(o => o.Customer).OrderByDescending(o => o.OrderDate).Take(100).ToList()
                : _context.Orders.Include(o => o.Customer).Where(o => o.CustomerId == value.Id).OrderByDescending(o => o.OrderDate).ToList();

            foreach (var order in ordersToShow)
                FilteredOrders.Add(order);
        }

        [RelayCommand]
        private void ClearFilter()
        {
            FilterCustomer = null;
            FilterFromDate = DateTime.Today;
            FilterToDate = DateTime.Today;
            
            // Reload all orders and populate status collections
            FilteredOrders.Clear();
            PendingOrders.Clear();
            PaidOrders.Clear();
            PartialOrders.Clear();
            
            var allOrders = _context.Orders
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderDate)
                .Take(100)
                .ToList();
            
            foreach (var order in allOrders)
            {
                FilteredOrders.Add(order);
                switch (order.PaymentStatus)
                {
                    case "Pending":
                        PendingOrders.Add(order);
                        break;
                    case "Paid":
                        PaidOrders.Add(order);
                        break;
                    case "Partial":
                        PartialOrders.Add(order);
                        break;
                }
            }
        }

        [RelayCommand]
        private void FilterCustomers()
        {
            FilteredCustomers.Clear();
            
            if (string.IsNullOrWhiteSpace(CustomerSearchText))
            {
                foreach (var customer in Customers)
                    FilteredCustomers.Add(customer);
                return;
            }

            var searchTerm = CustomerSearchText.ToLower();
            var filtered = Customers.Where(c =>
                c.Name.ToLower().Contains(searchTerm) ||
                (c.Phone != null && c.Phone.ToLower().Contains(searchTerm)) ||
                (c.Location != null && c.Location.ToLower().Contains(searchTerm)));

            foreach (var customer in filtered)
                FilteredCustomers.Add(customer);
        }

        [RelayCommand]
        private void ClearCustomerFilter()
        {
            CustomerSearchText = string.Empty;
            FilteredCustomers.Clear();
            foreach (var customer in Customers)
                FilteredCustomers.Add(customer);
        }

        [RelayCommand]
        private void SearchCustomer()
        {
            if (string.IsNullOrWhiteSpace(CustomerSearchText))
            {
                LoadData();
                return;
            }

            var searchTerm = CustomerSearchText.ToLower();
            var foundCustomer = Customers.FirstOrDefault(c =>
                c.Name.ToLower().Contains(searchTerm) ||
                (c.Phone != null && c.Phone.Contains(searchTerm)));

            if (foundCustomer != null)
            {
                SelectedCustomer = foundCustomer;
            }
        }

        [RelayCommand]
        private async Task AddCustomer()
        {
            var mainWindow = GetMainWindow();
            if (mainWindow == null) return;
            
            var dialog = new Views.CustomerDialog();
            var result = await dialog.ShowDialog<bool?>(mainWindow) ?? false;
            if (result && dialog.Customer != null)
            {
                LoadData();
                SelectedCustomer = Customers.FirstOrDefault(c => c.Id == dialog.Customer.Id);
            }
        }

        [RelayCommand]
        private async Task EditCustomer()
        {
            if (SelectedCustomer == null) return;
            await EditCustomerById(SelectedCustomer);
        }

        [RelayCommand]
        private async Task EditCustomerById(Customer customer)
        {
            if (customer == null) return;
            
            var mainWindow = GetMainWindow();
            if (mainWindow == null) return;
            
            var dialog = new Views.CustomerDialog(customer);
            var result = await dialog.ShowDialog<bool?>(mainWindow) ?? false;
            if (result)
            {
                LoadData();
            }
        }

        [RelayCommand]
        private async Task DeleteCustomer(Customer customer)
        {
            if (customer == null) return;
            
            var mainWindow = GetMainWindow();
            if (mainWindow == null) return;
            
            // Show confirmation dialog
            var confirmDialog = new Views.ConfirmDialog($"Are you sure you want to delete customer '{customer.Name}'?");
            var confirmed = await confirmDialog.ShowDialog<bool?>(mainWindow) ?? false;
            if (!confirmed) return;
            
            try
            {
                var hasOrders = _context.Orders.Any(o => o.CustomerId == customer.Id);
                if (hasOrders)
                {
                    // Can't delete customer with orders - show message
                    return;
                }

                _context.Customers.Remove(customer);
                _context.SaveChanges();
                LoadData();
            }
            catch (Exception)
            {
                // Handle error
            }
        }

        [RelayCommand]
        private async Task AddProduct()
        {
            var mainWindow = GetMainWindow();
            if (mainWindow == null) return;
            
            var dialog = new Views.ProductDialog();
            var result = await dialog.ShowDialog<bool?>(mainWindow) ?? false;
            if (result)
            {
                LoadData();
            }
        }

        [RelayCommand]
        private async Task EditProductById(Product product)
        {
            if (product == null) return;
            
            var mainWindow = GetMainWindow();
            if (mainWindow == null) return;
            
            var dialog = new Views.ProductDialog(product);
            var result = await dialog.ShowDialog<bool?>(mainWindow) ?? false;
            if (result)
            {
                LoadData();
            }
        }

        [RelayCommand]
        private async Task DeleteProduct(Product product)
        {
            if (product == null) return;
            
            var mainWindow = GetMainWindow();
            if (mainWindow == null) return;
            
            // Show confirmation dialog
            var confirmDialog = new Views.ConfirmDialog($"Are you sure you want to delete product '{product.Name}'?");
            var confirmed = await confirmDialog.ShowDialog<bool?>(mainWindow) ?? false;
            if (!confirmed) return;
            
            try
            {
                var hasOrders = _context.OrderDetails.Any(od => od.ProductId == product.Id);
                if (hasOrders)
                {
                    // Soft delete - just mark as inactive
                    product.IsActive = false;
                    _context.SaveChanges();
                }
                else
                {
                    _context.Products.Remove(product);
                    _context.SaveChanges();
                }
                LoadData();
            }
            catch (Exception)
            {
                // Handle error
            }
        }

        [RelayCommand]
        private void AddProductToOrder(Product product)
        {
            if (product == null) return;

            var existingItem = CurrentOrderItems.FirstOrDefault(i => i.ProductId == product.Id);
            if (existingItem != null)
            {
                existingItem.Quantity += 1;
                existingItem.TotalPrice = existingItem.Quantity * existingItem.UnitPrice;
            }
            else
            {
                var orderDetail = new OrderDetail
                {
                    ProductId = product.Id,
                    Product = product,
                    Quantity = 1,
                    UnitPrice = product.Price,
                    TotalPrice = product.Price
                };
                CurrentOrderItems.Add(orderDetail);
            }

            Recalculate();
        }

        [RelayCommand]
        private void RemoveOrderItem(OrderDetail item)
        {
            CurrentOrderItems.Remove(item);
            Recalculate();
        }

        [RelayCommand]
        private void IncreaseQuantity(OrderDetail item)
        {
            if (item == null) return;
            item.Quantity += 1;
            item.TotalPrice = item.Quantity * item.UnitPrice;
            Recalculate();
        }

        [RelayCommand]
        private void DecreaseQuantity(OrderDetail item)
        {
            if (item == null) return;
            if (item.Quantity > 1)
            {
                item.Quantity -= 1;
                item.TotalPrice = item.Quantity * item.UnitPrice;
                Recalculate();
            }
            else
            {
                // Remove item if quantity would be 0
                CurrentOrderItems.Remove(item);
                Recalculate();
            }
        }

        [RelayCommand]
        private async Task EditPayment(Order order)
        {
            if (order == null) return;
            
            var mainWindow = GetMainWindow();
            if (mainWindow == null) return;
            
            var dialog = new Views.PaymentDialog(order);
            var result = await dialog.ShowDialog<bool?>(mainWindow) ?? false;
            
            if (result)
            {
                try
                {
                    // Update order in database
                    var dbOrder = _context.Orders.Find(order.Id);
                    if (dbOrder != null)
                    {
                        dbOrder.PaidAmount = dialog.PaymentAmount;
                        dbOrder.PaymentStatus = dialog.PaymentStatus;
                        _context.SaveChanges();
                        
                        // Update customer total due
                        var customer = _context.Customers.Find(dbOrder.CustomerId);
                        if (customer != null)
                        {
                            customer.TotalDue = _context.Orders
                                .Where(o => o.CustomerId == customer.Id && o.PaymentStatus != "Paid")
                                .AsEnumerable()
                                .Sum(o => o.GrandTotal - o.PaidAmount);
                            _context.SaveChanges();
                        }
                        
                        // Reload data to reflect changes
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error updating payment: {ex.Message}");
                }
            }
        }

        [RelayCommand]
        private void Recalculate()
        {
            // Update each item's total based on quantity and unit price
            foreach (var item in CurrentOrderItems)
            {
                item.TotalPrice = item.Quantity * item.UnitPrice;
            }

            CurrentOrderTotal = CurrentOrderItems.Sum(i => i.TotalPrice);
            CurrentOrderTax = CurrentOrderTotal * (Settings.GSTPercentage / 100m);
            CurrentOrderGrandTotal = CurrentOrderTotal + CurrentOrderTax;
            
            // Notify UI of changes
            OnPropertyChanged(nameof(CurrentOrderItems));
        }

        [RelayCommand]
        private void ClearOrder()
        {
            CurrentOrderItems.Clear();
            Recalculate();
            PaidAmount = 0;
        }

        [RelayCommand]
        private async Task SaveBill()
        {
            await CreateOrder(false);
        }

        [RelayCommand]
        private async Task SaveAndPrint()
        {
            await CreateOrder(true);
        }

        private async Task CreateOrder(bool printAfterSave)
        {
            if (SelectedCustomer == null)
            {
                // Show message: Please select a customer first
                return;
            }

            if (CurrentOrderItems.Count == 0)
            {
                // Show message: Please add at least one item
                return;
            }

            try
            {
                // Recalculate to ensure totals are correct
                Recalculate();

                var paymentStatus = "Pending";
                if (SelectedPaymentStatus is ComboBoxItem paymentItem)
                {
                    paymentStatus = paymentItem.Content?.ToString() ?? "Pending";
                }

                var order = new Order
                {
                    CustomerId = SelectedCustomer.Id,
                    OrderDate = DateTime.Now,
                    TotalAmount = CurrentOrderTotal,
                    TaxAmount = CurrentOrderTax,
                    GrandTotal = CurrentOrderGrandTotal,
                    PaymentStatus = paymentStatus,
                    PaidAmount = PaidAmount
                };

                _context.Orders.Add(order);
                _context.SaveChanges();

                foreach (var item in CurrentOrderItems)
                {
                    var newItem = new OrderDetail
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.TotalPrice
                    };
                    _context.OrderDetails.Add(newItem);

                    // Update stock
                    var product = _context.Products.Find(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity -= item.Quantity;
                    }
                }

                _context.SaveChanges();

                // Update customer total due
                var customer = _context.Customers.Find(SelectedCustomer.Id);
                if (customer != null)
                {
                    customer.TotalDue = _context.Orders
                        .Where(o => o.CustomerId == customer.Id && o.PaymentStatus != "Paid")
                        .AsEnumerable()
                        .Sum(o => o.GrandTotal - o.PaidAmount);
                    _context.SaveChanges();
                }

                if (printAfterSave)
                {
                    // Generate and print invoice
                    var invoicePath = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        "BillingApp_Invoices",
                        $"Invoice_{order.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                    );

                    Directory.CreateDirectory(Path.GetDirectoryName(invoicePath)!);
                    InvoiceService.GenerateInvoice(order, invoicePath);
                    PlatformService.OpenFile(invoicePath);
                }

                // Reset order
                CurrentOrderItems.Clear();
                Recalculate();
                PaidAmount = 0;

                LoadData();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating order: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task PrintInvoice(Order order)
        {
            if (order == null) return;
            
            try
            {
                var invoicePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Invoices",
                    $"Invoice_{order.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                );

                Directory.CreateDirectory(Path.GetDirectoryName(invoicePath)!);
                InvoiceService.GenerateInvoice(order, invoicePath);
                PlatformService.OpenFile(invoicePath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error printing invoice: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task OpenSettings()
        {
            // Settings are in the Settings tab, this just ensures they're loaded
            Settings = AppSettings.Load();
            OnPropertyChanged(nameof(Settings));
        }

        [RelayCommand]
        private void SaveSettings()
        {
            Settings.Save();
            BusinessName = Settings.BusinessName;
            GstLabel = $"GST ({Settings.GSTPercentage}%):";
            Recalculate();
        }

        private Window? GetMainWindow()
        {
            var app = Avalonia.Application.Current;
            if (app?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            {
                return desktop.MainWindow;
            }
            return null;
        }

        public void RefreshData()
        {
            LoadData();
        }

        // Filter orders by date and customer
        [RelayCommand]
        private void FilterOrders()
        {
            FilteredOrders.Clear();

            var query = _context.Orders.Include(o => o.Customer).AsQueryable();

            if (FilterFromDate.HasValue)
            {
                var fromDate = FilterFromDate.Value.Date;
                query = query.Where(o => o.OrderDate >= fromDate);
            }

            if (FilterToDate.HasValue)
            {
                var toDate = FilterToDate.Value.Date.AddDays(1);
                query = query.Where(o => o.OrderDate < toDate);
            }

            if (FilterCustomer != null)
            {
                query = query.Where(o => o.CustomerId == FilterCustomer.Id);
            }

            var results = query.OrderByDescending(o => o.OrderDate).Take(500).ToList();

            // Clear all collections
            FilteredOrders.Clear();
            PendingOrders.Clear();
            PaidOrders.Clear();
            PartialOrders.Clear();

            foreach (var order in results)
            {
                FilteredOrders.Add(order);
                
                // Add to status-specific collections
                switch (order.PaymentStatus)
                {
                    case "Pending":
                        PendingOrders.Add(order);
                        break;
                    case "Paid":
                        PaidOrders.Add(order);
                        break;
                    case "Partial":
                        PartialOrders.Add(order);
                        break;
                }
            }
        }

        // Load dashboard statistics
        private void LoadDashboardStats()
        {
            try
            {
                var allOrders = _context.Orders.Include(o => o.Customer).ToList();
                var today = DateTime.Today;
                
                TotalOrders = allOrders.Count;
                TotalRevenue = allOrders.Sum(o => o.PaidAmount);
                TotalPending = allOrders.Sum(o => o.GrandTotal - o.PaidAmount);
                TotalCustomers = _context.Customers.Count();
                TotalProducts = _context.Products.Count(p => p.IsActive);
                
                var todayOrdersList = allOrders.Where(o => o.OrderDate.Date == today).ToList();
                TodayOrders = todayOrdersList.Count;
                TodayRevenue = todayOrdersList.Sum(o => o.PaidAmount);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading dashboard stats: {ex.Message}");
            }
        }

        // Load CSV files from exports folder
        private void LoadCsvFiles()
        {
            try
            {
                CsvFiles.Clear();
                var exportsPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Exports"
                );
                
                if (Directory.Exists(exportsPath))
                {
                    var files = Directory.GetFiles(exportsPath, "*.csv")
                        .OrderByDescending(f => File.GetLastWriteTime(f))
                        .Take(20);
                    
                    foreach (var file in files)
                    {
                        CsvFiles.Add(Path.GetFileName(file));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading CSV files: {ex.Message}");
            }
        }

        // Preview selected CSV file
        partial void OnSelectedCsvFileChanged(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                CsvPreviewContent = string.Empty;
                return;
            }

            try
            {
                var filePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Exports",
                    value
                );

                if (File.Exists(filePath))
                {
                    var lines = File.ReadAllLines(filePath).Take(20);
                    CsvPreviewContent = string.Join("\n", lines);
                    if (File.ReadAllLines(filePath).Length > 20)
                    {
                        CsvPreviewContent += "\n... (more rows)";
                    }
                }
            }
            catch (Exception ex)
            {
                CsvPreviewContent = $"Error loading file: {ex.Message}";
            }
        }

        [RelayCommand]
        private void RefreshDashboard()
        {
            LoadDashboardStats();
            LoadCsvFiles();
        }

        [RelayCommand]
        private void OpenCsvFile()
        {
            if (string.IsNullOrEmpty(SelectedCsvFile)) return;
            
            try
            {
                var filePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Exports",
                    SelectedCsvFile
                );

                if (File.Exists(filePath))
                {
                    PlatformService.OpenFile(filePath);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error opening file: {ex.Message}");
            }
        }

        [RelayCommand]
        private void OpenExportsFolder()
        {
            try
            {
                var folderPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Exports"
                );
                
                Directory.CreateDirectory(folderPath);
                PlatformService.OpenFile(folderPath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error opening folder: {ex.Message}");
            }
        }

        // Export customers to CSV
        [RelayCommand]
        private void ExportCustomersCsv()
        {
            try
            {
                var exportPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Exports",
                    $"Customers_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                );

                Directory.CreateDirectory(Path.GetDirectoryName(exportPath)!);

                var sb = new StringBuilder();
                sb.AppendLine("ID,Name,Phone,Location,TotalDue");

                foreach (var customer in Customers)
                {
                    sb.AppendLine($"{customer.Id},\"{customer.Name}\",\"{customer.Phone}\",\"{customer.Location}\",{customer.TotalDue:0.00}");
                }

                File.WriteAllText(exportPath, sb.ToString());
                PlatformService.OpenFile(exportPath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting customers: {ex.Message}");
            }
        }

        // Export products to CSV
        [RelayCommand]
        private void ExportProductsCsv()
        {
            try
            {
                var exportPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Exports",
                    $"Products_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                );

                Directory.CreateDirectory(Path.GetDirectoryName(exportPath)!);

                var sb = new StringBuilder();
                sb.AppendLine("ID,Name,Unit,Price,StockQuantity,IsActive");

                foreach (var product in Products)
                {
                    sb.AppendLine($"{product.Id},\"{product.Name}\",\"{product.Unit}\",{product.Price:0.00},{product.StockQuantity:0.00},{product.IsActive}");
                }

                File.WriteAllText(exportPath, sb.ToString());
                PlatformService.OpenFile(exportPath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting products: {ex.Message}");
            }
        }

        // Export orders to CSV
        [RelayCommand]
        private void ExportOrdersCsv()
        {
            try
            {
                var exportPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Exports",
                    $"Orders_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                );

                Directory.CreateDirectory(Path.GetDirectoryName(exportPath)!);

                var sb = new StringBuilder();
                sb.AppendLine("BillNo,Date,Customer,Total,Tax,GrandTotal,PaidAmount,DueAmount,PaymentStatus");

                foreach (var order in FilteredOrders)
                {
                    var dueAmount = order.GrandTotal - order.PaidAmount;
                    sb.AppendLine($"{order.Id},{order.OrderDate:yyyy-MM-dd HH:mm},\"{order.Customer?.Name}\",{order.TotalAmount:0.00},{order.TaxAmount:0.00},{order.GrandTotal:0.00},{order.PaidAmount:0.00},{dueAmount:0.00},\"{order.PaymentStatus}\"");
                }

                File.WriteAllText(exportPath, sb.ToString());
                PlatformService.OpenFile(exportPath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting orders: {ex.Message}");
            }
        }

        // Export all filtered orders as PDF
        [RelayCommand]
        private void ExportOrdersPdf()
        {
            try
            {
                foreach (var order in FilteredOrders)
                {
                    var invoicePath = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        "BillingApp_Exports",
                        "Invoices",
                        $"Invoice_{order.Id}.pdf"
                    );

                    Directory.CreateDirectory(Path.GetDirectoryName(invoicePath)!);
                    InvoiceService.GenerateInvoice(order, invoicePath);
                }

                // Open the folder
                var folderPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Exports",
                    "Invoices"
                );
                PlatformService.OpenFile(folderPath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting PDFs: {ex.Message}");
            }
        }

        // Export all data to CSV
        [RelayCommand]
        private void ExportAllCsv()
        {
            ExportCustomersCsv();
            ExportProductsCsv();
            
            // Export all orders
            var allOrders = _context.Orders.Include(o => o.Customer).OrderByDescending(o => o.OrderDate).ToList();
            try
            {
                var exportPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Exports",
                    $"AllOrders_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                );

                Directory.CreateDirectory(Path.GetDirectoryName(exportPath)!);

                var sb = new StringBuilder();
                sb.AppendLine("BillNo,Date,Customer,Total,Tax,GrandTotal,PaidAmount,DueAmount,PaymentStatus");

                foreach (var order in allOrders)
                {
                    var dueAmount = order.GrandTotal - order.PaidAmount;
                    sb.AppendLine($"{order.Id},{order.OrderDate:yyyy-MM-dd HH:mm},\"{order.Customer?.Name}\",{order.TotalAmount:0.00},{order.TaxAmount:0.00},{order.GrandTotal:0.00},{order.PaidAmount:0.00},{dueAmount:0.00},\"{order.PaymentStatus}\"");
                }

                File.WriteAllText(exportPath, sb.ToString());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting all orders: {ex.Message}");
            }

            // Open the exports folder
            var folderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "BillingApp_Exports"
            );
            PlatformService.OpenFile(folderPath);
        }

        // ==================== CALCULATOR ====================
        
        [RelayCommand]
        private void CalcNumber(string number)
        {
            if (_calcNewNumber)
            {
                CalculatorDisplay = number;
                _calcNewNumber = false;
            }
            else
            {
                if (CalculatorDisplay == "0" && number != ".")
                    CalculatorDisplay = number;
                else
                    CalculatorDisplay += number;
            }
        }

        [RelayCommand]
        private void CalcDecimal()
        {
            if (_calcNewNumber)
            {
                CalculatorDisplay = "0.";
                _calcNewNumber = false;
            }
            else if (!CalculatorDisplay.Contains("."))
            {
                CalculatorDisplay += ".";
            }
        }

        [RelayCommand]
        private void CalcOperator(string op)
        {
            if (decimal.TryParse(CalculatorDisplay, out decimal num))
            {
                if (!string.IsNullOrEmpty(_calcOperator) && !_calcNewNumber)
                {
                    CalcEquals();
                    _calcFirstNumber = decimal.TryParse(CalculatorDisplay, out decimal result) ? result : 0;
                }
                else
                {
                    _calcFirstNumber = num;
                }
                
                _calcOperator = op;
                CalculatorExpression = $"{_calcFirstNumber} {op}";
                _calcNewNumber = true;
            }
        }

        [RelayCommand]
        private void CalcEquals()
        {
            if (string.IsNullOrEmpty(_calcOperator)) return;
            
            if (decimal.TryParse(CalculatorDisplay, out decimal secondNumber))
            {
                decimal result = 0;
                switch (_calcOperator)
                {
                    case "+":
                        result = _calcFirstNumber + secondNumber;
                        break;
                    case "-":
                        result = _calcFirstNumber - secondNumber;
                        break;
                    case "×":
                        result = _calcFirstNumber * secondNumber;
                        break;
                    case "÷":
                        result = secondNumber != 0 ? _calcFirstNumber / secondNumber : 0;
                        break;
                }
                
                CalculatorExpression = $"{_calcFirstNumber} {_calcOperator} {secondNumber} =";
                CalculatorDisplay = result.ToString("G");
                _calcOperator = "";
                _calcNewNumber = true;
            }
        }

        [RelayCommand]
        private void CalcClear()
        {
            CalculatorDisplay = "0";
            CalculatorExpression = "";
            _calcFirstNumber = 0;
            _calcOperator = "";
            _calcNewNumber = true;
        }

        [RelayCommand]
        private void CalcBackspace()
        {
            if (CalculatorDisplay.Length > 1)
                CalculatorDisplay = CalculatorDisplay.Substring(0, CalculatorDisplay.Length - 1);
            else
                CalculatorDisplay = "0";
        }

        // ==================== NOTEPAD ====================
        
        private void LoadNotepad()
        {
            try
            {
                var notepadPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Notes.json"
                );
                
                if (File.Exists(notepadPath))
                {
                    var json = File.ReadAllText(notepadPath);
                    var notes = System.Text.Json.JsonSerializer.Deserialize<List<NoteItem>>(json);
                    if (notes != null)
                    {
                        SavedNotes = new ObservableCollection<NoteItem>(notes.OrderByDescending(n => n.SavedAt));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading notes: {ex.Message}");
            }
        }

        private void SaveNotesToFile()
        {
            try
            {
                var notepadPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BillingApp_Notes.json"
                );
                
                var json = System.Text.Json.JsonSerializer.Serialize(SavedNotes.ToList());
                File.WriteAllText(notepadPath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving notes: {ex.Message}");
            }
        }

        [RelayCommand]
        private void SaveNotepad()
        {
            if (string.IsNullOrWhiteSpace(NotepadText)) return;
            
            var note = new NoteItem
            {
                Id = SavedNotes.Count > 0 ? SavedNotes.Max(n => n.Id) + 1 : 1,
                Text = NotepadText.Trim(),
                SavedAt = DateTime.Now
            };
            
            SavedNotes.Insert(0, note);
            SaveNotesToFile();
            NotepadText = "";
        }

        [RelayCommand]
        private void DeleteNote(NoteItem note)
        {
            if (note != null)
            {
                SavedNotes.Remove(note);
                SaveNotesToFile();
            }
        }

        [RelayCommand]
        private void ClearAllNotes()
        {
            SavedNotes.Clear();
            SaveNotesToFile();
        }
    }
}

// Note item class for saved notes
public class NoteItem
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public DateTime SavedAt { get; set; }
    public string FormattedDate => SavedAt.ToString("dd/MM/yyyy HH:mm");
}
