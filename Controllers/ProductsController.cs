using Microsoft.AspNetCore.Mvc;
using PhoneStoreMvc.Models;
using PhoneStoreMvc.Services;
using PhoneStoreMvc.ViewModels;

namespace PhoneStoreMvc.Controllers;

public class ProductsController : Controller
{
    private readonly IProductRepository _productRepository;

    public ProductsController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IActionResult> Index(string? q, string? category, string? brand, string? sort)
    {
        var products = await _productRepository.GetAllAsync();
        var filteredProducts = FilterProducts(products, q, category, brand);

        filteredProducts = sort switch
        {
            "price-asc" => filteredProducts.OrderBy(product => product.Price),
            "price-desc" => filteredProducts.OrderByDescending(product => product.Price),
            "newest" => filteredProducts.OrderByDescending(product => product.CreatedAt),
            _ => filteredProducts.OrderByDescending(product => product.IsHotDeal).ThenBy(product => product.Price)
        };

        var viewModel = new ProductListViewModel
        {
            Products = filteredProducts.ToList(),
            Categories = products.Select(product => product.Category).Distinct().OrderBy(item => item).ToList(),
            Brands = products.Select(product => product.Brand).Distinct().OrderBy(item => item).ToList(),
            Query = q,
            Category = category,
            Brand = brand,
            Sort = sort
        };

        return View(viewModel);
    }

    public IActionResult Category(string category)
    {
        return RedirectToAction(nameof(Index), new { category });
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    private static IEnumerable<Product> FilterProducts(
        IEnumerable<Product> products,
        string? query,
        string? category,
        string? brand)
    {
        if (!string.IsNullOrWhiteSpace(query))
        {
            products = products.Where(product =>
                product.Name.Contains(query, StringComparison.InvariantCultureIgnoreCase) ||
                product.Brand.Contains(query, StringComparison.InvariantCultureIgnoreCase) ||
                product.Category.Contains(query, StringComparison.InvariantCultureIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            products = products.Where(product =>
                product.Category.Equals(category, StringComparison.InvariantCultureIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(brand))
        {
            products = products.Where(product =>
                product.Brand.Equals(brand, StringComparison.InvariantCultureIgnoreCase));
        }

        return products;
    }
}
