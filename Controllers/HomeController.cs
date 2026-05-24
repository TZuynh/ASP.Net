using Microsoft.AspNetCore.Mvc;
using PhoneStoreMvc.Services;
using PhoneStoreMvc.ViewModels;

namespace PhoneStoreMvc.Controllers;

public class HomeController : Controller
{
    private readonly IProductRepository _productRepository;

    public HomeController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IActionResult> Index()
    {
        var products = (await _productRepository.GetAllAsync())
            .OrderByDescending(product => product.IsHotDeal)
            .ThenByDescending(product => product.UpdatedAt)
            .ToList();

        var viewModel = new HomeViewModel
        {
            FeaturedProducts = products.Where(product => product.IsFeatured).Take(8).ToList(),
            HotDeals = products.Where(product => product.IsHotDeal).Take(6).ToList(),
            LaptopProducts = products.Where(product => product.Category == "Laptop").Take(6).ToList(),
            Categories = products.Select(product => product.Category).Distinct().OrderBy(category => category).ToList(),
            Brands = products.Select(product => product.Brand).Distinct().OrderBy(brand => brand).ToList()
        };

        return View(viewModel);
    }

    public IActionResult Error()
    {
        return View();
    }
}
