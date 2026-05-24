using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStoreMvc.Services;
using PhoneStoreMvc.ViewModels;

namespace PhoneStoreMvc.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin")]
public class AdminController : Controller
{
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;

    public AdminController(IProductRepository productRepository, IOrderRepository orderRepository)
    {
        _productRepository = productRepository;
        _orderRepository = orderRepository;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var products = (await _productRepository.GetAllAsync()).ToList();
        var orders = (await _orderRepository.GetAllAsync()).ToList();
        var paidOrders = orders
            .Where(order => order.PaymentStatus == "Paid" || order.Status == "Completed")
            .ToList();
        var maxCategoryCount = Math.Max(
            products.GroupBy(product => product.Category).Select(group => group.Count()).DefaultIfEmpty(0).Max(),
            1);

        var viewModel = new AdminDashboardViewModel
        {
            TotalProducts = products.Count,
            TotalStock = products.Sum(product => product.Stock),
            InventoryValue = products.Sum(product => product.Price * product.Stock),
            TotalOrders = orders.Count,
            PaidOrders = paidOrders.Count,
            PendingOrders = orders.Count(order => order.Status == "Pending"),
            TotalRevenue = paidOrders.Sum(order => order.Total),
            UnitsSold = paidOrders.Sum(order => order.TotalQuantity),
            HotDealCount = products.Count(product => product.IsHotDeal),
            FeaturedCount = products.Count(product => product.IsFeatured),
            RecentProducts = products
                .OrderByDescending(product => product.UpdatedAt)
                .Take(6)
                .ToList(),
            LowStockProducts = products
                .Where(product => product.Stock <= 12)
                .OrderBy(product => product.Stock)
                .Take(6)
                .ToList(),
            RecentOrders = orders
                .OrderByDescending(order => order.CreatedAt)
                .Take(6)
                .ToList(),
            TopProducts = paidOrders
                .SelectMany(order => order.Items)
                .GroupBy(item => item.ProductName)
                .Select(group => new TopProductSalesViewModel
                {
                    ProductName = group.Key,
                    Quantity = group.Sum(item => item.Quantity),
                    Revenue = group.Sum(item => item.LineTotal)
                })
                .OrderByDescending(item => item.Quantity)
                .Take(5)
                .ToList(),
            CategorySummaries = products
                .GroupBy(product => product.Category)
                .OrderByDescending(group => group.Count())
                .Select(group => new CategorySummaryViewModel
                {
                    Category = group.Key,
                    Count = group.Count(),
                    Value = group.Sum(product => product.Price * product.Stock),
                    Percent = (int)Math.Round(group.Count() * 100m / maxCategoryCount)
                })
                .ToList()
        };

        return View(viewModel);
    }
}
