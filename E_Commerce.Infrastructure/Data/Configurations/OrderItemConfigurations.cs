

using E_Commerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations;

public class OrderItemConfigurations : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(x => x.Price).HasColumnType("decimal(8,2)");
        builder.OwnsOne(x => x.Product, product =>
        {
            product.Property(x => x.ProductId).HasColumnName("ProductId");
            product.Property(x => x.ProductName).HasColumnName("ProductName").HasMaxLength(50);
            product.Property(x => x.PictureUrl).HasColumnName("PictureUrl").HasMaxLength(200);
        });
    }
}
