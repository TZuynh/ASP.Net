using System.ComponentModel.DataAnnotations;

namespace PhoneStoreMvc.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(180)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Category { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Brand { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? OldPrice { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Url, StringLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    public bool IsFeatured { get; set; }
    public bool IsHotDeal { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public int DiscountPercent
    {
        get
        {
            if (OldPrice is null || OldPrice <= Price || OldPrice <= 0)
            {
                return 0;
            }

            return (int)Math.Round((OldPrice.Value - Price) / OldPrice.Value * 100);
        }
    }
}
