using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductsProject.Domain.CategoryAggregate
{
    public interface ICategoryRepository
    {
        Task<Category> CreateCategoryAsync(Category createCategory);
        Task DeleteCategoryAsync(Category deleteCategory);
        Task EditCategoryAsync(Category editCategoryInfo);
        Task<List<Category>> GetAlCategoriesAsync();
        Task<Category> GetCategoryByIdAsync(int id);
        Task<Category> GetAllProductByCategoryIdAsync(int id);
    }
}
