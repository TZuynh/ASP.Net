using System.Text.Json;
using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.Services;

public class JsonOrderRepository : IOrderRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private readonly SemaphoreSlim _lock = new(1, 1);

    public JsonOrderRepository(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "orders.json");
    }

    public async Task<IReadOnlyList<Order>> GetAllAsync()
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

    public async Task<Order?> GetByIdAsync(int id)
    {
        var orders = await GetAllAsync();
        return orders.FirstOrDefault(order => order.Id == id);
    }

    public async Task<Order> AddAsync(Order order)
    {
        await _lock.WaitAsync();
        try
        {
            var orders = (await ReadUnlockedAsync()).ToList();
            order.Id = orders.Count == 0 ? 1 : orders.Max(item => item.Id) + 1;
            order.Code = string.IsNullOrWhiteSpace(order.Code) ? $"DH{DateTime.UtcNow:yyyyMMdd}{order.Id:000}" : order.Code;
            order.CreatedAt = order.CreatedAt == default ? DateTime.UtcNow : order.CreatedAt;
            orders.Add(order);
            await WriteUnlockedAsync(orders);
            return order;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task UpdateAsync(Order order)
    {
        await _lock.WaitAsync();
        try
        {
            var orders = (await ReadUnlockedAsync()).ToList();
            var index = orders.FindIndex(item => item.Id == order.Id);
            if (index < 0)
            {
                throw new InvalidOperationException("Không tìm thấy đơn hàng cần cập nhật.");
            }

            order.CreatedAt = orders[index].CreatedAt;
            orders[index] = order;
            await WriteUnlockedAsync(orders);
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
            var orders = (await ReadUnlockedAsync()).ToList();
            orders.RemoveAll(item => item.Id == id);
            await WriteUnlockedAsync(orders);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<IReadOnlyList<Order>> ReadUnlockedAsync()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<Order>>(stream, _jsonOptions) ?? [];
    }

    private async Task WriteUnlockedAsync(IReadOnlyList<Order> orders)
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, orders, _jsonOptions);
    }
}
