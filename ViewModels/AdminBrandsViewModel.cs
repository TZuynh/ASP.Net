using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.ViewModels;

public class AdminBrandsViewModel
{
    public IReadOnlyList<AdminBrandRowViewModel> Rows { get; set; } = [];
}

public class AdminBrandRowViewModel
{
    public Brand Brand { get; set; } = new();
    public string CategoryName { get; set; } = "Khác";
}
