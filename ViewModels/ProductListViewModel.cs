using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.ViewModels;

public class ProductListViewModel
{
    public IReadOnlyList<Product> Products { get; set; } = [];
    public IReadOnlyList<string> Categories { get; set; } = [];
    public IReadOnlyList<string> Brands { get; set; } = [];
    public string? Query { get; set; }
    public string? Category { get; set; }
    public string? Brand { get; set; }
    public string? Sort { get; set; }
}
