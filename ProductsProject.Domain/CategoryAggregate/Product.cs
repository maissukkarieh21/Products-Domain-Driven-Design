using ProductsProject.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductsProject.Domain.CategoryAggregate
{
    public class Product: BaseEntity
    {
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int CategoryId { get; private set; }
        public Category? Category { get; private set; }

        private Product() { }

        internal Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public void EditProductInfo(int id, string name, decimal price)
        {
            Id = id;
            Name = name;
            Price = price;
        }
    }
}
