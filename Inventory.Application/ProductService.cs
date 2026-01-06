using Inventory.Domain;
using Inventory.Infrastructure;
using System.Collections.Generic;

namespace Inventory.Application
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public void AddProduct(Product product)
            => _repo.AddProduct(product);

        public List<Product> GetAllProducts()
             //=> _repo.GetAllProducts();
        {
            var products = _repo.GetAllProducts();
            return products.Where(p=>p.IsActive).ToList();
        }
           

        public Product GetProductById(int id)
            => _repo.GetProductById(id);

        public void UpdateProduct(Product product)
            => _repo.UpdateProduct(product);

        public void DeleteProduct(int id)
            => _repo.DeleteProduct(id);

        public List<Product> Search(string keyword)
            => _repo.Search(keyword);
    }
}
