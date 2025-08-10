using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using ProductsProject.Domain.CategoryAggregate;
using ProductsProject.Infrastructure.DataAccess;

namespace ProductsProject.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _dbContext;
        public CategoryRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Category> CreateCategoryAsync(Category createCategory)
        {
            _dbContext.Categories.Add(createCategory);
            await _dbContext.SaveChangesAsync();
            return createCategory;
        }

        public async Task DeleteCategoryAsync(Category deleteCategory)
        {
            _dbContext.Categories.Remove(deleteCategory);
            await _dbContext.SaveChangesAsync();
        }


        public async Task EditCategoryAsync(Category editCategoryInfo)
        {
            _dbContext.Categories.Update(editCategoryInfo);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Category>> GetAlCategoriesAsync()
        {
            return await _dbContext.Categories.ToListAsync();
        }

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            return await _dbContext.Categories.FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Category> GetAllProductByCategoryIdAsync(int id)
        {
            return await _dbContext.Categories.Include(p => p.Products).FirstOrDefaultAsync(d => d.Id == id);
        }
    }
}
