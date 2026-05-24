using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.ViewModels;

public class AdminProductsViewModel
{
    public IReadOnlyList<Product> Products { get; set; } = [];
    public IReadOnlyList<string> Categories { get; set; } = [];
    public string? Query { get; set; }
    public string? Category { get; set; }
    public string? StockFilter { get; set; }
    public int FilteredCount { get; set; }
    public int TotalProducts { get; set; }
    public int TotalStock { get; set; }
    public int LowStockCount { get; set; }
    public int HotDealCount { get; set; }
}
