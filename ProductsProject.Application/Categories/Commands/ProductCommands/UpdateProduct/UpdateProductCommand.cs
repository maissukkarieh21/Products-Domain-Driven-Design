using MediatR;

namespace ProductsProject.Application.Categories.Commands.ProductCommands.UpdateProduct
{
    public class UpdateProductCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public string Name { get;  set; }
        public decimal Price { get;  set; }
        public int CategoryId { get;  set; }
    }
}
