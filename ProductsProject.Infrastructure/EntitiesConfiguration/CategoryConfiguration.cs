using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductsProject.Domain.CategoryAggregate;

namespace ProductsProject.Infrastructure.EntitiesConfiguration
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> categoryConfiguration)
        {
            categoryConfiguration.ToTable("categories");

            categoryConfiguration.HasKey(p => p.Id);

            categoryConfiguration.Property(p => p.Name).HasMaxLength(255);

        }
    }
}
