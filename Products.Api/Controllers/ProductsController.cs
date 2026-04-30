using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Products.Application.Contracts.Service;
using Products.Application.DTO;
using Products.Application.Filter;

namespace Products.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController
        (IProductService productsService)
        : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetProducts()
        {
            return Ok(await productsService.GetProductsAsync());
        }

        [HttpDelete("/api/[controller]/{productId}")]
        public async Task<ActionResult<bool>> RemoveProduct([FromRoute] string productId)
        {
            if (!Guid.TryParse(productId, out var id))
                return BadRequest(false);

            return await productsService.RemoveProductAsync(id);
        }

        [HttpPut]
        public async Task<ActionResult<bool>> UpdateProduct([FromBody] ProductDto product)
        {
            if (product == null)
                return BadRequest(false);

            return await productsService.UpdateProductAsync(product);
        }

        [HttpGet("api/[controller]/ordered")]
        public async Task<ActionResult<List<ProductDto>>> GetProductsOrdered(
            [FromQuery(Name = "minimum")] string minimum, [FromQuery(Name = "maximum")] string maximum)
        {
            if (!Decimal.TryParse(minimum, out var minimumDecimalValue))
                return BadRequest(null);

            if (!Decimal.TryParse(maximum, out var maximumDecimalValue))
                return BadRequest(null);

            var filter = new ProductsFilter()
            {
                MinimumPrice = minimumDecimalValue,
                MaximumPrice = maximumDecimalValue
            };

            return Ok(await productsService.GetProductsOrderedAsync(filter));
        }
    }
}