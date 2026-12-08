using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NOVA_WEAR.Data;
using NOVA_WEAR.DTOs;
using NOVA_WEAR.Models;

namespace NOVA_WEAR.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(NovaWearDbContext db) : ControllerBase
{
    // GET: /api/products?category=men
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll([FromQuery] string? category)
    {
        var query = db.Products.AsNoTracking().Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category == category);

        var products = await query.OrderBy(p => p.Id).ToListAsync();
        return Ok(products);
    }

    // GET: /api/products/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await db.Products.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        return product is null ? NotFound(new { message = "المنتج غير موجود." }) : Ok(product);
    }

    // POST: /api/products
    [HttpPost]
    public async Task<ActionResult<Product>> Create(ProductCreateUpdateDto dto)
    {
        var product = new Product
        {
            Name = dto.Name.Trim(),
            ArabicName = dto.ArabicName.Trim(),
            Category = dto.Category.Trim().ToLowerInvariant(),
            Description = dto.Description.Trim(),
            Price = dto.Price,
            ImageUrl = dto.ImageUrl.Trim(),
            Tag = dto.Tag?.Trim(),
            Sizes = dto.Sizes,
            Colors = dto.Colors,
            IsActive = dto.IsActive
        };

        db.Products.Add(product);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    // PUT: /api/products/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductCreateUpdateDto dto)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound(new { message = "المنتج غير موجود." });

        product.Name = dto.Name.Trim();
        product.ArabicName = dto.ArabicName.Trim();
        product.Category = dto.Category.Trim().ToLowerInvariant();
        product.Description = dto.Description.Trim();
        product.Price = dto.Price;
        product.ImageUrl = dto.ImageUrl.Trim();
        product.Tag = dto.Tag?.Trim();
        product.Sizes = dto.Sizes;
        product.Colors = dto.Colors;
        product.IsActive = dto.IsActive;

        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: /api/products/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound(new { message = "المنتج غير موجود." });

        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
