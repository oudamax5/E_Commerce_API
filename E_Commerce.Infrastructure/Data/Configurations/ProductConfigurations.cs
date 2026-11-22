

using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations;

public class ProductConfigurations : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(x => x.Name)
                .HasMaxLength(100);
        builder.Property(x => x.PictureUrl)
              .HasMaxLength(200);
        builder.Property(x => x.Description)
              .HasMaxLength(500);
        builder.Property(x => x.Price)
              .HasColumnType("decimal(18,2)");

        builder.HasOne(x => x.ProductBrand)
            .WithMany()
            .HasForeignKey(x => x.ProductBrandId);
        builder.HasOne(x => x.productType)
            .WithMany()
            .HasForeignKey(x => x.productTypeId);
    }
}
