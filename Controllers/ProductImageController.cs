using Microsoft.AspNetCore.Mvc;
using SellerPortal.API.Interfaces.Services;
using SellerPortal.API.Models;

namespace SellerPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductImageController : ControllerBase
    {
        private readonly IProductImageService _service;

        public ProductImageController(IProductImageService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var image = await _service.GetByIdAsync(id);

            if (image == null)
                return NotFound();

            return Ok(image);
        }

        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            return Ok(await _service.GetByProductIdAsync(productId));
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductImage image)
        {
            var result = await _service.AddAsync(image);

            return CreatedAtAction(nameof(GetById), new { id = result.ImageId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductImage image)
        {
            if (id != image.ImageId)
                return BadRequest();

            var result = await _service.UpdateAsync(image);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
