using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.ViewModels;

public class AdminOrdersViewModel
{
    public IReadOnlyList<Order> Orders { get; set; } = [];
    public string? Query { get; set; }
    public string? Status { get; set; }
    public string? PaymentStatus { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int ShippingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public decimal Revenue { get; set; }
}

public class OrderStatusViewModel
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public string PaymentStatus { get; set; } = "Unpaid";
}
