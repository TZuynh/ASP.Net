using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.ViewModels;

public class CartViewModel
{
    public IReadOnlyList<CartLineViewModel> Lines { get; set; } = [];
    public decimal Total => Lines.Sum(line => line.LineTotal);
}

public class CartLineViewModel
{
    public Product Product { get; set; } = new();
    public int Quantity { get; set; }
    public decimal LineTotal => Product.Price * Quantity;
}
