using E_Commerce.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Persistence.Context.Configurations
{
    public class BrandConfiguration : IEntityTypeConfiguration<ProductBrand>
    {
        public void Configure(EntityTypeBuilder<ProductBrand> builder)
        {

            builder.ToTable("ProductBrands");

            builder.Property(p => p.Name)
                   .IsRequired() 
                   .HasColumnType("varchar")
                   .HasMaxLength(256);

            builder.HasKey(p => p.Id);
        }
    }
}