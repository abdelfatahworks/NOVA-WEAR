using System.ComponentModel.DataAnnotations;

namespace NOVA_WEAR.DTOs;

public class ProductCreateUpdateDto
{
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

    [MaxLength(200)]
    public string Sizes { get; set; } = "M,L,XL";

    [MaxLength(200)]
    public string Colors { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
