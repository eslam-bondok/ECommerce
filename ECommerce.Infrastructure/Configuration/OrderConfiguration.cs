
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Configuration
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder
                .HasKey(x => x.OrderId);

            builder
                .Property(x => x.OrderDate)
                .HasColumnType("DATE")
                .IsRequired();

            builder
                .Property(x => x.OrderStatus)
                .IsRequired();

            builder
                .Property(x => x.Amount)
                .HasColumnType("SMALLMONEY")
                .IsRequired();

            builder
                .HasQueryFilter(x => !x.IsDeleted);

            builder
                .ToTable("Orders");
        }
    }
}