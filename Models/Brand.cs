using System.ComponentModel.DataAnnotations;

namespace PhoneStoreMvc.Models;

public class Brand
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên hãng")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(120)]
    public string Country { get; set; } = string.Empty;

    [Url(ErrorMessage = "URL logo không hợp lệ")]
    [StringLength(500)]
    public string LogoUrl { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
