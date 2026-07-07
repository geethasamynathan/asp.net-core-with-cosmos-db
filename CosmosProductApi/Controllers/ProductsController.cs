using CosmosProductApi.Models;
using CosmosProductApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CosmosProductApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductsController(ProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _service.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("{id}/{category}")]
        public async Task<IActionResult> GetById(string id, string category)
        {
            var product = await _service.GetByIdAsync(id, category);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            var created = await _service.CreateAsync(product);
            return Ok(created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Product product)
        {
            var updated = await _service.UpdateAsync(id, product);
            return Ok(updated);
        }

        [HttpDelete("{id}/{category}")]
        public async Task<IActionResult> Delete(string id, string category)
        {
            await _service.DeleteAsync(id, category);
            return NoContent();
        }
    }
}
