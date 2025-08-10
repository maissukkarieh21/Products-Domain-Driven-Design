using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductsProject.Application.Categories.Commands.ProductCommands.CreateProduct;
using ProductsProject.Application.Categories.Commands.ProductCommands.DeleteProduct;
using ProductsProject.Application.Categories.Commands.ProductCommands.UpdateProduct;
using ProductsProject.Application.Categories.Queries.CategoryQueries.GetAllCategories;
using ProductsProject.Application.Categories.Queries.ProductQueries.GetAllProducts;
using ProductsProject.Application.Categories.Queries.ProductQueries.GetProductById;
using ProductsProject.Domain.CategoryAggregate;

namespace ProductsProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("CreateProduct")]
        public async Task<ActionResult> CreateProduct([FromBody] CreateProductCommand productValues)
        {
            await _mediator.Send(productValues);
            return Ok();

        }

        [HttpDelete("Delete/{productId}/{categoryId}")]
        public async Task<IActionResult> DeleteProduct(int productId, int categoryId)
        {
            var deleteProduct = new DeleteProductCommand() { Id = productId, CategoryId = categoryId };
            await _mediator.Send(deleteProduct);
            return Ok();
        }

        [HttpPut("EditProduct")]
        public async Task<IActionResult> UpdateProduct(UpdateProductCommand newProductValues)
        {
            await _mediator.Send(newProductValues);
            return Ok();
        }

        [HttpGet("{categoryId}/GetAllProducts")]
        public async Task<IActionResult> GetAllProducts(int categoryId)
        {
            var query = new GetAllProductsQuery { CategoryId = categoryId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("GetProductById/{productId}/{categoryId}")]
        public async Task<ActionResult<List<Product>>> GetProductById(int productId, int categoryId)
        {
            var product = await _mediator.Send(new GetProductByIdQuery { Id = productId, CategoryId = categoryId });
            return Ok(product);
        }
    }
}
