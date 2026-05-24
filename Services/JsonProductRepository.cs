using System.Text.Json;
using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.Services;

public class JsonProductRepository : IProductRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };
    private readonly SemaphoreSlim _lock = new(1, 1);

    public JsonProductRepository(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "products.json");
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync()
    {
        await _lock.WaitAsync();
        try
        {
            return await ReadUnlockedAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        var products = await GetAllAsync();
        return products.FirstOrDefault(product => product.Id == id);
    }

    public async Task<Product> AddAsync(Product product)
    {
        await _lock.WaitAsync();
        try
        {
            var products = (await ReadUnlockedAsync()).ToList();
            product.Id = products.Count == 0 ? 1 : products.Max(item => item.Id) + 1;
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;
            products.Add(product);
            await WriteUnlockedAsync(products);
            return product;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task UpdateAsync(Product product)
    {
        await _lock.WaitAsync();
        try
        {
            var products = (await ReadUnlockedAsync()).ToList();
            var index = products.FindIndex(item => item.Id == product.Id);
            if (index < 0)
            {
                throw new InvalidOperationException("Không tìm thấy sản phẩm cần cập nhật.");
            }

            product.CreatedAt = products[index].CreatedAt;
            product.UpdatedAt = DateTime.UtcNow;
            products[index] = product;
            await WriteUnlockedAsync(products);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task DeleteAsync(int id)
    {
        await _lock.WaitAsync();
        try
        {
            var products = (await ReadUnlockedAsync()).ToList();
            products.RemoveAll(item => item.Id == id);
            await WriteUnlockedAsync(products);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<IReadOnlyList<Product>> ReadUnlockedAsync()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(_filePath);
        var products = await JsonSerializer.DeserializeAsync<List<Product>>(stream, _jsonOptions);
        return products ?? [];
    }

    private async Task WriteUnlockedAsync(IReadOnlyList<Product> products)
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, products, _jsonOptions);
    }
}
