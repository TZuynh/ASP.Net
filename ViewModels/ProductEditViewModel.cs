using System.ComponentModel.DataAnnotations;

namespace PhoneStoreMvc.ViewModels;

public class ProductEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
    [StringLength(180)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập danh mục")]
    [StringLength(80)]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập thương hiệu")]
    [StringLength(80)]
    public string Brand { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 0")]
    public decimal Price { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá cũ phải lớn hơn hoặc bằng 0")]
    public decimal? OldPrice { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Tồn kho phải lớn hơn hoặc bằng 0")]
    public int Stock { get; set; }

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Url(ErrorMessage = "URL hình ảnh không hợp lệ")]
    [StringLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    public bool IsFeatured { get; set; }
    public bool IsHotDeal { get; set; }
}
