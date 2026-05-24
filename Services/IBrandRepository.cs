using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.Services;

public interface IBrandRepository
{
    Task<IReadOnlyList<Brand>> GetAllAsync();
    Task<Brand?> GetByIdAsync(int id);
    Task<Brand> AddAsync(Brand brand);
    Task UpdateAsync(Brand brand);
    Task DeleteAsync(int id);
}
