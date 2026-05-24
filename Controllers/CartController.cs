using Microsoft.AspNetCore.Mvc;
using PhoneStoreMvc.Services;
using PhoneStoreMvc.ViewModels;

namespace PhoneStoreMvc.Controllers;

public class CartController : Controller
{
    private const string CartSessionKey = "cart";
    private readonly IProductRepository _productRepository;

    public CartController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var cart = GetCart();
        var products = await _productRepository.GetAllAsync();
        var lines = cart
            .Select(item => new CartLineViewModel
            {
                Product = products.FirstOrDefault(product => product.Id == item.Key) ?? new(),
                Quantity = item.Value
            })
            .Where(line => line.Product.Id != 0)
            .ToList();

        return View(new CartViewModel { Lines = lines });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var product = await _productRepository.GetByIdAsync(productId);
        if (product is null)
        {
            return NotFound();
        }

        if (product.Stock <= 0)
        {
            TempData["StatusMessage"] = "Sản phẩm hiện đã hết hàng.";
            return RedirectToAction("Details", "Products", new { id = productId });
        }

        var cart = GetCart();
        var requestedQuantity = Math.Max(quantity, 1);
        cart[productId] = cart.TryGetValue(productId, out var currentQuantity)
            ? Math.Min(currentQuantity + requestedQuantity, product.Stock)
            : Math.Min(requestedQuantity, product.Stock);
        SaveCart(cart);

        TempData["StatusMessage"] = "Đã thêm sản phẩm vào giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        var cart = GetCart();
        if (quantity <= 0)
        {
            cart.Remove(productId);
        }
        else
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product is not null)
            {
                if (product.Stock <= 0)
                {
                    cart.Remove(productId);
                }
                else
                {
                    cart[productId] = Math.Min(quantity, product.Stock);
                }
            }
        }

        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        var cart = GetCart();
        cart.Remove(productId);
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    private Dictionary<int, int> GetCart()
    {
        return HttpContext.Session.GetJson<Dictionary<int, int>>(CartSessionKey) ?? [];
    }

    private void SaveCart(Dictionary<int, int> cart)
    {
        HttpContext.Session.SetJson(CartSessionKey, cart);
    }
}
