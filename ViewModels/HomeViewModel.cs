using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.ViewModels;

public class HomeViewModel
{
    public IReadOnlyList<Product> FeaturedProducts { get; set; } = [];
    public IReadOnlyList<Product> HotDeals { get; set; } = [];
    public IReadOnlyList<Product> LaptopProducts { get; set; } = [];
    public IReadOnlyList<string> Categories { get; set; } = [];
    public IReadOnlyList<string> Brands { get; set; } = [];
}
