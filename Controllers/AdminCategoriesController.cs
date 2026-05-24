using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStoreMvc.Models;
using PhoneStoreMvc.Services;

namespace PhoneStoreMvc.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin/Categories")]
[Route("Admin/Category")]
public class AdminCategoriesController : Controller
{
    private readonly ICategoryRepository _categoryRepository;

    public AdminCategoriesController(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? q)
    {
        var categories = await _categoryRepository.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(q))
        {
            categories = categories
                .Where(category => category.Name.Contains(q, StringComparison.InvariantCultureIgnoreCase))
                .ToList();
        }

        ViewData["Query"] = q;
        return View(categories.OrderBy(category => category.DisplayOrder).ThenBy(category => category.Name).ToList());
    }

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View(new Category());
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (!ModelState.IsValid)
        {
            return View(category);
        }

        await _categoryRepository.AddAsync(Normalize(category));
        TempData["StatusMessage"] = "Đã thêm danh mục.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        await _categoryRepository.UpdateAsync(Normalize(category));
        TempData["StatusMessage"] = "Đã cập nhật danh mục.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryRepository.DeleteAsync(id);
        TempData["StatusMessage"] = "Đã xóa danh mục.";
        return RedirectToAction(nameof(Index));
    }

    private static Category Normalize(Category category)
    {
        category.Name = category.Name.Trim();
        category.Icon = category.Icon.Trim();
        category.Description = category.Description.Trim();
        return category;
    }
}
