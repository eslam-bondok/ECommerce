
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Configuration
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder
                .HasKey(x => x.CustomerId);

            builder
                .Property(x => x.FirstName)
                .HasColumnType("NVARCHAR")
                .HasMaxLength(50)
                .IsRequired();

            builder
                .Property(x => x.LastName)
                .HasColumnType("NVARCHAR")
                .HasMaxLength(50)
                .IsRequired();

            builder
                .Property(x => x.DateOfBirth)
                .HasColumnType("DATE")
                .IsRequired();

            builder
                .Property(x => x.Phone)
                .HasColumnType("NVARCHAR")
                .HasMaxLength(15)
                .IsRequired();

            builder
                .Property(x => x.PostalCode)
                .HasColumnType("NVARCHAR")
                .HasMaxLength(10)
                .IsRequired();

            builder
                .Property(x => x.Street)
                .HasColumnType("NVARCHAR")
                .HasMaxLength(50)
                .IsRequired();

            builder
                .Property(x => x.City)
                .HasColumnType("NVARCHAR")
                .HasMaxLength(50)
                .IsRequired();

            builder
                .HasOne(x => x.User)
                .WithOne()
                .HasForeignKey<Customer>(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();

            builder.
                HasMany(x => x.Orders)
                .WithOne(x => x.Customer)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();

            builder
                .HasQueryFilter(x => !x.IsDeleted);

            builder
                .ToTable("Customers");
        }
    }
}