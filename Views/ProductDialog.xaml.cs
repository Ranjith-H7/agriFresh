using Avalonia.Controls;
using Avalonia.Interactivity;
using BillingApp.Models;
using BillingApp.Data;
using System;
using System.Linq;

namespace BillingApp.Views
{
    public partial class ProductDialog : Window
    {
        private Product? _product;
        private BillingDbContext _context;
        private bool _isEdit = false;

        public Product? Product { get; private set; }

        public ProductDialog(Product? product = null)
        {
            InitializeComponent();
            _context = new BillingDbContext();
            
            if (product != null)
            {
                _isEdit = true;
                // Reload from fresh context to avoid tracking issues
                _product = _context.Products.Find(product.Id);
                
                if (_product != null)
                {
                    NameTextBox.Text = _product.Name;
                    PriceTextBox.Text = _product.Price.ToString();
                    Title = "Edit Product";
                    
                    // Set the ComboBox selection based on existing unit
                    foreach (var item in UnitComboBox.Items.Cast<ComboBoxItem>())
                    {
                        if (item.Content?.ToString() == _product.Unit)
                        {
                            UnitComboBox.SelectedItem = item;
                            break;
                        }
                    }
                }
            }
            else
            {
                _isEdit = false;
                Title = "Add Product";
            }
        }

        private void SaveButton_Click(object? sender, RoutedEventArgs e)
        {
            // Validate all required fields
            var errors = new System.Collections.Generic.List<string>();
            
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                errors.Add("Product Name is required");
            }

            if (string.IsNullOrWhiteSpace(PriceTextBox.Text))
            {
                errors.Add("Price is required");
            }
            else if (!decimal.TryParse(PriceTextBox.Text, out var testPrice) || testPrice < 0)
            {
                errors.Add("Price must be a valid positive number");
            }
            
            if (UnitComboBox.SelectedItem == null)
            {
                errors.Add("Unit is required");
            }
            
            if (errors.Count > 0)
            {
                ErrorTextBlock.Text = string.Join("\n", errors);
                ErrorTextBlock.IsVisible = true;
                return;
            }
            
            ErrorTextBlock.IsVisible = false;

            if (!decimal.TryParse(PriceTextBox.Text, out var price) || price < 0)
            {
                return;
            }

            var selectedUnit = "kg";
            if (UnitComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                selectedUnit = selectedItem.Content?.ToString() ?? "kg";
            }

            try
            {
                if (_isEdit && _product != null)
                {
                    // Update existing product
                    _product.Name = NameTextBox.Text.Trim();
                    _product.Unit = selectedUnit;
                    _product.Price = price;
                    Product = _product;
                    _context.SaveChanges();
                }
                else
                {
                    // Create new product
                    Product = new Product
                    {
                        Name = NameTextBox.Text.Trim(),
                        Unit = selectedUnit,
                        Price = price,
                        StockQuantity = 0,
                        LowStockAlert = 10,
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };
                    _context.Products.Add(Product);
                    _context.SaveChanges();
                }

                Close(true);
            }
            catch (Exception ex)
            {
                ErrorTextBlock.Text = $"Error saving: {ex.Message}";
                ErrorTextBlock.IsVisible = true;
                System.Diagnostics.Debug.WriteLine($"Error saving product: {ex.Message}");
            }
        }

        private void CancelButton_Click(object? sender, RoutedEventArgs e)
        {
            Close(false);
        }
    }
}
