using MediatR;
using ProductsProject.Domain.CategoryAggregate;

namespace ProductsProject.Application.Categories.Commands.ProductCommands.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Unit>
    {
        private readonly ICategoryRepository _categoryRepository;

        public UpdateProductCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetAllProductByCategoryIdAsync(request.CategoryId);

            category?.EditProductInfo(request.Id, request?.Name, request.Price);

            await _categoryRepository.EditCategoryAsync(category);

            return Unit.Value;
        }
    }
}
