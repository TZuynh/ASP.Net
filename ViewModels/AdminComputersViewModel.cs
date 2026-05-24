using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.ViewModels;

public class AdminComputersViewModel
{
    public IReadOnlyList<Product> Computers { get; set; } = [];
    public string? Query { get; set; }
    public string? Type { get; set; }
    public int TotalComputers { get; set; }
    public int LaptopCount { get; set; }
    public int PcCount { get; set; }
    public int TotalStock { get; set; }
}
