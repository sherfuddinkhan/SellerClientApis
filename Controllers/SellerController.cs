using Microsoft.AspNetCore.Mvc;
using SellerPortal.API.Interfaces.Services;
using SellerPortal.API.Models;

namespace SellerPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SellerController : ControllerBase
    {
        private readonly ISellerService _service;

        public SellerController(ISellerService service)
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
            var seller = await _service.GetByIdAsync(id);

            if (seller == null)
                return NotFound();

            return Ok(seller);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var seller = await _service.GetByUserIdAsync(userId);

            if (seller == null)
                return NotFound();

            return Ok(seller);
        }

        [HttpGet("gstin/{gstin}")]
        public async Task<IActionResult> GetByGSTIN(string gstin)
        {
            var seller = await _service.GetByGSTINAsync(gstin);

            if (seller == null)
                return NotFound();

            return Ok(seller);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Seller seller)
        {
            var result = await _service.CreateAsync(seller);

            return CreatedAtAction(nameof(GetById),
                new { id = result.SellerId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Seller seller)
        {
            if (id != seller.SellerId)
                return BadRequest();

            var result = await _service.UpdateAsync(seller);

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
