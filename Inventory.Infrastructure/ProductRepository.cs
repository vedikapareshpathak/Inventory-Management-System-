using Inventory.Domain;
using Microsoft.Extensions.Configuration;
using Serilog;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Inventory.Infrastructure
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("InventoryDB");
        }

        // ADD PRODUCT
        public void AddProduct(Product product)
        {
            using SqlConnection con = new SqlConnection(_connectionString);

            string query = @"INSERT INTO Products
                             (Name, Category, Price, Quantity, IsActive)
                             VALUES (@n, @c, @p, @q, 1)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@n", product.Name);
            cmd.Parameters.AddWithValue("@c", product.Category);
            cmd.Parameters.AddWithValue("@p", product.Price);
            cmd.Parameters.AddWithValue("@q", product.Quantity);

            con.Open();
            cmd.ExecuteNonQuery();

            Log.Information("Product added: {Name}", product.Name);
        }

        // GET ALL PRODUCTS
        public List<Product> GetAllProducts()
        {
            List<Product> list = new();

            using SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Products WHERE IsActive = 1", con);

            con.Open();
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Product
                {
                    ProductId = (int)r["ProductId"],
                    Name = r["Name"].ToString(),
                    Category = r["Category"].ToString(),
                    Price = (decimal)r["Price"],
                    Quantity = (int)r["Quantity"],
                    IsActive = (bool)r["IsActive"],
                    CreatedDate = (DateTime)r["CreatedDate"]
                });
            }

            return list;
        }

        // GET PRODUCT BY ID
        public Product GetProductById(int id)
        {
            using SqlConnection con = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Products WHERE ProductId=@id AND IsActive=1", con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                return new Product
                {
                    ProductId = (int)r["ProductId"],
                    Name = r["Name"].ToString(),
                    Category = r["Category"].ToString(),
                    Price = (decimal)r["Price"],
                    Quantity = (int)r["Quantity"],
                    IsActive = (bool)r["IsActive"],
                    CreatedDate = (DateTime)r["CreatedDate"]
                };
            }

            return null;
        }

        // UPDATE PRODUCT
        public void UpdateProduct(Product product)
        {
            using SqlConnection con = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand(
                @"UPDATE Products 
                  SET Name=@n, Category=@c, Price=@p, Quantity=@q 
                  WHERE ProductId=@id", con);

            cmd.Parameters.AddWithValue("@n", product.Name);
            cmd.Parameters.AddWithValue("@c", product.Category);
            cmd.Parameters.AddWithValue("@p", product.Price);
            cmd.Parameters.AddWithValue("@q", product.Quantity);
            cmd.Parameters.AddWithValue("@id", product.ProductId);

            con.Open();
            cmd.ExecuteNonQuery();

            Log.Information("Product updated: {Id}", product.ProductId);
        }

        // SOFT DELETE
        public void DeleteProduct(int id)
        {
            using SqlConnection con = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand(
                "UPDATE Products SET IsActive=0 WHERE ProductId=@id", con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            cmd.ExecuteNonQuery();

            Log.Information("Product deleted: {Id}", id);
        }

        // SEARCH PRODUCT
        public List<Product> Search(string keyword)
        {
            List<Product> list = new();

            using SqlConnection con = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand(
                @"SELECT * FROM Products 
                  WHERE IsActive=1 AND 
                  (Name LIKE @k OR Category LIKE @k)", con);

            cmd.Parameters.AddWithValue("@k", "%" + keyword + "%");

            con.Open();
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Product
                {
                    ProductId = (int)r["ProductId"],
                    Name = r["Name"].ToString(),
                    Category = r["Category"].ToString(),
                    Price = (decimal)r["Price"],
                    Quantity = (int)r["Quantity"]
                });
            }

            return list;
        }
    }
}


