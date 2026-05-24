using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStoreMvc.Models;
using PhoneStoreMvc.Services;
using PhoneStoreMvc.ViewModels;

namespace PhoneStoreMvc.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin/Orders")]
public class AdminOrdersController : Controller
{
    private readonly IOrderRepository _orderRepository;

    public AdminOrdersController(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, string? status, string? paymentStatus)
    {
        var allOrders = (await _orderRepository.GetAllAsync()).ToList();
        IEnumerable<Order> orders = allOrders;

        if (!string.IsNullOrWhiteSpace(q))
        {
            orders = orders.Where(order =>
                order.Code.Contains(q, StringComparison.InvariantCultureIgnoreCase) ||
                order.CustomerName.Contains(q, StringComparison.InvariantCultureIgnoreCase) ||
                order.Phone.Contains(q, StringComparison.InvariantCultureIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            orders = orders.Where(order => order.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(paymentStatus))
        {
            orders = orders.Where(order => order.PaymentStatus == paymentStatus);
        }

        return View(new AdminOrdersViewModel
        {
            Orders = orders.OrderByDescending(order => order.CreatedAt).ToList(),
            Query = q,
            Status = status,
            PaymentStatus = paymentStatus,
            TotalOrders = allOrders.Count,
            PendingOrders = allOrders.Count(order => order.Status == "Pending"),
            ShippingOrders = allOrders.Count(order => order.Status == "Shipping"),
            CompletedOrders = allOrders.Count(order => order.Status == "Completed"),
            Revenue = allOrders.Where(order => order.PaymentStatus == "Paid").Sum(order => order.Total)
        });
    }

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        return order is null ? NotFound() : View(order);
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        return View(new OrderStatusViewModel
        {
            Id = order.Id,
            Code = order.Code,
            CustomerName = order.CustomerName,
            Status = order.Status,
            PaymentStatus = order.PaymentStatus
        });
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OrderStatusViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var order = await _orderRepository.GetByIdAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        order.Status = model.Status;
        order.PaymentStatus = model.PaymentStatus;
        order.PaidAt = model.PaymentStatus == "Paid" ? order.PaidAt ?? DateTime.UtcNow : null;
        await _orderRepository.UpdateAsync(order);

        TempData["StatusMessage"] = "Đã cập nhật đơn hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _orderRepository.DeleteAsync(id);
        TempData["StatusMessage"] = "Đã xóa đơn hàng.";
        return RedirectToAction(nameof(Index));
    }
}
