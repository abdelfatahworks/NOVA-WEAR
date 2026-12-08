using Microsoft.EntityFrameworkCore;
using NOVA_WEAR.Models;

namespace NOVA_WEAR.Data;

public class NovaWearDbContext(DbContextOptions<NovaWearDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Price).HasPrecision(10, 2);
            entity.HasIndex(p => p.Category);
            entity.HasIndex(p => p.IsActive);
        });
    }

    public static async Task SeedAsync(NovaWearDbContext db)
    {
        if (await db.Products.AnyAsync()) return;

        db.Products.AddRange(
            new Product { Name="Oversized T-Shirt", ArabicName="تيشيرت أوفر سايز", Category="men", Price=350, Description="تيشيرت كاجوال بقصة مريحة وخامة مناسبة للاستخدام اليومي.", ImageUrl="https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=85", Tag="الأكثر طلبًا", Sizes="M,L,XL", Colors="أسود,أبيض" },
            new Product { Name="Casual Hoodie", ArabicName="هودي كاجوال", Category="men", Price=750, Description="هودي بتصميم بسيط وعملي، مناسب للإطلالات اليومية.", ImageUrl="https://images.unsplash.com/photo-1556821840-3a63f95609a7?auto=format&fit=crop&w=900&q=85", Tag="اختيار مميز", Sizes="M,L,XL", Colors="بيج,أسود" },
            new Product { Name="Wide Leg Jeans", ArabicName="بنطلون جينز واسع", Category="women", Price=650, Description="جينز بقصة واسعة تضيف لمسة عصرية ومريحة لإطلالتك.", ImageUrl="https://images.unsplash.com/photo-1541099649105-f69ad21f3246?auto=format&fit=crop&w=900&q=85", Tag="NEW", Sizes="S,M,L", Colors="أزرق" },
            new Product { Name="Oversized Sweatshirt", ArabicName="سويت شيرت أوفر سايز", Category="women", Price=550, Description="سويت شيرت ناعم بتصميم هادي وسهل التنسيق.", ImageUrl="https://images.unsplash.com/photo-1578681994506-b8f463449011?auto=format&fit=crop&w=900&q=85", Tag="قطعة أساسية", Sizes="S,M,L", Colors="أبيض,رمادي" }
        );
        await db.SaveChangesAsync();
    }
}
