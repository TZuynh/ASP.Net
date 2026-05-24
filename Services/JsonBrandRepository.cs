using System.Text.Json;
using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.Services;

public class JsonBrandRepository : IBrandRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private readonly SemaphoreSlim _lock = new(1, 1);

    public JsonBrandRepository(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "brands.json");
    }

    public async Task<IReadOnlyList<Brand>> GetAllAsync()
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

    public async Task<Brand?> GetByIdAsync(int id)
    {
        var brands = await GetAllAsync();
        return brands.FirstOrDefault(brand => brand.Id == id);
    }

    public async Task<Brand> AddAsync(Brand brand)
    {
        await _lock.WaitAsync();
        try
        {
            var brands = (await ReadUnlockedAsync()).ToList();
            brand.Id = brands.Count == 0 ? 1 : brands.Max(item => item.Id) + 1;
            brand.CreatedAt = DateTime.UtcNow;
            brand.UpdatedAt = DateTime.UtcNow;
            brands.Add(brand);
            await WriteUnlockedAsync(brands);
            return brand;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task UpdateAsync(Brand brand)
    {
        await _lock.WaitAsync();
        try
        {
            var brands = (await ReadUnlockedAsync()).ToList();
            var index = brands.FindIndex(item => item.Id == brand.Id);
            if (index < 0)
            {
                throw new InvalidOperationException("Không tìm thấy hãng cần cập nhật.");
            }

            brand.CreatedAt = brands[index].CreatedAt;
            brand.UpdatedAt = DateTime.UtcNow;
            brands[index] = brand;
            await WriteUnlockedAsync(brands);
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
            var brands = (await ReadUnlockedAsync()).ToList();
            brands.RemoveAll(item => item.Id == id);
            await WriteUnlockedAsync(brands);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<IReadOnlyList<Brand>> ReadUnlockedAsync()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<Brand>>(stream, _jsonOptions) ?? [];
    }

    private async Task WriteUnlockedAsync(IReadOnlyList<Brand> brands)
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, brands, _jsonOptions);
    }
}
