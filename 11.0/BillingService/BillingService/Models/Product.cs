using System.ComponentModel;

namespace BillingService.Models;

public class Product : INotifyPropertyChanged
{
    private bool _isOwned;

    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public decimal PriceAmount { get; set; }

    // Raises PropertyChanged so the product card updates after a purchase
    public bool IsOwned
    {
        get => _isOwned;
        set
        {
            if (_isOwned == value)
                return;

            _isOwned = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsOwned)));
        }
    }

    public string ImageUrl { get; set; } = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;
}
