using AutoMapper;
using Business.Abstract;
using Entities;
using Entities.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProductApi.Controllers
{
    [Route("api/products")]
    [ApiController]

    public class ProductController : ControllerBase
    {
       
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
        
            _productService = productService;
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById([FromRoute] int id)
        {
            var product = await _productService.GetByIdAsync(id);
            return product != null ? Ok(product) : NotFound();
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetProductAll()
        {
            return Ok(await _productService.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductDto product)
        {
            var createdProduct = await _productService.AddAsync(product);
            return StatusCode(201, createdProduct);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct([FromRoute] int id, [FromBody] ProductDto product)
        {
            // Your logic to update the product by id
            var prod = await _productService.UpdateAsync(product);
            return prod!= null ? Ok(prod) : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] int id)
        {
            // Your logic to delete the product by id
            await _productService.DeleteAsync(id);
            return Ok();
        }
    }
}
