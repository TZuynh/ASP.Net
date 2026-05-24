using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStoreMvc.Models;
using PhoneStoreMvc.Services;
using PhoneStoreMvc.ViewModels;

namespace PhoneStoreMvc.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin/Brands")]
[Route("Admin/Brand")]
public class AdminBrandsController : Controller
{
    private readonly IBrandRepository _brandRepository;
    private readonly IProductRepository _productRepository;

    public AdminBrandsController(IBrandRepository brandRepository, IProductRepository productRepository)
    {
        _brandRepository = brandRepository;
        _productRepository = productRepository;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var brands = (await _brandRepository.GetAllAsync()).OrderBy(brand => brand.Id).ToList();
        var products = await _productRepository.GetAllAsync();
        var rows = brands.Select(brand => new AdminBrandRowViewModel
        {
            Brand = brand,
            CategoryName = products
                .Where(product => product.Brand.Equals(brand.Name, StringComparison.InvariantCultureIgnoreCase))
                .GroupBy(product => product.Category)
                .OrderByDescending(group => group.Count())
                .Select(group => group.Key)
                .FirstOrDefault() ?? "Khác"
        }).ToList();

        return View(new AdminBrandsViewModel { Rows = rows });
    }

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var brand = await _brandRepository.GetByIdAsync(id);
        return brand is null ? NotFound() : View(brand);
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View(new Brand());
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Brand brand)
    {
        if (!ModelState.IsValid)
        {
            return View(brand);
        }

        await _brandRepository.AddAsync(Normalize(brand));
        TempData["StatusMessage"] = "Đã thêm hãng mới.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var brand = await _brandRepository.GetByIdAsync(id);
        return brand is null ? NotFound() : View(brand);
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Brand brand)
    {
        if (id != brand.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(brand);
        }

        await _brandRepository.UpdateAsync(Normalize(brand));
        TempData["StatusMessage"] = "Đã cập nhật hãng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _brandRepository.DeleteAsync(id);
        TempData["StatusMessage"] = "Đã xóa hãng.";
        return RedirectToAction(nameof(Index));
    }

    private static Brand Normalize(Brand brand)
    {
        brand.Name = brand.Name.Trim();
        brand.Country = brand.Country.Trim();
        brand.LogoUrl = brand.LogoUrl.Trim();
        brand.Description = brand.Description.Trim();
        return brand;
    }
}
