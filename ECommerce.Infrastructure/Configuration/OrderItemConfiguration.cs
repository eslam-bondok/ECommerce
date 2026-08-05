using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Configuration
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder
                .HasKey(x => x.ItemId);

            builder
                .Property(x => x.Price)
                .HasColumnType("SMALLMONEY")
                .IsRequired();

            builder
                .Property(x => x.Quantity)
                .IsRequired();

            builder
                .HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .IsRequired();

            builder
                .HasOne(x => x.Order)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();

            builder
                .HasQueryFilter(x => !x.IsDeleted);

            builder
                .ToTable("OrderItems");
        }
    }
}