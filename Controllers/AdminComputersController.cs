using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStoreMvc.Models;
using PhoneStoreMvc.Services;
using PhoneStoreMvc.ViewModels;

namespace PhoneStoreMvc.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin/Computers")]
public class AdminComputersController : Controller
{
    private readonly IProductRepository _productRepository;

    public AdminComputersController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, string? type)
    {
        var computerProducts = (await _productRepository.GetAllAsync())
            .Where(IsComputerProduct)
            .ToList();

        IEnumerable<Product> computers = computerProducts;
        if (!string.IsNullOrWhiteSpace(q))
        {
            computers = computers.Where(product =>
                product.Name.Contains(q, StringComparison.InvariantCultureIgnoreCase) ||
                product.Brand.Contains(q, StringComparison.InvariantCultureIgnoreCase));
        }

        if (type == "laptop")
        {
            computers = computers.Where(product => product.Category.Contains("Laptop", StringComparison.InvariantCultureIgnoreCase));
        }
        else if (type == "pc")
        {
            computers = computers.Where(product =>
                product.Category.Contains("PC", StringComparison.InvariantCultureIgnoreCase) ||
                product.Category.Contains("Màn hình", StringComparison.InvariantCultureIgnoreCase) ||
                product.Name.Contains("Màn hình", StringComparison.InvariantCultureIgnoreCase));
        }

        return View(new AdminComputersViewModel
        {
            Computers = computers.OrderBy(product => product.Stock <= 10 ? 0 : 1).ThenBy(product => product.Name).ToList(),
            Query = q,
            Type = type,
            TotalComputers = computerProducts.Count,
            LaptopCount = computerProducts.Count(product => product.Category.Contains("Laptop", StringComparison.InvariantCultureIgnoreCase)),
            PcCount = computerProducts.Count(product =>
                product.Category.Contains("PC", StringComparison.InvariantCultureIgnoreCase) ||
                product.Category.Contains("Màn hình", StringComparison.InvariantCultureIgnoreCase) ||
                product.Name.Contains("Màn hình", StringComparison.InvariantCultureIgnoreCase)),
            TotalStock = computerProducts.Sum(product => product.Stock)
        });
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View(new ProductEditViewModel { Category = "Laptop" });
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
        TempData["StatusMessage"] = "Đã thêm máy tính.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null || !IsComputerProduct(product))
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
        TempData["StatusMessage"] = "Đã cập nhật máy tính.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _productRepository.DeleteAsync(id);
        TempData["StatusMessage"] = "Đã xóa máy tính.";
        return RedirectToAction(nameof(Index));
    }

    private static bool IsComputerProduct(Product product)
    {
        return product.Category.Contains("Laptop", StringComparison.InvariantCultureIgnoreCase) ||
            product.Category.Contains("PC", StringComparison.InvariantCultureIgnoreCase) ||
            product.Category.Contains("Màn hình", StringComparison.InvariantCultureIgnoreCase) ||
            product.Name.Contains("MacBook", StringComparison.InvariantCultureIgnoreCase) ||
            product.Name.Contains("Laptop", StringComparison.InvariantCultureIgnoreCase) ||
            product.Name.Contains("Màn hình", StringComparison.InvariantCultureIgnoreCase);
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
