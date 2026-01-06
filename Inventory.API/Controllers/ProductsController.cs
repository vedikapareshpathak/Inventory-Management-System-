using Inventory.Application;
using Inventory.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Add(Product product)
        {
            _service.AddProduct(product);
            return Ok("Product Added Successfully");
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAllProducts());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _service.GetProductById(id);
            if (product == null)
                return NotFound("Product not found");

            return Ok(product);
        }

        [HttpPut]
        public IActionResult Update(Product product)
        {
            _service.UpdateProduct(product);
            return Ok("Product Updated Successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.DeleteProduct(id);
            return Ok("Product Deleted Successfully");
        }

        [HttpGet("search")]
        public IActionResult Search(string keyword)
        {
            return Ok(_service.Search(keyword));
        }
    }
}

