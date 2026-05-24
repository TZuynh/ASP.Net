using System.Text.Json;
using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.Services;

public class JsonCategoryRepository : ICategoryRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private readonly SemaphoreSlim _lock = new(1, 1);

    public JsonCategoryRepository(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "categories.json");
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync()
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

    public async Task<Category?> GetByIdAsync(int id)
    {
        var categories = await GetAllAsync();
        return categories.FirstOrDefault(category => category.Id == id);
    }

    public async Task<Category> AddAsync(Category category)
    {
        await _lock.WaitAsync();
        try
        {
            var categories = (await ReadUnlockedAsync()).ToList();
            category.Id = categories.Count == 0 ? 1 : categories.Max(item => item.Id) + 1;
            category.CreatedAt = DateTime.UtcNow;
            category.UpdatedAt = DateTime.UtcNow;
            categories.Add(category);
            await WriteUnlockedAsync(categories);
            return category;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task UpdateAsync(Category category)
    {
        await _lock.WaitAsync();
        try
        {
            var categories = (await ReadUnlockedAsync()).ToList();
            var index = categories.FindIndex(item => item.Id == category.Id);
            if (index < 0)
            {
                throw new InvalidOperationException("Không tìm thấy danh mục cần cập nhật.");
            }

            category.CreatedAt = categories[index].CreatedAt;
            category.UpdatedAt = DateTime.UtcNow;
            categories[index] = category;
            await WriteUnlockedAsync(categories);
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
            var categories = (await ReadUnlockedAsync()).ToList();
            categories.RemoveAll(item => item.Id == id);
            await WriteUnlockedAsync(categories);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<IReadOnlyList<Category>> ReadUnlockedAsync()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<Category>>(stream, _jsonOptions) ?? [];
    }

    private async Task WriteUnlockedAsync(IReadOnlyList<Category> categories)
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, categories, _jsonOptions);
    }
}
