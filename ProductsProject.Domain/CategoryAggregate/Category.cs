using ProductsProject.Domain.Common;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductsProject.Domain.CategoryAggregate
{
    public class Category : BaseEntity , IAggregateRoot
    {
        public string Name { get; private set; }

        public List<Product>? _products;
        public IReadOnlyCollection<Product>? Products => _products;


        #region CategorytMethods
        private Category()
        {
            _products = new List<Product>();
        }

        public Category(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public void DeleteCategory(int id)
        {
            var deleteCategory = _products?.SingleOrDefault(s => s.CategoryId == id);
            _products?.Remove(deleteCategory);
        }

        public void EditCategoryInfo(int id, string name)
        {
            Id = id;
            Name = name;
        }
        #endregion


        #region ProductMethods
        public void AddProduct(string name, decimal price)
        {
            var addProduct = new Product(name, price);
            _products?.Add(addProduct);
        }

        public void EditProductInfo(int id, string name, decimal price)
        {
            var getProductId = _products?.SingleOrDefault(s => s.Id == id);
            if (getProductId != null)
            {
                getProductId.EditProductInfo(id, name, price);
            }
        }

        public void DeleteProduct(int id)
        {
            var getProductId = _products?.FirstOrDefault(s => s.Id == id);

            if (getProductId != null)
            {
                _products?.Remove(getProductId);
            }
        }

        #endregion
    }
}
