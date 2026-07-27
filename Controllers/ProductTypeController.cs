using Microsoft.AspNetCore.Mvc;
using SellerPortal.API.Interfaces.Services;
using SellerPortal.API.Models;

namespace SellerPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductTypeController : ControllerBase
    {
        private readonly IProductTypeService _service;

        public ProductTypeController(IProductTypeService service)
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
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("amazon/{amazonProductType}")]
        public async Task<IActionResult> GetByAmazonProductType(string amazonProductType)
        {
            var result = await _service.GetByAmazonProductTypeAsync(amazonProductType);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductType productType)
        {
            var result = await _service.CreateAsync(productType);

            return CreatedAtAction(nameof(GetById),
                new { id = result.ProductTypeId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductType productType)
        {
            if (id != productType.ProductTypeId)
                return BadRequest();

            var result = await _service.UpdateAsync(productType);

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
