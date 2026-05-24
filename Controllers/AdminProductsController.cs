using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStoreMvc.Models;
using PhoneStoreMvc.Services;
using PhoneStoreMvc.ViewModels;

namespace PhoneStoreMvc.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin/Products")]
public class AdminProductsController : Controller
{
    private readonly IProductRepository _productRepository;

    public AdminProductsController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, string? category, string? stock)
    {
        var allProducts = (await _productRepository.GetAllAsync()).ToList();
        IEnumerable<Product> products = allProducts;

        if (!string.IsNullOrWhiteSpace(q))
        {
            products = products.Where(product =>
                product.Name.Contains(q, StringComparison.InvariantCultureIgnoreCase) ||
                product.Brand.Contains(q, StringComparison.InvariantCultureIgnoreCase) ||
                product.Category.Contains(q, StringComparison.InvariantCultureIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            products = products.Where(product =>
                product.Category.Equals(category, StringComparison.InvariantCultureIgnoreCase));
        }

        products = stock switch
        {
            "low" => products.Where(product => product.Stock > 0 && product.Stock <= 10),
            "out" => products.Where(product => product.Stock <= 0),
            "hot" => products.Where(product => product.IsHotDeal),
            "featured" => products.Where(product => product.IsFeatured),
            _ => products
        };

        var filteredProducts = products
            .OrderBy(product => product.Stock <= 10 ? 0 : 1)
            .ThenByDescending(product => product.UpdatedAt)
            .ToList();

        var viewModel = new AdminProductsViewModel
        {
            Products = filteredProducts,
            Categories = allProducts.Select(product => product.Category).Distinct().OrderBy(item => item).ToList(),
            Query = q,
            Category = category,
            StockFilter = stock,
            FilteredCount = filteredProducts.Count,
            TotalProducts = allProducts.Count,
            TotalStock = allProducts.Sum(product => product.Stock),
            LowStockCount = allProducts.Count(product => product.Stock > 0 && product.Stock <= 10),
            HotDealCount = allProducts.Count(product => product.IsHotDeal)
        };

        return View(viewModel);
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View(new ProductEditViewModel());
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _productRepository.AddAsync(ToProduct(model));
        TempData["StatusMessage"] = "Đã thêm sản phẩm mới.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return View(ToViewModel(product));
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _productRepository.UpdateAsync(ToProduct(model));
        TempData["StatusMessage"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _productRepository.DeleteAsync(id);
        TempData["StatusMessage"] = "Đã xóa sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    private static Product ToProduct(ProductEditViewModel model)
    {
        return new Product
        {
            Id = model.Id,
            Name = model.Name.Trim(),
            Category = model.Category.Trim(),
            Brand = model.Brand.Trim(),
            Price = model.Price,
            OldPrice = model.OldPrice,
            Stock = model.Stock,
            Description = model.Description.Trim(),
            ImageUrl = model.ImageUrl.Trim(),
            IsFeatured = model.IsFeatured,
            IsHotDeal = model.IsHotDeal
        };
    }

    private static ProductEditViewModel ToViewModel(Product product)
    {
        return new ProductEditViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Category = product.Category,
            Brand = product.Brand,
            Price = product.Price,
            OldPrice = product.OldPrice,
            Stock = product.Stock,
            Description = product.Description,
            ImageUrl = product.ImageUrl,
            IsFeatured = product.IsFeatured,
            IsHotDeal = product.IsHotDeal
        };
    }
}
