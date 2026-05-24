using System.Text.Json;
using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.Services;

public class JsonUserRepository : IUserRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };
    private readonly SemaphoreSlim _lock = new(1, 1);

    public JsonUserRepository(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "users.json");
    }

    public async Task<IReadOnlyList<User>> GetAllAsync()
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

    public async Task<User?> GetByEmailAsync(string email)
    {
        var normalizedEmail = NormalizeEmail(email);
        var users = await GetAllAsync();
        return users.FirstOrDefault(user => NormalizeEmail(user.Email) == normalizedEmail);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        var users = await GetAllAsync();
        return users.FirstOrDefault(user => user.Id == id);
    }

    public async Task<User> AddAsync(User user)
    {
        await _lock.WaitAsync();
        try
        {
            var users = (await ReadUnlockedAsync()).ToList();
            var normalizedEmail = NormalizeEmail(user.Email);
            if (users.Any(item => NormalizeEmail(item.Email) == normalizedEmail))
            {
                throw new InvalidOperationException("Email đã tồn tại.");
            }

            user.Id = users.Count == 0 ? 1 : users.Max(item => item.Id) + 1;
            user.Email = normalizedEmail;
            user.CreatedAt = DateTime.UtcNow;
            users.Add(user);
            await WriteUnlockedAsync(users);
            return user;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task UpdateAsync(User user)
    {
        await _lock.WaitAsync();
        try
        {
            var users = (await ReadUnlockedAsync()).ToList();
            var index = users.FindIndex(item => item.Id == user.Id);
            if (index < 0)
            {
                throw new InvalidOperationException("Không tìm thấy tài khoản cần cập nhật.");
            }

            var normalizedEmail = NormalizeEmail(user.Email);
            if (users.Any(item => item.Id != user.Id && NormalizeEmail(item.Email) == normalizedEmail))
            {
                throw new InvalidOperationException("Email đã tồn tại.");
            }

            user.Email = normalizedEmail;
            user.CreatedAt = users[index].CreatedAt;
            users[index] = user;
            await WriteUnlockedAsync(users);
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
            var users = (await ReadUnlockedAsync()).ToList();
            users.RemoveAll(item => item.Id == id);
            await WriteUnlockedAsync(users);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<IReadOnlyList<User>> ReadUnlockedAsync()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(_filePath);
        var users = await JsonSerializer.DeserializeAsync<List<User>>(stream, _jsonOptions);
        return users ?? [];
    }

    private async Task WriteUnlockedAsync(IReadOnlyList<User> users)
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, users, _jsonOptions);
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
