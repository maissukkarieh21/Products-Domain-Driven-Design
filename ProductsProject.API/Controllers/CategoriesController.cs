using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductsProject.Application.Categories.Commands.CategoryCommands.CreateCategory;
using ProductsProject.Application.Categories.Commands.CategoryCommands.DeleteCategory;
using ProductsProject.Application.Categories.Commands.CategoryCommands.UpdateCategory;
using ProductsProject.Application.Categories.Queries.CategoryQueries.GetAllCategories;
using ProductsProject.Application.Categories.Queries.CategoryQueries.GetCategoryById;
using ProductsProject.Domain.CategoryAggregate;

namespace ProductsProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("CreateCategory")]
        public async Task<ActionResult> CreateCategory([FromBody] CreateCategoryCommand categoryValues)
        {
            await _mediator.Send(categoryValues);
            return Ok();

        }

        [HttpPut("EditCategory")]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryCommand newCategoryValues)
        {
            await _mediator.Send(newCategoryValues);
            return Ok();
        }

        [HttpDelete("Delete/{categoryId}")]
        public async Task<IActionResult> DeleteCategory(int categoryId)
        {
            var deleteCategory = new DeleteCategoryCommand() { Id = categoryId };
            await _mediator.Send(deleteCategory);
            return Ok();
        }


        [HttpGet("GetAllCategories")]
        public async Task<ActionResult<List<GetAllCategoriesDto>>> GetAllCategories()
        {
            var categories = await _mediator.Send(new GetAllCategoriesQuery());
            return Ok(categories);
        }

        [HttpGet("GetCategoryById/{Id}")]
        public async Task<ActionResult<List<GetCategoryByIdDto>>> GetCategoryById(int Id)
        {
            var project = await _mediator.Send(new GetCategoryByIdQuery { Id = Id });
            return Ok(project);
        }
    }
}
