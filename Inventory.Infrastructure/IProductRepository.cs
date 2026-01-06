using Inventory.Domain;
using System.Collections.Generic;

namespace Inventory.Infrastructure
{
    public interface IProductRepository
    {
        void AddProduct(Product product);
        List<Product> GetAllProducts();
        Product GetProductById(int id);
        void UpdateProduct(Product product);
        void DeleteProduct(int id);
        List<Product> Search(string keyword);
    }
}


