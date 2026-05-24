using System.ComponentModel.DataAnnotations;
using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.ViewModels;

public class AdminAccountsViewModel
{
    public IReadOnlyList<User> Users { get; set; } = [];
    public string? Query { get; set; }
    public string? Role { get; set; }
    public int TotalUsers { get; set; }
    public int AdminCount { get; set; }
    public int CustomerCount { get; set; }
}

public class UserEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [StringLength(180)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn quyền")]
    [StringLength(30)]
    public string Role { get; set; } = "Customer";

    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp")]
    public string? ConfirmPassword { get; set; }
}
