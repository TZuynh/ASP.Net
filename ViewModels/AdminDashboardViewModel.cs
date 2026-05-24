using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalStock { get; set; }
    public decimal InventoryValue { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int PaidOrders { get; set; }
    public int PendingOrders { get; set; }
    public int UnitsSold { get; set; }
    public int HotDealCount { get; set; }
    public int FeaturedCount { get; set; }
    public IReadOnlyList<CategorySummaryViewModel> CategorySummaries { get; set; } = [];
    public IReadOnlyList<Product> RecentProducts { get; set; } = [];
    public IReadOnlyList<Product> LowStockProducts { get; set; } = [];
    public IReadOnlyList<Order> RecentOrders { get; set; } = [];
    public IReadOnlyList<TopProductSalesViewModel> TopProducts { get; set; } = [];
}

public class CategorySummaryViewModel
{
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal Value { get; set; }
    public int Percent { get; set; }
}

public class TopProductSalesViewModel
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Revenue { get; set; }
}
