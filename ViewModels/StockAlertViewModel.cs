using CommunityToolkit.Mvvm.ComponentModel;
using BillingApp.Models;
using BillingApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;

namespace BillingApp.ViewModels
{
    public partial class StockAlertViewModel : ObservableObject
    {
        private BillingDbContext _context = new();

        [ObservableProperty]
        private ObservableCollection<Product> lowStockProducts = new();

        public StockAlertViewModel()
        {
            CheckStockAlerts();
        }

        public void CheckStockAlerts()
        {
            LowStockProducts.Clear();

            var products = _context.Products
                .Where(p => p.IsActive && p.StockQuantity <= p.LowStockAlert)
                .ToList()
                .OrderBy(p => p.StockQuantity)
                .ToList();

            foreach (var product in products)
            {
                LowStockProducts.Add(product);
            }
        }
    }
}
