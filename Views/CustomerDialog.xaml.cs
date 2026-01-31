using Avalonia.Controls;
using Avalonia.Interactivity;
using BillingApp.Models;
using BillingApp.Data;
using System;


namespace BillingApp.Views
{
    public partial class CustomerDialog : Window
    {
        private Customer? _customer;
        private BillingDbContext _context = new();

        public Customer? Customer { get; private set; }

        public CustomerDialog(Customer? customer = null)
        {
            InitializeComponent();
            _customer = customer;

            if (_customer != null)
            {
                NameTextBox.Text = _customer.Name;
                PhoneTextBox.Text = _customer.Phone ?? "";
                AddressTextBox.Text = _customer.Address ?? "";
                LocationTextBox.Text = _customer.Location ?? "";
                Title = "Edit Customer";
            }
            else
            {
                Title = "Add Customer";
            }
        }

        private async void SaveButton_Click(object? sender, RoutedEventArgs e)
        {
            // Validate all required fields
            var errors = new System.Collections.Generic.List<string>();
            
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
                errors.Add("Name is required");
            
            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
                errors.Add("Phone is required");
            
            if (string.IsNullOrWhiteSpace(AddressTextBox.Text))
                errors.Add("Address is required");
            
            if (string.IsNullOrWhiteSpace(LocationTextBox.Text))
                errors.Add("Location is required");

            if (errors.Count > 0)
            {
                ErrorTextBlock.Text = "⚠ " + string.Join(", ", errors);
                ErrorTextBlock.IsVisible = true;
                return;
            }

            ErrorTextBlock.IsVisible = false;

            try
            {
                if (_customer == null)
                {
                    // Create new customer
                    Customer = new Customer
                    {
                        Name = NameTextBox.Text.Trim(),
                        Phone = PhoneTextBox.Text.Trim(),
                        Address = AddressTextBox.Text.Trim(),
                        Location = LocationTextBox.Text.Trim(),
                        TotalDue = 0,
                        CreatedDate = DateTime.Now
                    };
                    _context.Customers.Add(Customer);
                }
                else
                {
                    // Update existing customer
                    _customer.Name = NameTextBox.Text.Trim();
                    _customer.Phone = PhoneTextBox.Text.Trim();
                    _customer.Address = AddressTextBox.Text.Trim();
                    _customer.Location = LocationTextBox.Text.Trim();
                    Customer = _customer;
                }

                _context.SaveChanges();
                Close(true);
            }
            catch (Exception ex)
            {
                ErrorTextBlock.Text = "⚠ Error saving customer: " + ex.Message;
                ErrorTextBlock.IsVisible = true;
            }
        }

        private void CancelButton_Click(object? sender, RoutedEventArgs e)
        {
            Close(false);
        }
    }
}
