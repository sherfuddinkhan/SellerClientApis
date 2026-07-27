using Microsoft.AspNetCore.Mvc;
using SellerPortal.API.Interfaces.Services;
using SellerPortal.API.Models;

namespace SellerPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductPriceController : ControllerBase
    {
        private readonly IProductPriceService _service;

        public ProductPriceController(IProductPriceService service)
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
            var data = await _service.GetByIdAsync(id);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetByProduct(int productId)
        {
            var data = await _service.GetByProductIdAsync(productId);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductPrice price)
        {
            return Ok(await _service.CreateAsync(price));
        }

        [HttpPut]
        public async Task<IActionResult> Update(ProductPrice price)
        {
            var result = await _service.UpdateAsync(price);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}
