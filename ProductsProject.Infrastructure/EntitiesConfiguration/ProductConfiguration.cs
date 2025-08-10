using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductsProject.Domain.CategoryAggregate;

namespace ProductsProject.Infrastructure.EntitiesConfiguration
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> productConfiguration)
        {
            productConfiguration.ToTable("products");

            productConfiguration.HasKey(p => p.Id);

            productConfiguration.Property(p => p.Name).HasMaxLength(255);

            productConfiguration.Property(p => p.Price);

        }
    }
}
