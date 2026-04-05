using System.Collections.Generic;
using MvcCopilotDemo.Models;

namespace MvcCopilotDemo.Services
{
    public class ProductService
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Apple", Price = 30 },
            new Product { Id = 2, Name = "Banana", Price = 20 },
            new Product { Id = 3, Name = "Orange", Price = 25 }
        };

        public List<Product> GetProducts()
        {
            return _products;
        }

        public Product? GetProductById(int id)
        {
            return _products.Find(p => p.Id == id);
        }

        public void Add(Product product)
        {
            int newId = _products.Count > 0 ? _products[^1].Id + 1 : 1;
            product.Id = newId;
            _products.Add(product);
        }
    }
}