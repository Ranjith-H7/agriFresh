using Avalonia.Controls;
using Avalonia.Interactivity;
using BillingApp.Models;

namespace BillingApp.Views
{
    public partial class PaymentDialog : Window
    {
        public decimal PaymentAmount { get; private set; }
        public string PaymentStatus { get; private set; } = "Pending";
        private Order _order;

        public PaymentDialog(Order order)
        {
            InitializeComponent();
            _order = order;
            
            // Set order info
            BillInfoTextBlock.Text = $"Bill #{order.Id} - {order.Customer?.Name ?? "Unknown"}";
            TotalAmountTextBlock.Text = $"Total Amount: ₹{order.GrandTotal:0.00}";
            CurrentPaidTextBlock.Text = $"Currently Paid: ₹{order.PaidAmount:0.00}";
            BalanceTextBlock.Text = $"Balance Due: ₹{order.BalanceAmount:0.00}";
            
            // Set current values
            AmountTextBox.Text = order.PaidAmount.ToString("0.00");
            
            // Select current status in ComboBox
            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if (item.Tag?.ToString() == order.PaymentStatus)
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }
            
            // Default to first item if none selected
            if (StatusComboBox.SelectedItem == null && StatusComboBox.Items.Count > 0)
            {
                StatusComboBox.SelectedIndex = 0;
            }
        }

        private void OkButton_Click(object? sender, RoutedEventArgs e)
        {
            // Validate amount
            if (string.IsNullOrWhiteSpace(AmountTextBox.Text))
            {
                // Show error - amount required
                return;
            }
            
            if (!decimal.TryParse(AmountTextBox.Text, out var amount))
            {
                // Invalid number format
                return;
            }
            
            // Prevent negative amounts
            if (amount < 0)
            {
                amount = 0;
            }
            
            // Cap amount at grand total (can't pay more than owed)
            if (amount > _order.GrandTotal)
            {
                amount = _order.GrandTotal;
            }
            
            PaymentAmount = amount;
            
            // Get selected status
            if (StatusComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                PaymentStatus = selectedItem.Tag?.ToString() ?? "Pending";
            }
            
            // Auto-update status based on amount
            if (amount >= _order.GrandTotal)
            {
                PaymentStatus = "Paid";
            }
            else if (amount > 0 && amount < _order.GrandTotal)
            {
                PaymentStatus = "Partial";
            }
            else if (amount == 0)
            {
                PaymentStatus = "Pending";
            }
            
            Close(true);
        }

        private void CancelButton_Click(object? sender, RoutedEventArgs e)
        {
            Close(false);
        }
    }
}
