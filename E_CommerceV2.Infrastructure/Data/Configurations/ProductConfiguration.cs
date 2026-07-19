using E_CommerceV2.Domain.Entites.Products;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceV2.Infrastructure.Data.Configurations
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Product> builder)
        {
            builder.HasOne(p => p.Brand)
                .WithMany()
                .HasForeignKey(p => p.BrandId);
            builder.HasOne(p => p.Type)
                .WithMany()
                .HasForeignKey(p => p.TypeId);
            builder.Property(x => x.Name).HasColumnType("nvarchar").HasMaxLength(100);
            builder.Property(x => x.Description).HasColumnType("nvarchar").HasMaxLength(500);
            builder.Property(x => x.PictureUrl).HasColumnType("nvarchar").HasMaxLength(200);
            builder.Property(x => x.Price).HasPrecision(18, 2);
        }
    }
}
