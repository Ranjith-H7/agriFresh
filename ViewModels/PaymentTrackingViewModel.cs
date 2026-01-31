using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BillingApp.Models;
using BillingApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Controls;
using System;
using System.Linq;


namespace BillingApp.ViewModels
{
    public partial class PaymentTrackingViewModel : ObservableObject
    {
        private BillingDbContext _context = new();

        [ObservableProperty]
        private ObservableCollection<Order> pendingOrders = new();

        [ObservableProperty]
        private ObservableCollection<Order> overdueOrders7Days = new();

        [ObservableProperty]
        private ObservableCollection<Order> overdueOrders15Days = new();

        [ObservableProperty]
        private ObservableCollection<Order> overdueOrders30Days = new();

        public PaymentTrackingViewModel()
        {
            LoadPaymentData();
        }

        public void LoadPaymentData()
        {
            var today = DateTime.Now.Date;
            var orders = _context.Orders
                .Include(o => o.Customer)
                .Where(o => o.PaymentStatus != "Paid")
                .ToList();

            PendingOrders.Clear();
            OverdueOrders7Days.Clear();
            OverdueOrders15Days.Clear();
            OverdueOrders30Days.Clear();

            foreach (var order in orders)
            {
                var daysPending = (today - order.OrderDate.Date).Days;
                var balanceDue = order.GrandTotal - order.PaidAmount;

                if (balanceDue <= 0) continue;

                if (daysPending >= 30)
                {
                    OverdueOrders30Days.Add(order);
                }
                else if (daysPending >= 15)
                {
                    OverdueOrders15Days.Add(order);
                }
                else if (daysPending >= 7)
                {
                    OverdueOrders7Days.Add(order);
                }
                else
                {
                    PendingOrders.Add(order);
                }
            }
        }

        [RelayCommand]
        public async Task RecordPayment(Order order)
        {
            var app = Avalonia.Application.Current;
            if (app?.ApplicationLifetime is not Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
                return;
            
            var mainWindow = desktop.MainWindow;
            if (mainWindow == null) return;
            
            var dialog = new Views.PaymentDialog(order);
            var result = await dialog.ShowDialog<bool?>(mainWindow) ?? false;
            
            if (result)
            {
                try
                {
                    order.PaidAmount += dialog.PaymentAmount;
                    if (order.PaidAmount >= order.GrandTotal)
                    {
                        order.PaymentStatus = "Paid";
                        order.PaidAmount = order.GrandTotal;
                    }
                    else if (order.PaidAmount > 0)
                    {
                        order.PaymentStatus = "Partial";
                    }

                    _context.Orders.Update(order);
                    _context.SaveChanges();

                    // Update customer total due
                    var customer = _context.Customers.Find(order.CustomerId);
                    if (customer != null)
                    {
                        customer.TotalDue = _context.Orders
                            .Where(o => o.CustomerId == customer.Id && o.PaymentStatus != "Paid")
                            .AsEnumerable()
                            .Sum(o => o.GrandTotal - o.PaidAmount);
                        _context.SaveChanges();
                    }

                    LoadPaymentData();
                    // Message shown
                }
                catch (Exception ex)
                {
                    // Message shown
                }
            }
        }
    }
}
