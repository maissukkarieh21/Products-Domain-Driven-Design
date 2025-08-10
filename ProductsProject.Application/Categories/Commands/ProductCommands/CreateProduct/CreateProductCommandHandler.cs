using MediatR;
using ProductsProject.Domain.CategoryAggregate;

namespace ProductsProject.Application.Categories.Commands.ProductCommands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Unit>
    {
        private readonly ICategoryRepository _categoryRepository;

        public CreateProductCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Unit> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {

            var category = await _categoryRepository.GetCategoryByIdAsync(Convert.ToInt32(request.CategoryId));
            category.AddProduct(request.Name, request.Price);
            await _categoryRepository.EditCategoryAsync(category);
            return Unit.Value;
        }
    }
}
