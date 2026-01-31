using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace BillingApp.Models
{
    public class OrderDetail : INotifyPropertyChanged
    {
        private decimal _quantity = 0;
        private decimal _unitPrice = 0;
        private decimal _totalPrice = 0;

        [Key]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Quantity 
        { 
            get => _quantity;
            set 
            { 
                if (_quantity != value)
                {
                    _quantity = value;
                    OnPropertyChanged();
                    // Auto-update total
                    TotalPrice = _quantity * _unitPrice;
                }
            }
        }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice 
        { 
            get => _unitPrice;
            set 
            { 
                if (_unitPrice != value)
                {
                    _unitPrice = value;
                    OnPropertyChanged();
                    // Auto-update total
                    TotalPrice = _quantity * _unitPrice;
                }
            }
        }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice 
        { 
            get => _totalPrice;
            set 
            { 
                if (_totalPrice != value)
                {
                    _totalPrice = value;
                    OnPropertyChanged();
                }
            }
        }

        // Navigation properties
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; } = null!;

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
