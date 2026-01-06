using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Inventory.ConsoleClient
{
    class Program
    {
        static async Task Main()
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7197/");
            

            while (true)
            {
                Console.WriteLine("\n=== INVENTORY MANAGEMENT ===");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. View All Products");
                Console.WriteLine("3. View Product By Id");
                Console.WriteLine("4. Update Product");
                Console.WriteLine("5. Delete Product");
                Console.WriteLine("6. Search Product");
                Console.WriteLine("0. Exit");
                Console.Write("Enter choice: ");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        await AddProduct(client);
                        break;

                    case 2:
                        await GetAllProducts(client);
                        break;

                    case 3:
                        await GetProductById(client);
                        break;

                    case 4:
                        await UpdateProduct(client);
                        break;

                    case 5:
                        await DeleteProduct(client);
                        break;

                    case 6:
                        await SearchProduct(client);
                        break;

                    case 0:
                        return;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }

        // 1️⃣ ADD PRODUCT
        static async Task AddProduct(HttpClient client)
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Category: ");
            string category = Console.ReadLine();

            Console.Write("Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Quantity: ");
            int qty = int.Parse(Console.ReadLine());

            var product = new Product
            {
                Name = name,
                Category = category,
                Price = price,
                Quantity = qty
            };

            var res = await client.PostAsJsonAsync("api/products", product);
            Console.WriteLine(await res.Content.ReadAsStringAsync());
        }

        // 2️⃣ GET ALL PRODUCTS
        static async Task GetAllProducts(HttpClient client)
        {
            var products = await client.GetFromJsonAsync<Product[]>("api/products");

            foreach (var p in products)
                Console.WriteLine($"{p.ProductId} | {p.Name} | {p.Category} | {p.Price} | {p.Quantity}");
        }

        // 3️⃣ GET PRODUCT BY ID
        static async Task GetProductById(HttpClient client)
        {
            Console.Write("Enter Product Id: ");
            int id = int.Parse(Console.ReadLine());

            var res = await client.GetAsync($"api/products/{id}");
            Console.WriteLine(await res.Content.ReadAsStringAsync());
        }

        // 4️⃣ UPDATE PRODUCT
        static async Task UpdateProduct(HttpClient client)
        {
            Console.Write("Product Id: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Category: ");
            string category = Console.ReadLine();

            Console.Write("Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Quantity: ");
            int qty = int.Parse(Console.ReadLine());

            var product = new Product
            {
                ProductId = id,
                Name = name,
                Category = category,
                Price = price,
                Quantity = qty
            };

            var res = await client.PutAsJsonAsync("api/products", product);
            Console.WriteLine(await res.Content.ReadAsStringAsync());
        }

        // 5️⃣ DELETE PRODUCT
        static async Task DeleteProduct(HttpClient client)
        {
            Console.Write("Enter Product Id: ");
            int id = int.Parse(Console.ReadLine());

            var res = await client.DeleteAsync($"api/products/{id}");
            Console.WriteLine(await res.Content.ReadAsStringAsync());
        }

        // 6️⃣ SEARCH PRODUCT
        static async Task SearchProduct(HttpClient client)
        {
            Console.Write("Enter keyword: ");
            string keyword = Console.ReadLine();

            var products = await client
                .GetFromJsonAsync<Product[]>($"api/products/search?keyword={keyword}");

            foreach (var p in products)
                Console.WriteLine($"{p.ProductId} | {p.Name} | {p.Category} | {p.Price}");
        }
    }
}
