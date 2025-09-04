using AuthServer.Core.Dtos;
using AuthServer.Core.Entities;
using AuthServer.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthServer.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IGenericService<Product,ProductDto> _genericService) : CustomBaseController
    {
        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts() => ActionResultInstance(await _genericService.GetAllAsync());

        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct(ProductDto productDto) => ActionResultInstance(await _genericService.AddAsync(productDto));

        [HttpPut("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct(ProductDto productDto) => ActionResultInstance(await _genericService.Update(productDto,productDto.Id));

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id) => ActionResultInstance(await _genericService.Remove(id));

 
    }
}
