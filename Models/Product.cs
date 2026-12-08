using System.ComponentModel.DataAnnotations;

namespace NOVA_WEAR.Models;

public class Product
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(160)]
    public string ArabicName { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Category { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 1000000)]
    public decimal Price { get; set; }

    [Required, MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(80)]
    public string? Tag { get; set; }

    // Comma-separated values for this starter version, e.g. "S,M,L,XL".
    [MaxLength(200)]
    public string Sizes { get; set; } = "M,L,XL";

    // Comma-separated values, e.g. "Black,White".
    [MaxLength(200)]
    public string Colors { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
